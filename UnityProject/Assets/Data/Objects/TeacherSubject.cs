namespace Data.Objects {
    public class TeacherSubject {
        public readonly int IdTeacher;
        public readonly int IdSubject;

        public TeacherSubject(int idTeacher, int idSubject) {
            IdTeacher = idTeacher;
            IdSubject = idSubject;
        }
    }
}