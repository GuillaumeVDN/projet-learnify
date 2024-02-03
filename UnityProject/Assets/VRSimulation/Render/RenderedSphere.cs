using UnityEngine;

namespace VRSimulation.Render {
    /** A sphere that will be added to the scene */
    public class RenderedSphere : RenderedObject {
        /** The radius of this sphere */
        public readonly float Radius;

        private GameObject _sphere;  // active game object

        public RenderedSphere(float radius) {
            Radius = radius;
        }

        public void Create(Transform parent, Vector3 position) {
            _sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _sphere.transform.parent = parent;
            _sphere.transform.localPosition = position;
            _sphere.transform.localScale = new(Radius, Radius, Radius);
            _sphere.layer = 8;  // objects collision
            
            var rb = _sphere.AddComponent<Rigidbody>();
            rb.mass = Radius * Radius * Radius;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        public GameObject[] GetCreatedGameObjects() => new[] { _sphere };

        public void Remove() {
            if (_sphere) {
                GameObject.Destroy(_sphere);
                _sphere = null;
            }
        }
    }
}