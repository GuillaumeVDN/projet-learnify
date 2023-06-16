using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace Simulation.Simulation {
    public class ActiveSimulation : MonoBehaviour {

        [Header("Elements")]
        [SerializeField] private Transform ElementsOrigin;
        
        [Header("UI")]
        [SerializeField] private Canvas UI;
        [SerializeField] private GameObject UIModalParamSliders;
        [SerializeField] private float UIModalParamSlidersOffsetY = -50f;
        [SerializeField] private GameObject UISliderPrefab;

        /** The working scene (initialized in subclass constructor) */
        protected VRSimulation vrSimulation;
        
        private readonly Dictionary<Element, RenderedObject> _rendered = new();
        private readonly HashSet<Element> _toRefresh = new();
        private readonly Dictionary<ParamFloat, Slider> _sliders = new();

        private void Start() {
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
            Destroy(UISliderPrefab);
            
            // render all elements
            RenderAll();
        }

        private void Update() {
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
            rendered.Create(ElementsOrigin, element.Origin.CurrentValue.Value);
            _rendered[element] = rendered;
        }
    }
}