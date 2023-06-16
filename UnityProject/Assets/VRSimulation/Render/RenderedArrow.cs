using UnityEngine;

namespace VRSimulation.Render {
    /** An arrow visual that will be added to the scene */
    public class RenderedArrow : RenderedObject {
        /** The origin of the arrow */
        public readonly Vector3 Origin;

        /** The end point of the arrow */
        public readonly Vector3 Target;
        
        private readonly float ArrowLength = 1f;
        private readonly float ArrowWidth = 0.2f;
        private GameObject _arrow;
        private LineRenderer _renderer;

        public RenderedArrow(Vector3 origin, Vector3 target) {
            Origin = origin;
            Target = target;
        }

        public void Create(Transform parent, Vector3 position) {
            _arrow = new GameObject("Arrow", typeof(LineRenderer));
            _arrow.transform.parent = parent;
            _arrow.transform.localPosition = position;
            
            _renderer = _arrow.GetComponent<LineRenderer>();
            _renderer.positionCount = 5;  // 2 lines for the body and 3 vertices for the arrowhead
            _renderer.startWidth = ArrowLength;
            _renderer.endWidth = ArrowWidth;
            
            var arrowTop = Target + _arrow.transform.up * ArrowWidth;
            var arrowBottom = Target - _arrow.transform.up * ArrowWidth;
            _renderer.SetPosition(0, Origin);
            _renderer.SetPosition(1, Target);
            _renderer.SetPosition(2, arrowTop);
            _renderer.SetPosition(3, Target);
            _renderer.SetPosition(4, arrowBottom);
        }

        public void Remove() {
            if (_arrow)
                GameObject.Destroy(_arrow);
        }
    }
}