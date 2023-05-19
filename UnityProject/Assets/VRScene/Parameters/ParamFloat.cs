namespace VRScene.Parameter {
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

            // if value is out of bounds after change, fix it
            CurrentValue.OnChange += (_, value) => {
                if (value < MinValue) CurrentValue.Value = MinValue;
                else if (value > MaxValue) CurrentValue.Value = MaxValue;
            };
        }

        /** Create a new fixed float parameter */
        public static ParamFloat of(float value) => new ParamFloat("<fixed param>", value, AllowChange.NOBODY);
    }
}
