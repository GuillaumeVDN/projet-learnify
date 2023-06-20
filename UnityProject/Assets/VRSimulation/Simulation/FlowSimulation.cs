using System.Collections.Generic;
using JetBrains.Annotations;
using VRSimulation.Elements;
using VRSimulation.Parameter;

namespace VRSimulation {
    /** A scene with parameters, elements and an execution flow */
    public class FlowSimulation : Simulation {
        /** The steps of this scene's execution flow */
        public readonly List<Step> Steps;
        private int _currentStep = -1;
        
        public FlowSimulation(string name, List<IParam> parameters, List<Element> elements,
            List<Step> steps
        ) : base(name, parameters, elements) {
            Steps = steps;
        }
        
        /** Start the scene flow */
        public void Start() {
            _currentStep = -1;
            NextStep();
        }

        /** Go to the next scene flow step */
        public void NextStep() {
            if (_currentStep + 1 < Steps.Count)
                Steps[++_currentStep].Apply();
        }

        /** Go to the previous scene flow step */
        public void PreviousStep() {
            if (_currentStep > 0)
                Steps[--_currentStep].Apply();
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
        
        /** Apply the step to the scene */
        public void Apply() {
            if (Values != null)
                foreach (var (key, value) in Values)
                    if (key is ParamFloat fl) fl.CurrentValue.Value = (float) value;
                    else if (key is ParamVector3 vec) vec.CurrentValue.Value = (UnityEngine.Vector3) value;
                    else if (key is ParamString str) str.CurrentValue.Value = (string) value;
                    else throw new System.NotImplementedException();
            
            if (ApplyBindings != null)
                foreach (var (key, value) in ApplyBindings)
                    key.ApplyTo(value);
        }
    }
}
