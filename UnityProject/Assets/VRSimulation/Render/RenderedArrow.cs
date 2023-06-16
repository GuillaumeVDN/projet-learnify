using System.Collections.Generic;
using UnityEngine;

namespace VRSimulation.Render {
    /** An arrow visual that will be added to the scene */
    public class RenderedArrow : RenderedObject {
        /** The origin of the arrow */
        public readonly Vector3 Origin;

        /** The end point of the arrow */
        public readonly Vector3 Target;
        
        private const int arrowHeadsCount = 100;
        private const float arrowHeadSpacing = 0.1f;
        private const float arrowHeadDist = 0.15f;
        private const float angleStep = 360f / arrowHeadsCount;
        private const float lineWidth = 0.025f;
        private readonly Color lineColor = Color.red;
        
        private GameObject _arrow;
        private LineRenderer _arrowBody;
        private readonly List<LineRenderer> _arrowHeads = new();

        public RenderedArrow(Vector3 origin, Vector3 target) {
            Origin = origin;
            Target = target;
        }

        public void Create(Transform parent, Vector3 position) {
            _arrow = new GameObject("Arrow");
            _arrow.transform.parent = parent;
            _arrow.transform.localPosition = position;
            
            _arrowBody = CreateLineRenderer(_arrow);
            _arrowBody.SetPosition(0, Origin);
            _arrowBody.SetPosition(1, Target);

            var diff = Target - Origin;
            var headDiff = -diff * arrowHeadDist;
            for (var i = 0; i < arrowHeadsCount; i++) {
                var child = CreateLineRenderer(_arrow);
                _arrowHeads.Add(child);
                
                var rotation = Quaternion.AngleAxis(angleStep * i, diff);
                var arrowHeadDirection = rotation * Quaternion.Euler(0, 180f, 0) * Vector3.forward;
                child.SetPosition(0, Target);
                child.SetPosition(1, Target + arrowHeadDirection * arrowHeadSpacing + headDiff);
            }
        }
        
        private LineRenderer CreateLineRenderer(GameObject parent) {
            var child = new GameObject();
            child.transform.parent = parent.transform;
            
            var line = child.AddComponent<LineRenderer>();
            line.material = new Material(Shader.Find("Unlit/Color"));
            line.material.color = lineColor;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.positionCount = 2;
            line.useWorldSpace = true;
            return line;
        }

        public void Remove() {
            if (_arrow)
                GameObject.Destroy(_arrow);
        }
    }
}