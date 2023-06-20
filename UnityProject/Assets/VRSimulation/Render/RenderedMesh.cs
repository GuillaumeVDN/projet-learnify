using UnityEngine;

namespace VRSimulation.Render {
    /** An mesh visual that will be added to the scene */
    public class RenderedMesh : RenderedObject {
        /** The mesh to render */
        public readonly Mesh Mesh;

        private GameObject _container;

        public RenderedMesh(Mesh mesh) {
            Mesh = mesh;
        }

        public void Create(Transform parent, Vector3 position) {
            _container = new GameObject("Mesh", typeof(MeshFilter), typeof(MeshRenderer));
            _container.transform.parent = parent;
            _container.transform.localPosition = position;
            _container.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            _container.transform.localScale = new(.1f, .1f, .1f);
            
            _container.GetComponent<MeshFilter>().mesh = Mesh;
            _container.GetComponent<Renderer>().material = VRSettingsManager.INST.MaterialRenderedMesh;
        }
 
        public GameObject[] GetCreatedGameObjects() => new[] { _container };

        public void Remove() {
            if (_container)
                Object.Destroy(_container);
        }
    }
}
