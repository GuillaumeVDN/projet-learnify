using UnityEngine;

namespace VRScene.Parameter {
    /** A Vector3 parameter that will have an influence on the scene */
    public class ParamVector3 : Param<Vector3> {
        public ParamVector3(string name, Vector3 defaultValue, AllowChange whoCanChange = AllowChange.EVERYONE) : base(
            name, defaultValue, whoCanChange) {
        }
        
        /** Create a new fixed Vector3 parameter */
        public static ParamVector3 of(Vector3 value) => new ParamVector3("<fixed param>", value, AllowChange.NOBODY);
    }
}