using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;
using VRUI;

namespace Simulation.Simulation {
    public class ActiveSimulation : MonoBehaviour {

        [SerializeField] private Canvas UI;
        [SerializeField] private GameObject UIModalParamSliders;
        [SerializeField] private float UIModalParamSlidersOffsetY = -50f;
        [SerializeField] private GameObject UISliderPrefab;

        /** The working scene (initialized in subclass constructor) */
        protected VRSimulation vrSimulation;
        
        /** The currently rendered objects */
        private Dictionary<Element, RenderedObject> _rendered = new();
        
        /** The generated sliders for ParamFloats */
        private Dictionary<ParamFloat, Slider> _sliders = new();

        private void Start() {
            RenderAll();
            
            // spawn sliders for ParamFloats
            var floats = vrSimulation.Parameters
                .ConvertAll(it => it is ParamFloat p ? p : null)
                .FindAll(it => it != null && it.WhoCanChange.StudentCanChange());
            
            if (floats.Count == 0) {
                Destroy(UIModalParamSliders);
            } else {
                var offset = 0f;
                foreach (var param in floats) {
                    // spawn slider at correct position
                    var transformUI = UI.transform;
                    var sliderObj = Instantiate(UISliderPrefab, transformUI);
                    
                    sliderObj.transform.localPosition += new Vector3(0, offset, 0);
                    offset += UIModalParamSlidersOffsetY;
                    
                    // setup slider
                    var slider = sliderObj.GetComponent<Slider>();
                    var transformSlider = slider.transform;
                    var sliderTextTitle = slider.transform.Find("TextTitle").GetComponent<Text>();
                    var sliderTextValue = slider.transform.Find("TextValue").GetComponent<Text>();

                    transformSlider.name = "Param_" + param.Name;
                    sliderTextTitle.text = param.Name;
                    slider.minValue = param.MinValue;
                    slider.maxValue = param.MaxValue;
                    
                    // setup listener and set default value
                    var dependingElements = vrSimulation.Elements
                        .FindAll(it => it)
                    
                    slider.onValueChanged.AddListener(value => {
                        Debug.Log("Value changed to " + value + " for " + _param.Name);
                        
                        param.CurrentValue.Value = value;
                        sliderTextValue.text = value.ToString("F2");
                        
                        // TODO : render elements that have this param
                    });
                    slider.value = param.CurrentValue.Value;
                    
                    _sliders[param] = slider;
                }
            }
            Destroy(UISliderPrefab);
        }

        /** Renders all elements to the scene, removing existing ones */
        public void RenderAll() {
            foreach (var element in vrSimulation.Elements)
                Render(element);
        }

        /** Renders the given element to the scene, removing existing one */
        public void Render(Element element) {
            if (_rendered.TryGetValue(element, out var existing))
                existing.Remove();
            
            var rendered = element.BuildRendered();
            rendered.Create(element.Origin.CurrentValue.Value);
            _rendered[element] = rendered;
        }
    }
}