using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Admin : ScriptableObject
    {
        public int idAdmin;
        public bool active;
        public int idInstitution;

        public void Init(int _idAdmin, bool _active, int _idInstitution)
        {
            idAdmin = _idAdmin;
            active = _active;
            idInstitution = _idInstitution;
        }
    }
}
