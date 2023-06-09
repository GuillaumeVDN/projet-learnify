using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Log : ScriptableObject
    {
        public int idLog;
        public int idTeacher;
        public int idSimulation;
        public DateTime startTime;
        public DateTime endTime;
        public string note;

        public void Init(int _idLog, int _idTeacher, int _idSimulation, DateTime _startTime, DateTime _endTime, string _note)
        {
            idLog = _idLog;
            idTeacher = _idTeacher;
            idSimulation = _idSimulation;
            startTime = _startTime;
            endTime = _endTime;
            note = _note;
        }
    }
}
