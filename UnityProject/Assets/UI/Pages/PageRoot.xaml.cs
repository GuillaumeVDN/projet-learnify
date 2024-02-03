using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Data;
using Data.Objects;
using Noesis;
using Unity.VisualScripting;
using Utils;
using UnityEngine;
using VRSimulation;
using VRSimulation.Parameter;
using Simulation = Data.Objects.Simulation;

namespace UI {
    public class PageRoot : UserControl, INotifyPropertyChanged {
        private static PageRoot _instance;
        public static PageRoot INST => _instance;

        private readonly UserControl LoginPageInstance;
        private readonly UserControl SubjectsPageInstance;
        private readonly UserControl ThemesPageInstance;
        private readonly UserControl ChapitresPageInstance;
        private readonly UserControl SimulationsPageInstance;
        private readonly UserControl SimulationPageInstance;

        private readonly TextBlock ThemesBreadcrumb;
        private readonly TextBlock ChaptersBreadcrumb;
        private readonly TextBlock SimulationsBreadcrumb;
        private readonly TextBlock SimulationBreadcrumb;
        private string _teacherName = "?";
        public string TeacherName {
            get => _teacherName;
            set {
                if (_teacherName != value) {
                    _teacherName = value;
                    OnPropertyChanged("TeacherName");
                }
            }
        }

        public ICommand CommandTryLogin { get; }
        public ICommand CommandLoginPage { get; }
        public ICommand CommandSubjectsPage { get; }
        public ICommand CommandThemesPage { get; }
        public ICommand CommandChapitresPage { get; }
        public ICommand CommandSimulationsPage { get; }
        public ICommand CommandSimulationPage { get; }

        public ObservableCollection<Subject> ShownSubjects { get; } = new(DataContainer.INST.Subjects.Values);
        public Subject ShownSubject { get; set; }
        public ObservableCollection<Theme> ShownThemes { get; } = new();
        public Theme ShownTheme { get; set; }
        public ObservableCollection<Chapter> ShownChapters { get; } = new();
        public Chapter ShownChapter { get; set; }
        public ObservableCollection<Simulation> ShownSimulations { get; } = new();
        public Simulation ShownSimulation { get; set; }

        private bool _showLaunchButton = false;
        public bool ShowLaunchButton {
            get => _showLaunchButton;
            set {
                if (_showLaunchButton != value) {
                    _showLaunchButton = value;
                    OnPropertyChanged("ShowLaunchButton");
                }
            }
        }
        public ICommand CommandSimulationLaunch { get; }
        public ICommand CommandSimulationReset { get; }
        
        public ObservableCollection<ParamStringWPF> SimulationParamStrings { get; } = new();
        public ObservableCollection<ParamFloatWPF> SimulationParamFloats { get; } = new();
        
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

            var IdInstitution = (TextBox) LoginPageInstance.FindName("IdInstitution");
            var TeacherLogin = (TextBox) LoginPageInstance.FindName("TeacherLogin");
            var TeacherPassword = (PasswordBox) LoginPageInstance.FindName("TeacherPassword");
            CommandTryLogin = new UIDelegateCommand(_ => {
                try {
                    var idInstitution = int.Parse(IdInstitution.Text);
                    var teacherLogin = TeacherLogin.Text;
                    var teacherPassword = TeacherPassword.Password;

                    if (LoadData.INST.LoginAndLoad(idInstitution, teacherLogin, teacherPassword))
                        SetActivePage(SubjectsPageInstance);
                    else
                        Debug.Log("Invalid institution id, login or password");
                } catch (Exception e) {
                    Debug.Log("Invalid institution id, login or password");
                }
            });
            CommandLoginPage = new UIDelegateCommand(_ => SetActivePage(LoginPageInstance));
            CommandSubjectsPage = new UIDelegateCommand(_ => SetActivePage(SubjectsPageInstance));
            CommandThemesPage = new UIDelegateCommand(_ => SetActivePage(ThemesPageInstance));
            CommandChapitresPage = new UIDelegateCommand(_ => SetActivePage(ChapitresPageInstance));
            CommandSimulationsPage = new UIDelegateCommand(_ => SetActivePage(SimulationsPageInstance));
            CommandSimulationPage = new UIDelegateCommand(_ => SetActivePage(SimulationPageInstance));
            
            ThemesBreadcrumb = (TextBlock) ThemesPageInstance.FindName("Breadcrumb");
            ChaptersBreadcrumb = (TextBlock) ChapitresPageInstance.FindName("Breadcrumb");
            SimulationsBreadcrumb = (TextBlock) SimulationsPageInstance.FindName("Breadcrumb");
            SimulationBreadcrumb = (TextBlock) SimulationPageInstance.FindName("Breadcrumb");

            CommandSimulationLaunch = new UIDelegateCommand(_ => VRSimulationManager.INST.ActiveSimulation.LaunchSimulation());
            CommandSimulationReset = new UIDelegateCommand(_ => VRSimulationManager.INST.ActiveSimulation.ResetSimulation());

            var paramStringsControl = (ItemsControl) SimulationPageInstance.FindName("SimulationParamStringsControl");
            paramStringsControl.LayoutUpdated += (_, _) => {
                var boxes = GetTextBoxesFromItemsControl(paramStringsControl);
                foreach (var box in boxes) {
                    var tuple = SimulationParamStrings.FirstOrDefault(t => (string)box.Tag == t.Param.Name)!;
                    
                    if (tuple.RegisteredListener != null)
                        box.TextChanged -= tuple.RegisteredListener;
                    
                    tuple.RegisteredListener = (_, _) => {
                        var newValue = box.Text;
                        if (tuple.Param.CurrentValue.Value != newValue) {
                            Debug.Log("New value for " + tuple.Param.Name + " is " + newValue);
                            tuple.Param.CurrentValue.Value = newValue;
                        }
                    };
                    box.TextChanged += tuple.RegisteredListener;
                }
            };

            var paramFloatsControl = (ItemsControl) SimulationPageInstance.FindName("SimulationParamFloatsControl");
            paramFloatsControl.LayoutUpdated += (_, _) => {
                var boxes = GetTextBoxesFromItemsControl(paramFloatsControl);
                foreach (var box in boxes) {
                    var tuple = SimulationParamFloats.FirstOrDefault(t => (string) box.Tag == t.Param.Name)!;
                    
                    if (tuple.RegisteredListener != null)
                        box.TextChanged -= tuple.RegisteredListener;
                    
                    tuple.RegisteredListener = (_, _) => {
                        var newValue = box.Text;
                        if (float.TryParse(newValue, out var newValueFloat)) {
                            if (tuple.Param.CurrentValue.Value != newValueFloat) {
                                Debug.Log("New value for " + tuple.Param.Name + " is " + newValueFloat);
                                tuple.Param.CurrentValue.Value = newValueFloat;
                            }
                        }
                    };
                    box.TextChanged += tuple.RegisteredListener;
                }
            };
        }
        
        private void SetActivePage(UserControl page) {
            LoginPageInstance.Visibility = Visibility.Hidden;
            SubjectsPageInstance.Visibility = Visibility.Hidden;
            ThemesPageInstance.Visibility = Visibility.Hidden;
            ChapitresPageInstance.Visibility = Visibility.Hidden;
            SimulationsPageInstance.Visibility = Visibility.Hidden;
            SimulationPageInstance.Visibility = Visibility.Hidden;
            page.Visibility = Visibility.Visible;

            ThemesBreadcrumb.Text = ShownSubject?.SubjectName;
            ChaptersBreadcrumb.Text = KeepLastXChars(ShownSubject?.SubjectName + " > " + ShownTheme?.ThemeName, 40);
            SimulationsBreadcrumb.Text = KeepLastXChars(ShownSubject?.SubjectName + " > " + ShownTheme?.ThemeName + " > " + ShownChapter?.ChapterName, 40);
            SimulationBreadcrumb.Text = ShownSimulation?.SimulationName;

            var teacher = DataContainer.INST.Teachers.Values.First();
            TeacherName = teacher.FirstName + " " + teacher.LastName;

            var onSimulationPage = SimulationPageInstance.Visibility == Visibility.Visible;
            VRSettingsManager.INST.StudentPOV.enabled = onSimulationPage;
            ShowLaunchButton = onSimulationPage && VRSimulationManager.INST.ActiveSimulation.Simulation is FlowSimulation;
            
            SimulationParamStrings.Clear();
            SimulationParamFloats.Clear();
            if (onSimulationPage) {
                foreach (var p in VRSimulationManager.INST.ActiveSimulation.Simulation.Parameters.Where(p => p.WhoCanChange.TeacherCanChange()))
                    if (p is ParamString param) SimulationParamStrings.Add(new ParamStringWPF(param));
                    else if (p is ParamFloat paramFloat) SimulationParamFloats.Add(new ParamFloatWPF(paramFloat));
            }
        }
        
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

        private static IEnumerable<TextBox> GetTextBoxesFromItemsControl(ItemsControl itemsControl) {
            foreach (var item in itemsControl.Items) {
                // Get the container for the item.
                var container = itemsControl.ItemContainerGenerator.ContainerFromItem(item);
                if (container != null) {
                    // Find the TextBox in the visual tree of the container.
                    var textBox = FindChild<TextBox>(container);
                    if (textBox != null) {
                        yield return textBox;
                    }
                }
            }
        }

        private static T FindChild<T>(DependencyObject parent) where T : DependencyObject {
            if (parent == null) return null;
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++) {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild) {
                    return typedChild;
                }
                var foundChild = FindChild<T>(child);
                if (foundChild != null) {
                    return foundChild;
                }
            }
            return null;
        }

        private static string KeepLastXChars(string str, int limit) => str.Length > limit ? "..." + str[^limit..] : str;

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
