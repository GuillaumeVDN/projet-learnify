using UnityEngine;

namespace VRSimulation.Render {
    /** An mesh visual that will be added to the scene */
    public class RenderedMesh : RenderedObject {
        /** The mesh to render */
        public readonly Mesh Mesh;

        public RenderedMesh(Mesh mesh) {
            Mesh = mesh;
        }

        public void Create(Transform parent, Vector3 position) {
            throw new System.NotImplementedException();
        }

        public void Remove() {
            throw new System.NotImplementedException();
        }
    }
}