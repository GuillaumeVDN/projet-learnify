using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Teacher : ScriptableObject
    {
        public int idTeacher;
        public string firstName;
        public string lastName;
        public bool active;
        public DateTime usageTime;
        public int idInstitution;

        public void Init(int _idTeacher, string _firstName, string _lastName, bool _active, DateTime _usageTime, int _idInstitution)
        {
            idTeacher = _idTeacher;
            firstName = _firstName;
            lastName = _lastName;
            active = _active;
            usageTime = _usageTime;
            idInstitution = _idInstitution;
        }
    }
}