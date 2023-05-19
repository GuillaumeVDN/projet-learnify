using UnityEngine;

namespace VRScene.Render {
    /** A cuboid that will be added to the scene */
    public class RenderedCuboid : RenderedObject {
        /** The dimensions of this cuboid */
        public readonly Vector3 Dimensions;

        public RenderedCuboid(Vector3 dimensions) {
            Dimensions = dimensions;
        }
        
        public void Create(Vector3 position) {
            throw new System.NotImplementedException();
        }

        public void Remove() {
            throw new System.NotImplementedException();
        }
    }
}