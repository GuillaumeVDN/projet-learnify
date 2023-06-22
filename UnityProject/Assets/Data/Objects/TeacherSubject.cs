namespace Data.Objects {
    public class TeacherSubject {
        public int IdTeacher { get; }
        public int IdSubject { get; }

        public TeacherSubject(int idTeacher, int idSubject) {
            IdTeacher = idTeacher;
            IdSubject = idSubject;
        }
        
        public override string ToString() => $"IdTeacher: {IdTeacher}, IdSubject: {IdSubject}";
    }
}