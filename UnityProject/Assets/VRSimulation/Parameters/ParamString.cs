namespace VRSimulation.Parameter {
    /** A string parameter that will have an influence on the scene */
    public class ParamString : Param<string> {
        public ParamString(string name, string defaultValue, AllowChange whoCanChange = AllowChange.EVERYONE) : base(
            name, defaultValue, whoCanChange) {
        }

        public ParamString(string fixedValue) : this("<fixed param>", fixedValue, AllowChange.NOBODY) {
        }
    }
}
