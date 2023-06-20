using UnityEngine;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation.Elements {
    /** An element that will generate a 3D cuboid from its dimensions parameters */
    public class ElementCuboid : Element {
        /** The X dimension parameter of this cuboid */
        public readonly ParamFloat DimensionX;

        /** The Y dimension parameter of this cuboid */
        public readonly ParamFloat DimensionY;

        /** The Z dimension parameter of this cuboid */
        public readonly ParamFloat DimensionZ;

        public ElementCuboid(string name, ParamVector3 origin,
            ParamFloat dimensionX, ParamFloat dimensionY, ParamFloat dimensionZ
        ) : base(name, origin) {
            Parameters.Add(DimensionX = dimensionX);
            Parameters.Add(DimensionY = dimensionY);
            Parameters.Add(DimensionZ = dimensionZ);
        }

        public override RenderedObject BuildRendered() =>
            new RenderedCuboid(new Vector3(
                DimensionX.CurrentValue.Value,
                DimensionY.CurrentValue.Value,
                DimensionZ.CurrentValue.Value
            ));

        public void ApplyTo(Element element) {
            throw new System.NotImplementedException();
        }
    }
}
