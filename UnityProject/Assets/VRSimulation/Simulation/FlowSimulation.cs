using System.Collections.Generic;
using JetBrains.Annotations;
using VRSimulation.Elements;
using VRSimulation.Parameter;

namespace Simulation.Simulation {
    /** A scene with parameters, elements and an execution flow */
    public class FlowVRSimulation : VRSimulation {
        /** The steps of this scene's execution flow */
        public readonly List<Step> Steps;
        
        public FlowVRSimulation(string name, List<IParam> parameters, List<Element> elements,
            List<Step> steps
        ) : base(name, parameters, elements) {
            Steps = steps;
        }

        /** Start the scene flow (to first step) */
        public void Start() {
            throw new System.NotImplementedException();
        }

        /** Go to the next scene flow step */
        public void NextStep() {
            throw new System.NotImplementedException();
        }

        /** Go to the previous scene flow step */
        public void PreviousStep() {
            throw new System.NotImplementedException();
        }
        
        /** Stop the scene flow and reset elements to their initial values */
        public void Stop() {
            throw new System.NotImplementedException();
        }
    }

    /** A step of a flow scene */
    public class Step {
        /** Parameters and the value that should be bound to them at this step */
        [CanBeNull] public readonly Dictionary<IParam, object> Values;

        /** Applicables and the elements they should be applied to at this step */
        [CanBeNull] public readonly Dictionary<Applicable, Element> ApplyBindings;

        public Step(Dictionary<IParam, object> values = null, Dictionary<Applicable, Element> applyBindings = null) {
            Values = values;
            ApplyBindings = applyBindings;
        }
    }
}