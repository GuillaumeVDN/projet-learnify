
using System.Windows.Input;
using UI;
using Utils;

namespace Data.Objects {
    public class Subject {
        public int IdSubject { get; }
        public string SubjectName { get; }
        
        public ICommand UIOpenPageCommand { get; }

        public Subject(int _idSubject, string _subjectName) {
            IdSubject = _idSubject;
            SubjectName = _subjectName;
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownSubject = this;
                PageRoot.INST.RefreshShownTree();
                PageRoot.INST.CommandThemesPage.Execute(null);
            });
        }
    }
}
