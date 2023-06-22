using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Data;
using Data.Objects;
using Noesis;
using Unity.VisualScripting;
using Utils;
using UnityEngine;

namespace UI {
    public class PageRoot : UserControl {
        private static PageRoot _instance;
        public static PageRoot INST => _instance;

        private UserControl LoginPageInstance;
        private UserControl SubjectsPageInstance;
        private UserControl ThemesPageInstance;
        private UserControl ChapitresPageInstance;
        private UserControl SimulationsPageInstance;
        private UserControl SimulationPageInstance;

        private TextBlock ThemesBreadcrumb;
        private TextBlock ChaptersBreadcrumb;
        private TextBlock SimulationsBreadcrumb;
        private TextBlock SimulationBreadcrumb;

        public ICommand CommandLoginPage { get; }
        public ICommand CommandSubjectsPage { get; }
        public ICommand CommandThemesPage { get; }
        public ICommand CommandChapitresPage { get; }
        public ICommand CommandSimulationsPage { get; }
        public ICommand CommandSimulationPage { get; }
        private TextBox MyTextbox;
        public ICommand CommandPrintText { get; }

        public ObservableCollection<Subject> ShownSubjects { get; } = new(DataContainer.INST.Subjects.Values);
        public Subject ShownSubject { get; set; }
        public ObservableCollection<Theme> ShownThemes { get; } = new();
        public Theme ShownTheme { get; set; }
        public ObservableCollection<Chapter> ShownChapters { get; } = new();
        public Chapter ShownChapter { get; set; }
        public ObservableCollection<Simulation> ShownSimulations { get; } = new();
        public Simulation ShownSimulation { get; set; }

        public PageRoot() {
            _instance = this;

            NoesisUnity.LoadComponent(this);
            DataContext = this;

            LoginPageInstance = (UserControl) FindName("LoginPageInstance");
            SubjectsPageInstance = (UserControl) FindName("SubjectsPageInstance");
            ThemesPageInstance = (UserControl) FindName("ThemesPageInstance");
            ChapitresPageInstance = (UserControl) FindName("ChapitresPageInstance");
            SimulationsPageInstance = (UserControl) FindName("SimulationsPageInstance");
            SimulationPageInstance = (UserControl) FindName("SimulationPageInstance");

            ThemesBreadcrumb = (TextBlock) ThemesPageInstance.FindName("Breadcrumb");
            ChaptersBreadcrumb = (TextBlock) ChapitresPageInstance.FindName("Breadcrumb");
            SimulationsBreadcrumb = (TextBlock) SimulationsPageInstance.FindName("Breadcrumb");
            SimulationBreadcrumb = (TextBlock) SimulationPageInstance.FindName("Breadcrumb");
            
            CommandLoginPage = new UIDelegateCommand(_ => SetActivePage(LoginPageInstance));
            CommandSubjectsPage = new UIDelegateCommand(_ => SetActivePage(SubjectsPageInstance));
            CommandThemesPage = new UIDelegateCommand(_ => SetActivePage(ThemesPageInstance));
            CommandChapitresPage = new UIDelegateCommand(_ => SetActivePage(ChapitresPageInstance));
            CommandSimulationsPage = new UIDelegateCommand(_ => SetActivePage(SimulationsPageInstance));
            CommandSimulationPage = new UIDelegateCommand(_ => SetActivePage(SimulationPageInstance));

            MyTextbox = (TextBox) FindName("mdp");
            CommandPrintText = new UIDelegateCommand(PrintText);
        }

        private void SetActivePage(UserControl page) {
            LoginPageInstance.Visibility = Visibility.Hidden;
            SubjectsPageInstance.Visibility = Visibility.Hidden;
            ThemesPageInstance.Visibility = Visibility.Hidden;
            ChapitresPageInstance.Visibility = Visibility.Hidden;
            SimulationsPageInstance.Visibility = Visibility.Hidden;
            SimulationPageInstance.Visibility = Visibility.Hidden;
            page.Visibility = Visibility.Visible;
            
            VRSettingsManager.INST.StudentPOV.enabled = SimulationPageInstance.Visibility == Visibility.Visible;

            ThemesBreadcrumb.Text = ShownSubject?.SubjectName;
            ChaptersBreadcrumb.Text = KeepLastXChars(ShownSubject?.SubjectName + " > " + ShownTheme?.ThemeName, 40);
            SimulationsBreadcrumb.Text = KeepLastXChars(ShownSubject?.SubjectName + " > " + ShownTheme?.ThemeName + " > " + ShownChapter?.ChapterName, 40);
            SimulationBreadcrumb.Text = ShownSimulation?.SimulationName;
        }

        private static string KeepLastXChars(string str, int limit) => str.Length > limit ? "..." + str[^limit..] : str;

        public void RefreshTree() {
            ShownSubjects.Clear();
            ShownSubjects.AddRange(DataContainer.INST.Subjects.Values);
            
            ShownThemes.Clear();
            ShownThemes.AddRange(DataContainer.INST.Themes.Values.Where(theme => theme.IdSubject == ShownSubject?.IdSubject));
            
            ShownChapters.Clear();
            ShownChapters.AddRange(DataContainer.INST.Chapters.Values.Where(chapitre => chapitre.IdTheme == ShownTheme?.IdTheme));

            ShownSimulations.Clear();
            ShownSimulations.AddRange(DataContainer.INST.Simulations.Values.Where(simulation => simulation.IdChapter == ShownChapter?.IdChapter));
        }

        private void PrintText(object sender) {
            Debug.Log("Text: " + MyTextbox.Text);
            //CommandPage2();
        }
    }
}
