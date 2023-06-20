
namespace Data.Objects {
    public class Subject {
        public readonly int IdSubject;
        public readonly string SubjectName;

        public Subject(int _idSubject, string _subjectName) {
            IdSubject = _idSubject;
            SubjectName = _subjectName;
        }
    }
}