using System;
using System.Collections.Generic;
using VRScene.Elements;
using VRScene.Parameter;

namespace VRScene.Scene {
    /** A scene with parameters, elements, an execution flow and validation */
    public class Exercise : FlowScene {
        /** @return True if this exercise is correct in its current state, False otherwise */
        public Func<bool> Validate;
        
        public Exercise(string name, List<IParam> parameters, List<Element> elements, List<Step> steps,
            Func<bool> validate
        ) : base(name, parameters, elements, steps) {
            Validate = validate;
        }
    }
}