using System.Collections.Generic;
using UnityEngine;
using VRScene.Elements;
using VRScene.Render;

namespace VRScene.Scene {
    public class ActiveScene : MonoBehaviour {

        /** The working scene (initialized in subclass constructor) */
        protected Scene Scene;
        
        /** The currently rendered objects */
        private Dictionary<Element, RenderedObject> _rendered = new();

        private void Start() {
            RenderAll();
            // TODO : spawn param sliders
        }

        /** Renders all elements to the scene, removing existing ones */
        public void RenderAll() {
            foreach (var element in Scene.Elements)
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