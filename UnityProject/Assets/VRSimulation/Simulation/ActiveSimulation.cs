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
        private Dictionary<ParamFloat, ParamFloatSlider> _sliders = new();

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
                    //sliderObj.transform.localScale = Vector3.one;
                    sliderObj.transform.localPosition += new Vector3(0, offset, 0);
                    offset += UIModalParamSlidersOffsetY;
                    
                    // setup slider and listener
                    var slider = sliderObj.GetComponent<Slider>();
                    var paramSlider = new ParamFloatSlider(this, param, slider);
                    paramSlider.Setup();
                    _sliders[param] = paramSlider;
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