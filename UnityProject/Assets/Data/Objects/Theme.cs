namespace Data.Objects {
    public class Theme {
        public readonly int IdTheme;
        public readonly string ThemeName;
        public readonly string ClassLevel;
        public readonly int IdSubject;

        public Theme(int idTheme, string themeName, string classLevel, int idSubject) {
            IdTheme = idTheme;
            ThemeName = themeName;
            ClassLevel = classLevel;
            IdSubject = idSubject;
        }
    }
}
