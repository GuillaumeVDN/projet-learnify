using UnityEditor.SceneTemplate;
using UnityEngine;

namespace VRSimulation.Render {
    /** An mesh visual that will be added to the scene */
    public class RenderedMesh : RenderedObject {
        /** The mesh to render */
        public readonly Mesh Mesh;

        public RenderedMesh(Mesh mesh) {
            Mesh = mesh;
        }

        public void Create(Vector3 position) {
            /** Implemented to test Mesh generation, feel free to change this */
            
            // Create gameobject that will render mesh
            GameObject obj = new GameObject();
            obj.transform.position = position;
            
            //Add mesh filter and renderer
            obj.AddComponent<MeshFilter>().mesh = Mesh;
            obj.AddComponent<MeshRenderer>();
            
            //Add material
            Material mat = new Material(Shader.Find("Standard"));
            
            //Make material two sided (fancy shader I made to make mesh two sided (not really it's more complicated))
            mat.shader = Shader.Find("Unlit/TwoSided");
            
            obj.GetComponent<Renderer>().material = mat;
        }
 
        public void Remove() {
            throw new System.NotImplementedException();
        }
    }
}