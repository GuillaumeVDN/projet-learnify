using UnityEngine;
using System.Data.SqlClient;
using System.Linq;
using Data.Objects;
using Data;
using UI;
using Utils;

public class LoadData : MonoBehaviour {
    
    private static LoadData _instance;
    public static LoadData INST {
        get {
            if (_instance == null) _instance = FindObjectOfType<LoadData>();
            return _instance;
        }
    }

    private const string connectionString = @"Data Source=34.22.191.171,1433;Initial Catalog=learnify;User ID=sqlserver;Password=52mXag!3D!288i&ZUVMX";
    
    public bool LoginAndLoad(int idInstitution, string teacherLogin, string teacherPassword) {
        var found = false;
        
        DataContainer.INST.Teachers.Clear();
        DataContainer.INST.Institutions.Clear();
        DataContainer.INST.Subjects.Clear();
        DataContainer.INST.Themes.Clear();
        DataContainer.INST.Chapters.Clear();
        DataContainer.INST.Simulations.Clear();
        
        Debug.Log("Trying to connect with idInstitution = " + idInstitution + ", teacher = " + teacherLogin + " and password = " + teacherPassword + "...");
        var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using (var loginCommand = new SqlCommand($"SELECT * FROM teacher WHERE id_institution = {idInstitution} AND login = '{teacherLogin}' AND password = HASHBYTES('SHA2_256', '{teacherPassword}')", connection)) {
            var loginReader = loginCommand.ExecuteReader();
            if (loginReader.HasRows) {
                loginReader.Read();
                var teacher = new Teacher(loginReader);
                DataContainer.INST.Teachers.Add(teacher.IdTeacher, teacher);
                loginReader.Close();
                
                Debug.Log(">> FOUND Teachers = " + DataContainer.INST.Teachers.Log());

                var idInstitutions = string.Join(", ", DataContainer.INST.Teachers.Values.Select(t => t.IdInstitution));
                using (var command = new SqlCommand($"SELECT * FROM institution WHERE id_institution IN ({idInstitutions})", connection)) {
                    //Debug.Log("Running command " + command.CommandText);
                    var reader = command.ExecuteReader();
                    while (reader.Read()) {
                        var institution = new Institution(reader);
                        DataContainer.INST.Institutions.Add(institution.IdInstitution, institution);
                    }
                    reader.Close();
                }
                
                Debug.Log(">> FOUND Institutions = " + DataContainer.INST.Institutions.Log());

                using (var command = new SqlCommand($"SELECT * FROM subject WHERE id_subject IN (SELECT id_subject FROM teacher_subject WHERE id_teacher = {teacher.IdTeacher})", connection)) {
                    /*Debug.Log("Running command " + command.CommandText);
                    using (var cmd = new SqlCommand($"SELECT id_subject FROM teacher_subject WHERE id_teacher = {idTeacher}", connection)) {
                        var r = cmd.ExecuteReader();
                        Debug.Log("... result of subselect = ");
                        while (r.Read()) {
                            Debug.Log("   - " + r.GetInt32(0));
                        }
                        r.Close();
                    }*/
                    
                    var reader = command.ExecuteReader();
                    while (reader.Read()) {
                        var subject = new Subject(reader);
                        DataContainer.INST.Subjects.Add(subject.IdSubject, subject);
                    }
                    reader.Close();
                }
                
                Debug.Log(">> FOUND Subjects = " + DataContainer.INST.Subjects.Log());

                var idSubjects = string.Join(", ", DataContainer.INST.Subjects.Keys.Select(k => k));
                using (var command = new SqlCommand($"SELECT * FROM theme WHERE id_subject IN ({idSubjects})", connection)) {
                    //Debug.Log("Running command " + command.CommandText);
                    var reader = command.ExecuteReader();
                    while (reader.Read()) {
                        var theme = new Theme(reader);
                        DataContainer.INST.Themes.Add(theme.IdTheme, theme);
                    }
                    reader.Close();
                }
                
                Debug.Log(">> FOUND Themes = " + DataContainer.INST.Themes.Log());

                var idThemes = string.Join(", ", DataContainer.INST.Themes.Keys.Select(k => k));
                using (var command = new SqlCommand($"SELECT * FROM chapter WHERE id_theme IN ({idThemes})", connection)) {
                    //Debug.Log("Running command " + command.CommandText);
                    var reader = command.ExecuteReader();
                    while (reader.Read()) {
                        var chapter = new Chapter(reader);
                        DataContainer.INST.Chapters.Add(chapter.IdChapter, chapter);
                    }
                    reader.Close();
                }
                
                Debug.Log(">> FOUND Chapters = " + DataContainer.INST.Chapters.Log());

                var idChapters = string.Join(", ", DataContainer.INST.Chapters.Keys.Select(k => k));
                using (var command = new SqlCommand($"SELECT * FROM simulation WHERE id_chapter IN ({idChapters})", connection)) {
                    //Debug.Log("Running command " + command.CommandText);
                    var reader = command.ExecuteReader();
                    while (reader.Read()) {
                        var simulation = new Simulation(reader);
                        DataContainer.INST.Simulations.Add(simulation.IdSimulation, simulation);
                    }
                    reader.Close();
                }
                
                Debug.Log(">> FOUND Simulations = " + DataContainer.INST.Simulations.Log());
                
                found = true;
                PageRoot.INST.RefreshTree();
            } else {
                loginReader.Close();
            }
        }

        connection.Close();
        return found;
    }
}
