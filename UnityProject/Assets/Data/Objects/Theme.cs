using System.Windows.Input;
using UI;
using Utils;

namespace Data.Objects {
    public class Theme {
        public int IdTheme { get; }
        public string ThemeName { get; }
        public string ClassLevel { get; }
        public int IdSubject { get; }

        public ICommand UIOpenPageCommand { get; }

        public Theme(int idTheme, string themeName, string classLevel, int idSubject) {
            IdTheme = idTheme;
            ThemeName = themeName;
            ClassLevel = classLevel;
            IdSubject = idSubject;
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownTheme = this;
                PageRoot.INST.RefreshShownTree();
                PageRoot.INST.CommandChapitresPage.Execute(null);
            });
        }
    }
}
