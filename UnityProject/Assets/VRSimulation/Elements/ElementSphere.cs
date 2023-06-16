using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation.Elements {
    /** An element that will generate a 3D sphere from its radius parameter */
    public class ElementSphere : Element {
        /** The radius parameter of this sphere */
        public readonly ParamFloat Radius;

        public ElementSphere(string name, ParamVector3 origin,
            ParamFloat radius
        ) : base(name, origin) {
            Parameters.Add(Radius = radius);
        }

        public override RenderedObject BuildRendered() =>
            new RenderedSphere(Radius.CurrentValue.Value);

    }
}