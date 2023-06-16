using System.Collections.Generic;
using VRSimulation.Elements;
using VRSimulation.Parameter;

namespace Simulation.Simulation {
    /** A scene with parameters and elements */
    public class VRSimulation {
        /** The name of this scene */
        public readonly string Name;

        /** The parameters of this scene */
        public readonly List<IParam> Parameters;

        /** The elements of this scene */
        public readonly List<Element> Elements;
        
        public VRSimulation(string name, List<IParam> parameters, List<Element> elements) {
            Name = name;
            Parameters = parameters;
            Elements = elements;
        }
    }
}