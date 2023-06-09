using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Subject : ScriptableObject
    {
        public int idSubject;
        public string subjectName;

        public void Init(int _idSubject, string _subjectName)
        {
            idSubject = _idSubject;
            subjectName = _subjectName;
        }
    }
}
