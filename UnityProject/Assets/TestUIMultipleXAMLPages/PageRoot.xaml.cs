using System.Windows.Input;
using Noesis;
using Utils;

namespace TestUIMultipleXAMLPages {
    public class PageRoot : UserControl {
        
        private UserControl MyPage1Instance;
        private UserControl MyPage2Instance;
        private UserControl MyPage3Instance;

        public ICommand CommandPage1 { get; private set; }
        public ICommand CommandPage2 { get; private set; }
        public ICommand CommandPage3 { get; private set; }
        
        public PageRoot() {
            InitializeComponent();
        }

        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
            DataContext = this;
            
            MyPage1Instance = (UserControl) FindName("MyPage1Instance");
            MyPage2Instance = (UserControl) FindName("MyPage2Instance");
            MyPage3Instance = (UserControl) FindName("MyPage3Instance");

            CommandPage1 = new UIDelegateCommand(_ => SetActivePage(MyPage1Instance));
            CommandPage2 = new UIDelegateCommand(_ => SetActivePage(MyPage2Instance));
            CommandPage3 = new UIDelegateCommand(_ => SetActivePage(MyPage3Instance));
        }
        
        private void SetActivePage(UserControl page) {
            MyPage1Instance.Visibility = Visibility.Hidden;
            MyPage2Instance.Visibility = Visibility.Hidden;
            MyPage3Instance.Visibility = Visibility.Hidden;
            page.Visibility = Visibility.Visible;
        }

    }
}