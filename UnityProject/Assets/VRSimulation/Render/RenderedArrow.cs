using UnityEngine;

namespace VRSimulation.Render {
    /** An arrow visual that will be added to the scene */
    public class RenderedArrow : RenderedObject {
        /** The origin of the arrow */
        public readonly Vector3 Origin;

        /** The end point of the arrow */
        public readonly Vector3 Target;
        
        private GameObject _arrow;

        public RenderedArrow(Vector3 origin, Vector3 target) {
            Origin = origin;
            Target = target;
        }

        public void Create(Transform parent, Vector3 position) {
            var obj = new GameObject();
            obj.transform.parent = parent;
            
            // head
            var head = Object.Instantiate(VRSettingsManager.INST.ArrowHeadPrefab, obj.transform);
            head.transform.localPosition = position + Target;

            // body
            var body = Object.Instantiate(VRSettingsManager.INST.ArrowBodyPrefab, obj.transform);
            body.transform.localPosition = position + Origin;
            
            var distance = Vector3.Distance(Origin, Target);
            var scale = body.transform.localScale;
            scale.z = distance;
            body.transform.localScale = scale;
        }
        
        public void Remove() {
            if (_arrow)
                Object.Destroy(_arrow);
        }
    }
}
