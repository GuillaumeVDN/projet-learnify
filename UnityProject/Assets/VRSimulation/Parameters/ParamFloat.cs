namespace VRSimulation.Parameter {
    /** A float parameter that will have an influence on the scene */
    public class ParamFloat : Param<float> {
        /** The minimum value this parameter can have */
        public readonly float MinValue;

        /** The maximum value this parameter can have */
        public readonly float MaxValue;

        public ParamFloat(string name, float defaultValue, AllowChange whoCanChange = AllowChange.EVERYONE,
            float minValue = float.MinValue, float maxValue = float.MaxValue
        ) : base(name, defaultValue, whoCanChange) {
            MinValue = minValue;
            MaxValue = maxValue;
        }

        public ParamFloat(float fixedValue) : this("<fixed param>", fixedValue, AllowChange.NOBODY) {
        }
    }
}