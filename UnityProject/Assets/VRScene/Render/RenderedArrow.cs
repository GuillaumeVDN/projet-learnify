using UnityEngine;

namespace VRScene.Render {
    /** An arrow visual that will be added to the scene */
    public class RenderedArrow : RenderedObject {
        /** The origin of the arrow */
        public readonly Vector3 Origin;

        /** The end point of the arrow */
        public readonly Vector3 Target;

        public RenderedArrow(Vector3 origin, Vector3 target) {
            Origin = origin;
            Target = target;
        }

        public void Create(Vector3 position) {
            throw new System.NotImplementedException();
        }

        public void Remove() {
            throw new System.NotImplementedException();
        }
    }
}