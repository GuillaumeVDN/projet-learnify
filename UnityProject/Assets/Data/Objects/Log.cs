using System;

namespace Data.Objects {
    public class Log {
        public int IdLog { get; }
        public int IdTeacher { get; }
        public int IdSimulation { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }
        public string Note { get; }

        public Log(int idLog, int idTeacher, int idSimulation, DateTime startTime, DateTime endTime, string note) {
            IdLog = idLog;
            IdTeacher = idTeacher;
            IdSimulation = idSimulation;
            StartTime = startTime;
            EndTime = endTime;
            Note = note;
        }
        
        public override string ToString() => $"IdLog: {IdLog}, IdTeacher: {IdTeacher}, IdSimulation: {IdSimulation}, StartTime: {StartTime}, EndTime: {EndTime}, Note: {Note}";
    }
}