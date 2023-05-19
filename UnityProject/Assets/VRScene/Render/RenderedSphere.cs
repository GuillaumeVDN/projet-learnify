using UnityEngine;

namespace VRScene.Render {
    /** A sphere that will be added to the scene */
    public class RenderedSphere : RenderedObject {
        /** The radius of this sphere */
        public readonly float Radius;

        public RenderedSphere(float radius) {
            Radius = radius;
        }

        public void Create(Vector3 position) {
            throw new System.NotImplementedException();
        }

        public void Remove() {
            throw new System.NotImplementedException();
        }
    }
}