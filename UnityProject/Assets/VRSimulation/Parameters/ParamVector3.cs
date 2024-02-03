using UnityEngine;

namespace VRSimulation.Parameter {
    /** A Vector3 parameter that will have an influence on the scene */
    public class ParamVector3 : Param<Vector3> {
        public ParamVector3(string name, Vector3 defaultValue, AllowChange whoCanChange = AllowChange.EVERYONE) : base(
            name, defaultValue, whoCanChange) {
        }

        public ParamVector3(Vector3 fixedValue) : this("<fixed param>", fixedValue, AllowChange.NOBODY) {
        }
    }
}