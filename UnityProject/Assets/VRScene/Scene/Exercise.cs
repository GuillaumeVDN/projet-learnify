using System.Collections.Generic;
using VRScene.Elements;
using VRScene.Parameter;

namespace VRScene.Scene {
    /** A scene with parameters, elements, an execution flow and validation */
    public abstract class Exercise : FlowScene {
        public Exercise(string name, List<Param<object>> parameters, List<Element> elements, List<Step> steps
        ) : base(name, parameters, elements, steps) {
        }

        /** @return True if this exercise is correct in its current state, False otherwise */
        public abstract bool Validate();
    }
}