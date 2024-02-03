using System;
using System.Data.SqlClient;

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
            UsageTime = !reader.IsDBNull(4) ? reader.GetDateTime(4) : DateTime.UnixEpoch;
            IdInstitution = reader.GetInt32(5);
        }
        
        public override string ToString() => $"IdTeacher: {IdTeacher}, FirstName: {FirstName}, LastName: {LastName}, IsActive: {IsActive}, UsageTime: {UsageTime}, IdInstitution: {IdInstitution}";
    }
}
