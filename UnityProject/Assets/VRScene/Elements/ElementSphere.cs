using VRScene.Parameter;
using VRScene.Render;

namespace VRScene.Elements {
    /** An element that will generate a 3D sphere from its radius parameter */
    public class ElementSphere : Element {
        /** The radius parameter of this sphere */
        public readonly ParamFloat Radius;

        public ElementSphere(string name, ParamVector3 origin,
            ParamFloat radius
        ) : base(name, origin) {
            Radius = radius;
        }

        public override RenderedObject BuildRendered() {
            throw new System.NotImplementedException();
        }
    }
}