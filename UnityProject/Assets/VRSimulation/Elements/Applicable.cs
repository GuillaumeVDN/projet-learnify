namespace VRSimulation.Elements {
    /** Something that can be applied to an element */
    public interface Applicable {
        /** Apply this to the given element */
        void ApplyTo(Element element);
    }
}
