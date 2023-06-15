using System.Windows.Input;
using Noesis;
using Utils;
using UnityEngine;

namespace TestUIMultipleXAMLPages {
    public class PageRoot : UserControl {
        
        private UserControl MyLoginPageInstance;
        private UserControl NiveauxPageInstance;
        private UserControl ThemesPageInstance;
        private UserControl ChapitresPageInstance;
        private UserControl SimulationsPageInstance;
        private UserControl SampleSimulationPageInstance;

        public ICommand CommandMyLoginPage { get; private set; }
        public ICommand CommandNiveauxPage { get; private set; }
        public ICommand CommandThemesPage { get; private set; }
        public ICommand CommandChapitresPage { get; private set; }
        public ICommand CommandSimulationsPage { get; private set; }
        public ICommand CommandSampleSimulationPage { get; private set; }
        private TextBox MyTextbox;
        public ICommand CommandPrintText { get; private set; }

        public PageRoot() {
            NoesisUnity.LoadComponent(this);
            DataContext = this;
            
            MyLoginPageInstance = (UserControl) FindName("MyLoginPageInstance");
            NiveauxPageInstance = (UserControl) FindName("NiveauxPageInstance");
            ThemesPageInstance = (UserControl) FindName("ThemesPageInstance");
            ChapitresPageInstance = (UserControl) FindName("ChapitresPageInstance");
            SimulationsPageInstance = (UserControl) FindName("SimulationsPageInstance");
            SampleSimulationPageInstance = (UserControl) FindName("SampleSimulationPageInstance");

            CommandMyLoginPage = new UIDelegateCommand(_ => SetActivePage(MyLoginPageInstance));
            CommandNiveauxPage = new UIDelegateCommand(_ => SetActivePage(NiveauxPageInstance));
            CommandThemesPage = new UIDelegateCommand(_ => SetActivePage(ThemesPageInstance));
            CommandChapitresPage = new UIDelegateCommand(_ => SetActivePage(ChapitresPageInstance));
            CommandSimulationsPage = new UIDelegateCommand(_ => SetActivePage(SimulationsPageInstance));
            CommandSampleSimulationPage = new UIDelegateCommand(_ => SetActivePage(SampleSimulationPageInstance));

            MyTextbox = (TextBox)FindName("mdp");
            CommandPrintText = new UIDelegateCommand(PrintText);
        }
        
        private void SetActivePage(UserControl page) {
            MyLoginPageInstance.Visibility = Visibility.Hidden;
            NiveauxPageInstance.Visibility = Visibility.Hidden;
            ThemesPageInstance.Visibility = Visibility.Hidden;
            ChapitresPageInstance.Visibility = Visibility.Hidden;
            SimulationsPageInstance.Visibility = Visibility.Hidden;
            SampleSimulationPageInstance.Visibility = Visibility.Hidden;
            page.Visibility = Visibility.Visible;
        }

         private void PrintText(object sender) {
            Debug.Log("Text: " + MyTextbox.Text);
            //CommandPage2();
        }

    }
}