using System.Collections.Generic;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation.Elements {
    /** An element that will generate 3D objects depending on scene parameters */
    public abstract class Element {
        /** The name of this element */
        public readonly string Name;

        /** All parameters of this element */
        public List<IParam> Parameters { get; } = new();

        /** The origin of this element */
        public readonly ParamVector3 Origin;

        protected Element(string name, ParamVector3 origin) {
            Name = name;
            Parameters.Add(Origin = origin);
        }

        /** Render this element with its current properties and parameter values */
        public abstract RenderedObject BuildRendered();
    }
}
