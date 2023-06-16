using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace Simulation.Simulation {
    public class ActiveSimulation : MonoBehaviour {

        /** The UI canvas */
        [SerializeField] private Canvas UI;
        
        /** The prefab for sliders */
        [SerializeField] private GameObject SliderPrefab;

        /** The working scene (initialized in subclass constructor) */
        protected VRSimulation vrSimulation;
        
        /** The currently rendered objects */
        private Dictionary<Element, RenderedObject> _rendered = new();
        
        /** The generated sliders for ParamFloats */
        private Dictionary<ParamFloat, Slider> _sliders = new();

        private void Start() {
            RenderAll();
            
            // spawn sliders for ParamFloats
            foreach (var p in vrSimulation.Parameters) {
                if (p is ParamFloat param) {
                    // spawn slider at correct position
                    var transformUI = UI.transform;
                    var sliderObj = Instantiate(SliderPrefab, transformUI);
                    sliderObj.transform.localScale = Vector3.one;
                    
                    // setup slider and listener
                    var slider = sliderObj.GetComponent<Slider>();
                    slider.onValueChanged.AddListener(value => {
                        var clamped = Mathf.Clamp(value, param.MinValue, param.MaxValue);
                        Debug.Log("Value changed to " + value + ", clamped " );
                        param.CurrentValue.Value = value;
                    });
                    slider.value = param.CurrentValue.Value;
                    _sliders[param] = slider;
                }
            }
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