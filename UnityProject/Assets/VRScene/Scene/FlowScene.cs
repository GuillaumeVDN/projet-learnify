using System.Collections.Generic;
using VRScene.Elements;
using VRScene.Parameter;

namespace VRScene.Scene {
    /** A scene with parameters, elements and an execution flow */
    public class FlowScene : Scene {
        /** The steps of this scene's execution flow */
        public readonly List<Step> Steps;
        
        public FlowScene(string name, List<Param<object>> parameters, List<Element> elements,
            List<Step> steps
        ) : base(name, parameters, elements) {
            Steps = steps;
        }
    }

    /** A step of a flow scene */
    public class Step {
        /** Parameters and the value that should be bound to them at this step */
        public readonly Dictionary<Param<object>, object> Values;

        /** Applicables and the elements they should be applied to at this step */
        public readonly Dictionary<Applicable, Element> ApplyBindings;

        public Step(Dictionary<Param<object>, object> values, Dictionary<Applicable, Element> applyBindings) {
            Values = values;
            ApplyBindings = applyBindings;
        }
    }
}