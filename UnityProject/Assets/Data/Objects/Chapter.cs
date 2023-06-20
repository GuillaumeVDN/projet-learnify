using System.Windows.Input;
using UI;
using Utils;

namespace Data.Objects {
    public class Chapter {
        public int IdChapter { get; }
        public string ChapterName { get; }
        public int IdTheme { get; }

        public ICommand UIOpenPageCommand { get; }

        public Chapter(int idChapter, string chapterName, int idTheme) {
            IdChapter = idChapter;
            ChapterName = chapterName;
            IdTheme = idTheme;
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownChapter = this;
                PageRoot.INST.RefreshShownTree();
                PageRoot.INST.CommandSimulationsPage.Execute(null);
            });
        }
    }
}
