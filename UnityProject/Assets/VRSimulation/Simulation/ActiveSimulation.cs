using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation {
    public class ActiveSimulation : MonoBehaviour {
        private static ActiveSimulation _instance;

        public static ActiveSimulation INST {
            get {
                if (_instance == null) _instance = FindObjectOfType<ActiveSimulation>();
                return _instance;
            }
        }

        public Simulation Simulation { get; } = VRSimulationList.SimulationBuilders[(int) VRSettingsManager.INST.ActiveSimulation - 1]();
        public readonly Dictionary<Element, RenderedObject> Rendered = new();
        private readonly HashSet<Element> _toRefresh = new();
        private readonly Dictionary<ParamFloat, Slider> _sliders = new();
        private readonly Dictionary<ParamVector3, Tuple<GameObject, Action>> _vectorTargets = new();
        private readonly HashSet<GameObject> _uiElements = new();

        private void Start() {
            RegisterUI();
            RegisterObjects();

            RenderAll();
        }

        public void Update() {
            foreach (var (_, (_, checker)) in _vectorTargets)
                checker();

            Render(_toRefresh);
            _toRefresh.Clear();
        }

        private void OnDestroy() {
            foreach (var (_, value) in Rendered)
                value.Remove();

            foreach (var (_, value) in _sliders)
                Destroy(value.gameObject);

            foreach (var (_, (value, _)) in _vectorTargets)
                Destroy(value.gameObject);
            
            foreach (var value in _uiElements)
                Destroy(value);
            
            VRSettingsManager.INST.UIModalResetButton.onClick?.RemoveAllListeners();
        }

        public void RegisterUI() {
            var transformUI = VRSettingsManager.INST.UI.transform;
            var transformUIModal = VRSettingsManager.INST.UIModal.transform;

            // setup reset button
            VRSettingsManager.INST.UIModalResetButton.onClick.AddListener(LaunchSimulation);
            
            // register flow buttons
            if (Simulation is FlowSimulation flow) {
                var flowButtons = Instantiate(VRSettingsManager.INST.UIModalFlowButtonsPrefab, transformUIModal);
                var buttonLaunch = flowButtons.transform.Find("LaunchButton").GetComponent<Button>();
                buttonLaunch.onClick.AddListener(ResetSimulation);
                
                _uiElements.Add(flowButtons);
            }

            // spawn sliders for ParamFloats
            var floats = Simulation.Parameters
                .ConvertAll(it => it is ParamFloat p ? p : null)
                .FindAll(it => it != null && it.WhoCanChange.StudentCanChange());

            if (floats.Count > 0) {
                _uiElements.Add(Instantiate(VRSettingsManager.INST.UIModalParamSlidersTextPrefab, transformUIModal));

                var offset = 0f;
                foreach (var param in floats) {
                    // spawn slider at correct position
                    var sliderObj = Instantiate(VRSettingsManager.INST.UISliderPrefab, transformUI);

                    sliderObj.transform.localPosition += new Vector3(0, offset, 0);
                    offset += VRSettingsManager.INST.UIModalParamSlidersOffsetY;

                    // setup slider
                    var slider = sliderObj.GetComponent<Slider>();
                    var transformSlider = slider.transform;
                    var sliderTextTitle = slider.transform.Find("TextTitle").GetComponent<Text>();
                    var sliderTextValue = slider.transform.Find("TextValue").GetComponent<Text>();

                    transformSlider.name = "Param_" + param.Name;
                    sliderTextTitle.text = param.Name;
                    sliderTextValue.text = param.CurrentValue.Value.ToString("F2");
                    
                    slider.minValue = param.MinValue;
                    slider.maxValue = param.MaxValue;
                    slider.value = param.CurrentValue.Value;

                    // setup listener to refresh text
                    slider.onValueChanged.AddListener(value => { param.CurrentValue.Value = value; });
                    param.CurrentValue.OnChange += (_, value) => {
                        sliderTextValue.text = value.ToString("F2");
                        slider.SetValueWithoutNotify(value);
                    };

                    _sliders[param] = slider;
                }
            }
            
            // setup listeners for all params (so that teacher UI triggers refresh too)
            foreach (var param in Simulation.Parameters) {
                if (param is ParamFloat flt) {
                    var dependingElements = Simulation.Elements.FindAll(it => it.Parameters.Contains(param));
                    flt.CurrentValue.OnChange += (_, _) => {
                        _toRefresh.AddRange(dependingElements);
                    };
                }
                else if (param is ParamString str) {
                    var dependingElements = Simulation.Elements.FindAll(it => it.Parameters.Contains(param));
                    str.CurrentValue.OnChange += (_, _) => _toRefresh.AddRange(dependingElements);
                }
            }
        }

        public void RegisterObjects() {
            // spawn arrow targets for ParamVector3s
            var vectors = Simulation.Parameters
                .ConvertAll(it => it is ParamVector3 p ? p : null)
                .FindAll(it => it != null && it.WhoCanChange.StudentCanChange());

            foreach (var param in vectors) {
                // spawn target at correct position
                var targetObj = Instantiate(VRSettingsManager.INST.ArrowTargetGrabPrefab, VRSettingsManager.INST.ElementsContainer);
                targetObj.name = "Param_" + param.Name;
                targetObj.transform.localPosition = param.CurrentValue.Value;

                // setup change checker
                var dependingElements = Simulation.Elements.FindAll(it => it.Parameters.Contains(param));
                var prev = targetObj.transform.localPosition;

                _vectorTargets[param] = new Tuple<GameObject, Action>(targetObj, () => {
                    var curr = targetObj.transform.localPosition;
                    var diff = (prev - curr).magnitude;
                    if (diff > 0.01f) {
                        param.CurrentValue.Value = curr;
                        _toRefresh.AddRange(dependingElements);
                        prev = curr;
                    }
                });
            }
        }

        private void RenderAll() => Render(Simulation.Elements);

        private void Render(IEnumerable<Element> elements) {
            foreach (var element in elements)
                Render(element);
        }

        private void Render(Element element) {
            if (Rendered.TryGetValue(element, out var existing))
                existing.Remove();

            var rendered = element.BuildRendered();
            rendered.Create(VRSettingsManager.INST.ElementsContainer, element.Origin.CurrentValue.Value);
            Rendered[element] = rendered;
        }
        
        public void LaunchSimulation() {
            if (Simulation is FlowSimulation flow)
                flow.NextStep();
        }

        public void ResetSimulation() {
            VRSimulationManager.INST.ResetActiveSimulation();
        }
    }
}
