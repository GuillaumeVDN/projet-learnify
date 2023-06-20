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
            _arrow = new GameObject("Arrow");
            _arrow.transform.parent = parent;

            var origin = parent.TransformPoint(Origin);
            var target = parent.TransformPoint(Target);
            var direction = target - origin;

            var body = Object.Instantiate(VRSettingsManager.INST.ArrowBodyPrefab, origin, Quaternion.LookRotation(direction), _arrow.transform);
            var head = Object.Instantiate(VRSettingsManager.INST.ArrowHeadPrefab, target, Quaternion.LookRotation(direction), _arrow.transform);

            var localScale = body.transform.localScale;
            localScale = new Vector3(localScale.x, localScale.y, direction.magnitude * 0.5f);
            body.transform.localScale = localScale;
        }
        
        public GameObject[] GetCreatedGameObjects() => new[] { _arrow };

        public void Remove() {
            if (_arrow)
                Object.Destroy(_arrow);
        }
    }
}
