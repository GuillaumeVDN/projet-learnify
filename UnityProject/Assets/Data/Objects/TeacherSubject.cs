using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class TeacherSubject : ScriptableObject
    {
        public int idTeacher;
        public int idSubject;

        public void Init(int _idTeacher, int _idSubject)
        {
            idTeacher = _idTeacher;
            idSubject = _idSubject;
        }
    }
}
