using System.Collections.Generic;
using VRScene.Elements;
using VRScene.Parameter;

namespace VRScene.Scene {
    /** A scene with parameters and elements */
    public class Scene {
        /** The name of this scene */
        public readonly string Name;

        /** The parameters of this scene */
        public readonly List<Param<object>> Parameters;

        /** The elements of this scene */
        public readonly List<Element> Elements;

        public Scene(string name, List<Param<object>> parameters, List<Element> elements) {
            Name = name;
            Parameters = parameters;
            Elements = elements;
        }
    }
}