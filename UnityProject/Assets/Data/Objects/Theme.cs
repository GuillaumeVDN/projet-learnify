using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Theme : ScriptableObject
    {
        public int idTheme;
        public string themeName;
        public string classLevel;
        public int idSubject;

        public void Init(int _idTheme, string _themeName, string _classLevel, int _idSubject)
        {
            idTheme = _idTheme;
            themeName = _themeName;
            classLevel = _classLevel;
            idSubject = _idSubject;
        }
    }
}
