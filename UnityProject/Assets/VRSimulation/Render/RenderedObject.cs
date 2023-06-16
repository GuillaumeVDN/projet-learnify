using UnityEngine;

namespace VRSimulation.Render {
    /** A generated 3D object that will be added to the scene */
    public interface RenderedObject {
        /** Create this object at said position in the scene */
        void Create(Vector3 position);

        /** Remove this object from the scene */
        void Remove();
    }
}