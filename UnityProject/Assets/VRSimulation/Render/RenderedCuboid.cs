using UnityEngine;

namespace VRSimulation.Render {
    /** A cuboid that will be added to the scene */
    public class RenderedCuboid : RenderedObject {
        /** The dimensions of this cuboid */
        public readonly Vector3 Dimensions;
        
        private GameObject _cube;  // active game object

        public RenderedCuboid(Vector3 dimensions) {
            Debug.Log("???? RenderedCuboid constructor called with dimensions: " + dimensions);
            Dimensions = dimensions;
        }
        
        public void Create(Vector3 position) {
            _cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cube.transform.localScale = Dimensions;
            _cube.transform.position = position;
        }

        public void Remove() {
            if (_cube) {
                Object.Destroy(_cube);
                _cube = null;
            }
        }
    }
}
