using UnityEngine;

namespace VRSimulation.Render {
    /** A generated 3D object that will be added to the scene */
    public interface RenderedObject {
        /** Create this object at said position in the scene */
        void Create(Transform Parent, Vector3 localPosition);
        
        /** Get a list of GameObject that are part of this rendered object */
        GameObject[] GetCreatedGameObjects();

        /** Remove this object from the scene */
        void Remove();
    }
}
