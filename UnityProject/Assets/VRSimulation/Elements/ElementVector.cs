using UnityEngine;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation.Elements {
    /** An element that will generate a 3D vector arrow to a certain target parameter.
     * It can also be applied to other elements as a force. */
    public class ElementVector : Element, Applicable {
        /** The target parameter of this force */
        public readonly ParamVector3 Target;
        
        /** The force multiplier when applied to other elements */
        public readonly ParamFloat ForceMultiplier;

        public ElementVector(string name, ParamVector3 origin,
            ParamVector3 target, ParamFloat forceMultiplier
        ) : base(name, origin) {
            Parameters.Add(Target = target);
            Parameters.Add(ForceMultiplier = forceMultiplier);
        }

        public override RenderedObject BuildRendered() =>
            new RenderedArrow(Origin.CurrentValue.Value, Target.CurrentValue.Value);

        public void ApplyTo(Element element) {
            var rendered = ActiveSimulation.INST.Rendered[element];
            foreach (var obj in rendered.GetCreatedGameObjects()) {
                var comp = obj.GetComponent<Rigidbody>();
                if (comp) {
                    var force = (Target.CurrentValue.Value - Origin.CurrentValue.Value) * ForceMultiplier.CurrentValue.Value;
                    comp.useGravity = true;
                    comp.AddForce(force, ForceMode.Impulse);
                }
            }
        }
    }
}
