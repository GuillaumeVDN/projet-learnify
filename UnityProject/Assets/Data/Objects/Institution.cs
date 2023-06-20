using System;

namespace Data.Objects {
    public class Institution {
        public readonly int IdInstitution;
        public readonly string License;
        public readonly string InstitutionName;
        public readonly string Street;
        public readonly int ZIPCode;
        public readonly string City;
        public readonly DateTime ContractStart;
        public readonly DateTime ContractEnd;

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
