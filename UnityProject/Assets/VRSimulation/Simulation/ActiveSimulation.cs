using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace Simulation.Simulation {
    public class ActiveSimulation : MonoBehaviour {

        private VRSimulation vrSimulation;
        
        private readonly Dictionary<Element, RenderedObject> _rendered = new();
        private readonly HashSet<Element> _toRefresh = new();
        private readonly Dictionary<ParamFloat, Slider> _sliders = new();
        private readonly Dictionary<ParamVector3, Action> _vectorTargets = new();

        private void Start() {
            vrSimulation = VRSimulationList.SimulationBuilders[(int) VRSettingsManager.INST.ActiveSimulation]();
            
            // spawn sliders for ParamFloats
            var floats = vrSimulation.Parameters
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
                    var dependingElements = vrSimulation.Elements.FindAll(it => it.Parameters.Contains(param));
                    slider.onValueChanged.AddListener(value => {
                        param.CurrentValue.Value = value;
                        sliderTextValue.text = value.ToString("F2");

                        _toRefresh.AddRange(dependingElements);
                    });
                    
                    _sliders[param] = slider;
                }
            }
            Destroy(VRSettingsManager.INST.UISliderPrefab);
            
            // spawn arrow targets for ParamVector3s
            var vectors = vrSimulation.Parameters
                .ConvertAll(it => it is ParamVector3 p ? p : null)
                .FindAll(it => it != null && it.WhoCanChange.StudentCanChange());

            foreach (var param in vectors) {
                // spawn target at correct position
                var targetObj = Instantiate(VRSettingsManager.INST.ArrowTargetGrabPrefab, VRSettingsManager.INST.ElementsContainer);
                targetObj.name = "Param_" + param.Name;
                targetObj.transform.localPosition = param.CurrentValue.Value;
                
                // setup change checker
                var dependingElements = vrSimulation.Elements.FindAll(it => it.Parameters.Contains(param));
                var prev = targetObj.transform.position;
                
                _vectorTargets[param] = () => {
                    var curr = targetObj.transform.position;
                    var diff = (prev - curr).magnitude;
                    if (diff > 0.01f) {
                        param.CurrentValue.Value = curr;
                        _toRefresh.AddRange(dependingElements);
                        prev = curr;
                    }
                };
            }
            Destroy(VRSettingsManager.INST.ArrowTargetGrabPrefab);

            // render all elements
            RenderAll();
        }

        private void Update() {
            foreach (var (_, checker) in _vectorTargets)
                checker();
            
            Render(_toRefresh);
            _toRefresh.Clear();
        }

        private void RenderAll() => Render(vrSimulation.Elements);
        private void Render(IEnumerable<Element> elements) {
            foreach (var element in elements)
                Render(element);
        }
        private void Render(Element element) {
            if (_rendered.TryGetValue(element, out var existing))
                existing.Remove();
            
            var rendered = element.BuildRendered();
            rendered.Create(VRSettingsManager.INST.ElementsContainer, element.Origin.CurrentValue.Value);
            _rendered[element] = rendered;
        }
    }
}
