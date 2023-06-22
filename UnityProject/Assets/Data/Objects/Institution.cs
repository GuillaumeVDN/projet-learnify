using System;

namespace Data.Objects {
    public class Institution {
        public int IdInstitution { get; }
        public string License { get; }
        public string InstitutionName { get; }
        public string Street { get; }
        public int ZIPCode { get; }
        public string City { get; }
        public DateTime ContractStart { get; }
        public DateTime ContractEnd { get; }

        public Institution(SqlDataReader reader) {

            IdInstitution = reader.GetInt32(0);
            License = reader.GetString(1);
            InstitutionName = reader.GetString(2);
            Street = reader.GetString(3);
            ZIPCode = reader.GetInt32(4);
            City = reader.GetString(5);
            ContractStart = reader.GetDateTime(6);
            ContractEnd = reader.GetDateTime(7);
        }
    }
}
