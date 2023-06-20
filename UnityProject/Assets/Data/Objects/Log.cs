using System;

namespace Data.Objects {
    public class Log {
        public readonly int IdLog;
        public readonly int IdTeacher;
        public readonly int IdSimulation;
        public readonly DateTime StartTime;
        public readonly DateTime EndTime;
        public readonly string Note;

        public Log(int idLog, int idTeacher, int idSimulation, DateTime startTime, DateTime endTime, string note) {
            IdLog = idLog;
            IdTeacher = idTeacher;
            IdSimulation = idSimulation;
            StartTime = startTime;
            EndTime = endTime;
            Note = note;
        }
    }
}