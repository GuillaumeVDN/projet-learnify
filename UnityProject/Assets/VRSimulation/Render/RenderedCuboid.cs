using UnityEngine;

namespace VRSimulation.Render {
    /** A cuboid that will be added to the scene */
    public class RenderedCuboid : RenderedObject {
        /** The dimensions of this cuboid */
        public readonly Vector3 Dimensions;
        
        private GameObject _cube;  // active game object

        public RenderedCuboid(Vector3 dimensions) {
            Dimensions = dimensions;
        }
        
        public void Create(Transform parent, Vector3 position) {
            _cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cube.transform.parent = parent;
            _cube.transform.localPosition = position;
            _cube.transform.localScale = Dimensions;
            _cube.layer = 8;  // objects collision
            
            var rb = _cube.AddComponent<Rigidbody>();
            rb.useGravity = false;
        }
        
        public GameObject[] GetCreatedGameObjects() => new[] { _cube };

        public void Remove() {
            if (_cube) {
                Object.Destroy(_cube);
                _cube = null;
            }
        }
    }
}
