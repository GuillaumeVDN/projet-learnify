using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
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

        public Simulation Simulation;
        public readonly Dictionary<Element, RenderedObject> Rendered = new();
        private readonly HashSet<Element> _toRefresh = new();
        private readonly Dictionary<ParamFloat, Slider> _sliders = new();
        private readonly Dictionary<ParamVector3, Action> _vectorTargets = new();

        private void Start() {
            Simulation = VRSimulationList.SimulationBuilders[(int) VRSettingsManager.INST.ActiveSimulation]();
            
            RegisterUI();
            RegisterObjects();
            
            RenderAll();
        }

        public void Update() {
            foreach (var (_, checker) in _vectorTargets)
                checker();
            
            Render(_toRefresh);
            _toRefresh.Clear();
        }

        public void RegisterUI() {
            // register or hide flow buttons
            if (Simulation is FlowSimulation flow) {
                VRSettingsManager.INST.UIFlowButtonLaunch.onClick.AddListener(() => {
                    flow.NextStep();
                });
            } else {
                Destroy(VRSettingsManager.INST.UIFlowButtons);
            }
            
            // setup reset button
            VRSettingsManager.INST.UIButtonReset.onClick.AddListener(() => {
                var activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(activeSceneIndex);
            });
            
            // spawn sliders for ParamFloats
            var floats = Simulation.Parameters
                .ConvertAll(it => it is ParamFloat p ? p : null)
                .FindAll(it => it != null && it.WhoCanChange.StudentCanChange());
            
            var transformUI = VRSettingsManager.INST.UI.transform;
            if (floats.Count == 0) {
                Destroy(VRSettingsManager.INST.UIModalParamSliders);
            } else {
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
                    slider.minValue = param.MinValue;
                    slider.maxValue = param.MaxValue;
                    slider.value = param.CurrentValue.Value;
                    
                    // setup listener
                    var dependingElements = Simulation.Elements.FindAll(it => it.Parameters.Contains(param));
                    slider.onValueChanged.AddListener(value => {
                        param.CurrentValue.Value = value;
                        sliderTextValue.text = value.ToString("F2");

                        _toRefresh.AddRange(dependingElements);
                    });
                    
                    _sliders[param] = slider;
                }
            }
            Destroy(VRSettingsManager.INST.UISliderPrefab);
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
                
                _vectorTargets[param] = () => {
                    var curr = targetObj.transform.localPosition;
                    var diff = (prev - curr).magnitude;
                    if (diff > 0.01f) {
                        param.CurrentValue.Value = curr;
                        _toRefresh.AddRange(dependingElements);
                        prev = curr;
                    }
                };
            }
            Destroy(VRSettingsManager.INST.ArrowTargetGrabPrefab);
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
    }
}
