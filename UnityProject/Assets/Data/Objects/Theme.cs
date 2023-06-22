using System.Data.SqlClient;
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

        public Theme(SqlDataReader reader) {
            IdTheme = reader.GetInt32(0);
            ThemeName = reader.GetString(1);
            ClassLevel = reader.GetString(2);
            IdSubject = reader.GetInt32(3);
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownTheme = this;
                PageRoot.INST.RefreshTree();
                PageRoot.INST.CommandChapitresPage.Execute(null);
            });
        }
        
        public override string ToString() => $"IdTheme: {IdTheme}, ThemeName: {ThemeName}, ClassLevel: {ClassLevel}, IdSubject: {IdSubject}";
    }
}
