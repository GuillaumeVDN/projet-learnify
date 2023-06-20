using System;

namespace Data.Objects {
    public class Teacher {
        public readonly int IdTeacher;
        public readonly string FirstName;
        public readonly string LastName;
        public readonly bool IsActive;
        public readonly DateTime UsageTime;
        public readonly int IdInstitution;

        public Teacher(int idTeacher, string firstName, string lastName, bool isActive, DateTime usageTime, int idInstitution) {
            IdTeacher = idTeacher;
            FirstName = firstName;
            LastName = lastName;
            IsActive = isActive;
            UsageTime = usageTime;
            IdInstitution = idInstitution;
        }
    }
}
