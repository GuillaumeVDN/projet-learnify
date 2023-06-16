using VRScene.Parameter;
using VRScene.Render;

namespace VRScene.Elements {
    /** An element that will generate a 3D vector arrow to a certain target parameter.
     * It can also be applied to other elements as a force. */
    public class ElementVector : Element, Applicable {
        /** The target parameter of this force */
        public readonly ParamVector3 Target;

        public ElementVector(string name, ParamVector3 origin,
            ParamVector3 target
        ) : base(name, origin) {
            Target = target;
        }

        public override RenderedObject BuildRendered() {
            throw new System.NotImplementedException();
        }

        public void ApplyTo(Element element) {
            throw new System.NotImplementedException();
        }
    }
}