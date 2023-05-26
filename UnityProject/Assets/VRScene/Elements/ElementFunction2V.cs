using System.Collections.Generic;
using VRScene.Parameter;
using VRScene.Render;

namespace VRScene.Elements {
    /** An element that will generate a 3D mesh from a formula and its various parameters */
    public class ElementFunction2V : Element {
        /** The X variable parameter of this function */
        public readonly ParamFloat VariableX;

        /** The Y variable parameter of this function */
        public readonly ParamFloat VariableY;

        /** The optional parameter of this function */
        public readonly Dictionary<char, ParamFloat> FunctionParameters;
        
        /** The formula used to compute this function */
        public readonly string Formula;

        public ElementFunction2V(string name, ParamVector3 origin,
            ParamFloat variableX, ParamFloat variableY, Dictionary<char, ParamFloat> functionParameters, string formula
        ) : base(name, origin) {
            VariableX = variableX;
            VariableY = variableY;
            FunctionParameters = functionParameters;
            Formula = formula;
        }

        public override RenderedObject BuildRendered() {
            throw new System.NotImplementedException();
        }
    }
}