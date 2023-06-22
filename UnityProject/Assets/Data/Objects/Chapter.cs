using System.Data.SqlClient;
using System.Windows.Input;
using UI;
using Utils;

namespace Data.Objects {
    public class Chapter {
        public int IdChapter { get; }
        public string ChapterName { get; }
        public int IdTheme { get; }

        public ICommand UIOpenPageCommand { get; }

        public Chapter(SqlDataReader reader) {
            IdChapter = reader.GetInt32(0);
            ChapterName = reader.GetString(1);
            IdTheme = reader.GetInt32(2);
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                PageRoot.INST.ShownChapter = this;
                PageRoot.INST.RefreshTree();
                PageRoot.INST.CommandSimulationsPage.Execute(null);
            });
        }
        
        public override string ToString() => $"IdChapter: {IdChapter}, ChapterName: {ChapterName}, IdTheme: {IdTheme}";
    }
}
