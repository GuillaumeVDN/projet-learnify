using System.Windows.Input;
using Noesis;
using Utils;
using UnityEngine;

namespace TestUIMultipleXAMLPages {
    public class PageRoot : UserControl {
        
        private UserControl MyPage1Instance;
        private UserControl MyPage2Instance;
        private UserControl MyPage3Instance;

        private UserControl MyPage4Instance;
        private UserControl MyPage5Instance;

        public ICommand CommandPage1 { get; private set; }
        public ICommand CommandPage2 { get; private set; }
        public ICommand CommandPage3 { get; private set; }
        public ICommand CommandPage4 { get; private set; }
        public ICommand CommandPage5 { get; private set; }
        
        private TextBox MyTextbox;
        public ICommand CommandPrintText { get; private set; }

        public PageRoot() {
            NoesisUnity.LoadComponent(this);
            DataContext = this;
            
            MyPage1Instance = (UserControl) FindName("MyPage1Instance");
            MyPage2Instance = (UserControl) FindName("MyPage2Instance");
            MyPage3Instance = (UserControl) FindName("MyPage3Instance");
            MyPage4Instance = (UserControl) FindName("MyPage4Instance");
            MyPage5Instance = (UserControl) FindName("MyPage5Instance");

            CommandPage1 = new UIDelegateCommand(_ => SetActivePage(MyPage1Instance));
            CommandPage2 = new UIDelegateCommand(_ => SetActivePage(MyPage2Instance));
            CommandPage3 = new UIDelegateCommand(_ => SetActivePage(MyPage3Instance));
            CommandPage4 = new UIDelegateCommand(_ => SetActivePage(MyPage4Instance));
            CommandPage5 = new UIDelegateCommand(_ => SetActivePage(MyPage5Instance));

            MyTextbox = (TextBox)FindName("mdp");
            CommandPrintText = new UIDelegateCommand(PrintText);
        }
        
        private void SetActivePage(UserControl page) {
            MyPage1Instance.Visibility = Visibility.Hidden;
            MyPage2Instance.Visibility = Visibility.Hidden;
            MyPage3Instance.Visibility = Visibility.Hidden;
            MyPage4Instance.Visibility = Visibility.Hidden;
            MyPage5Instance.Visibility = Visibility.Hidden;
            page.Visibility = Visibility.Visible;
        }

         private void PrintText(object sender) {
            Debug.Log("Text: " + MyTextbox.Text);
            //CommandPage2();
        }

    }
}