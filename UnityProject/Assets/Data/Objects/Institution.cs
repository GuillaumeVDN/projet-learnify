using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Institution : ScriptableObject
    {
        public int idInstitution;
        public string license;
        public string institutionName;
        public string street;
        public int zipcode;
        public string city;
        public DateTime contractStart;
        public DateTime contractEnd;

        public void Init(int _idInstitution, string _license, string _institutionName, string _street, int _zipcode, string _city, DateTime _contractStart, DateTime _contractEnd)
        {
            idInstitution = _idInstitution;
            license = _license;
            institutionName = _institutionName;
            street = _street;
            zipcode = _zipcode;
            city = _city;
            contractStart = _contractStart;
            contractEnd = _contractEnd;
        }
    }
}
