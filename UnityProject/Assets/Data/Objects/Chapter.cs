namespace Data.Objects {
    public class Chapter {
        public readonly int IdChapter;
        public readonly string ChapterName;
        public readonly int IdTheme;

        public Chapter(int idChapter, string chapterName, int idTheme) {
            IdChapter = idChapter;
            ChapterName = chapterName;
            IdTheme = idTheme;
        }
    }
}