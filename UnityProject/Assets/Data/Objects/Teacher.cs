using System;

namespace Data.Objects {
    public class Teacher {
        public int IdTeacher { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public bool IsActive { get; }
        public DateTime UsageTime { get; }
        public int IdInstitution { get; }

        public Teacher(SqlDataReader reader) {
            IdTeacher = reader.GetInt32(0);
            FirstName = reader.GetString(1);
            LastName = reader.GetString(2);
            IsActive = reader.GetBoolean(3);
            UsageTime = reader.GetDateTime(4);
            IdInstitution = reader.GetInt32(5);
        }
    }
}
