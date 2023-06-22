
using System.Data.SqlClient;
using System.Windows.Input;
using UI;
using Utils;

namespace Data.Objects {
    public class Subject {
        public int IdSubject { get; }
        public string SubjectName { get; }
        
        public ICommand UIOpenPageCommand { get; }

        public Subject(SqlDataReader reader) {
            IdSubject = reader.GetInt32(0);
            SubjectName = reader.GetString(1);
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownSubject = this;
                PageRoot.INST.RefreshTree();
                PageRoot.INST.CommandThemesPage.Execute(null);
            });
        }
        
        public override string ToString() => $"IdSubject: {IdSubject}, SubjectName: {SubjectName}";
    }
}
