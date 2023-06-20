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

        public Institution(int idInstitution, string license, string institutionName, string street, int zipcode,
            string city, DateTime contractStart, DateTime contractEnd) {
            IdInstitution = idInstitution;
            License = license;
            InstitutionName = institutionName;
            Street = street;
            ZIPCode = zipcode;
            City = city;
            ContractStart = contractStart;
            ContractEnd = contractEnd;
        }
    }
}
