using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Simulation : ScriptableObject
    {
        public int idSimulation;
        public string simulationName;
        public int idChapter;
        public int type;

        public void Init(int _idSimulation, string _simulationName, int _idChapter, int _type)
        {
            idSimulation = _idSimulation;
            simulationName = _simulationName;
            idChapter = _idChapter;
            type = _type;
        }
    }
}
