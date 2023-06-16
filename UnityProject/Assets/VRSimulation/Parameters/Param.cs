using Utils;

namespace VRSimulation.Parameter {
    
    /** A parameter that will have an influence on the scene */
    public interface IParam {
        /** The name of this parameter */
        public string Name { get; }

        /** Who's allowed to change this parameter */
        public AllowChange WhoCanChange { get; }
    }
    
    /** A parameter that will have an influence on the scene */
    public class Param<T> : IParam {
        public string Name { get; }
        public AllowChange WhoCanChange { get; }

        /** The default value of this parameter */
        public readonly T DefaultValue;

        /** The current value of this parameter and an event that's called when it changes */
        public readonly WatchableProperty<T> CurrentValue;

        public Param(string name, T defaultValue, AllowChange whoCanChange = AllowChange.EVERYONE) {
            Name = name;
            DefaultValue = defaultValue;
            WhoCanChange = whoCanChange;
            CurrentValue = new WatchableProperty<T>(defaultValue);
            CurrentValue = new WatchableProperty<T>(DefaultValue);
        }
    }

    /** Represents who's allowed to change a parameter */
    public enum AllowChange {
        /** Only the teacher is allowed to change the parameter */
        TEACHER,
        
        /** Only the student is allowed to change the parameter */
        STUDENT,
        
        /** Both the teacher and student can change the parameter */
        EVERYONE,
        
        /** Neither the teacher and student can change the parameter */
        NOBODY,
    }

    public static class AllowChangeMethods {
        public static bool StudentCanChange(this AllowChange change) =>
            change is AllowChange.EVERYONE or AllowChange.STUDENT;
        
        public static bool TeacherCanChange(this AllowChange change) =>
            change is AllowChange.EVERYONE or AllowChange.TEACHER;
    }
}
