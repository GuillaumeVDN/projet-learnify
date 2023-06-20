using System;

namespace Data.Objects {
    public class Teacher {
        public int IdTeacher { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public bool IsActive { get; }
        public DateTime UsageTime { get; }
        public int IdInstitution { get; }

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
