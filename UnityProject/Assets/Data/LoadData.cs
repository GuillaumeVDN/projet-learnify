using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Data;
using System.Data.SqlClient;
using Data.Objects;
using Data.TempDataContainer;

public class LoadData : MonoBehaviour
{
    void load(string teacherLogin)
    {
        string connectionString = @"Data Source=34.22.191.171,1433;Initial Catalog=learnify;User ID=sqlserver;Password=52mXag!3D!288i&ZUVMX";
        SqlConnection cnn = new SqlConnection(connectionString);
        cnn.Open();

            using (SqlCommand command = new SqlCommand($"SELECT * FROM teacher WHERE login = {teacherLogin}", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Teacher teacher = new Teacher(reader);
                    TempDataContainer.INST.Teachers.Add(teacher.IdTeacher, teacher);
                }
                reader.Close();
            }

            using (SqlCommand command = new SqlCommand($"SELECT * FROM institution WHERE id_institution IN ({ string.Join(", ", TempDataContainer.INST.Teachers.Keys.Select(k => k.ToString())) })", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Institution institution = new Institution(reader);
                    TempDataContainer.INST.Institutions.Add(institution.IdInstitution, institution);
                }
                reader.Close();
            }

            using (SqlCommand command = new SqlCommand($"SELECT * FROM subject WHERE id_subject IN (SELECT id_subject FROM teacher_subject WHERE id_teacher = {teacherLogin})", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Subject subject = new Subject(reader);
                    TempDataContainer.INST.Subjects.Add(subject.IdSubject, subject);
                }
                reader.Close();
            }
            using (SqlCommand command = new SqlCommand($"SELECT * FROM theme WHERE id_subject IN ({ string.Join(", ", TempDataContainer.INST.Subjects.Keys.Select(k => k.ToString())) })", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Theme theme = new Theme(reader);
                    TempDataContainer.INST.Themes.Add(theme.IdTheme, theme);
                }
                reader.Close();
            }

            using (SqlCommand command = new SqlCommand($"SELECT * FROM chapter WHERE id_theme IN ({ string.Join(", ", TempDataContainer.INST.Themes.Keys.Select(k => k.ToString())) })", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Chapter chapter = new Chapter(reader);
                    TempDataContainer.INST.Chapters.Add(chapter.IdChapter, chapter);
                }
                reader.Close();
            }

            using (SqlCommand command = new SqlCommand($"SELECT * FROM simulation WHERE id_chapter IN ({ string.Join(", ", TempDataContainer.INST.Chapters.Keys.Select(k => k.ToString())) })", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {               
                    Simulation simulation = new Simulation(reader);
                    TempDataContainer.INST.Simulations.Add(simulation.IdSimulation, simulation);
                }
                reader.Close();
            }

        cnn.Close();
    
    }

    void test() {
        load("msube");
        Console.WriteLine(TempDataContainer.INST.Subjects); 
        Console.WriteLine(TempDataContainer.INST.Themes); 
        Console.WriteLine(TempDataContainer.INST.Chapters); 
        Console.WriteLine(TempDataContainer.INST.Simulations); 
    }
    
    /*public int idTeacher = 0;
    public Connection connection;
    private string teacherRequest = "SELECT * FROM teacher WHERE idteacher = ";
    private string subjectRequest = "SELECT s.idsubject, s.name FROM subject s INNER JOIN teacher_subject ts ON s.idsubject = ts.idsubject WHERE ts.idteacher = ";
    private string chapterRequest;
    private string logRequest;
    private string simulationRequest;
    private string themeRequest;

    void Start()
    {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
        builder.DataSource = connection.dataSource;
        builder.UserID = connection.userID;
        builder.Password = connection.password;
        builder.InitialCatalog = connection.initialCatalog;
        using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
        {
            connection.Open();
            LoadTeacher(connection);
            LoadSubjects(connection);
            LoadChapters(connection);
            LoadLogs(connection);
            LoadSimulations(connection);
            LoadThemes(connection);
            connection.Close();
        }
    }

    SqlDataReader SendSqlRequest(string request, SqlConnection connection)
    {
        // execute sql command
        using (SqlCommand command = new SqlCommand(request, connection))
        {
            return command.ExecuteReader();
        }
    }

    void LoadTeacher(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(teacherRequest, connection))
        {
            reader.Read();
            Teacher teacher = ScriptableObject.CreateInstance<Teacher>();
            teacher.Init(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetBoolean(3), reader.GetDateTime(4), reader.GetInt32(5));
            UnityEditor.AssetDatabase.CreateAsset(teacher, "Assets/Data/teacher.asset");
        }
    }

    void LoadSubjects(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(subjectRequest, connection))
        {
            while(reader.Read())
            {
                Subject subject = ScriptableObject.CreateInstance<Subject>();
                subject.Init(reader.GetInt32(0), reader.GetString(1));
                UnityEditor.AssetDatabase.CreateAsset(subject, "Assets/Data/Subjects/subject"+subject.idSubject+".asset");
            }
        }
    }

    void LoadChapters(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(chapterRequest, connection))
        {
            while (reader.Read())
            {
                Chapter chapter = ScriptableObject.CreateInstance<Chapter>();
                chapter.Init(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2));
                UnityEditor.AssetDatabase.CreateAsset(chapter, "Assets/Data/Chapters/chapter" + chapter.idChapter + ".asset");
            }
        }
    }

    void LoadLogs(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(logRequest, connection))
        {
            while (reader.Read())
            {
                Log log = ScriptableObject.CreateInstance<Log>();
                log.Init(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetDateTime(3), reader.GetDateTime(4), reader.GetString(5));
                UnityEditor.AssetDatabase.CreateAsset(log, "Assets/Data/Logs/log" + log.idLog + ".asset");
            }
        }
    }

    void LoadSimulations(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(logRequest, connection))
        {
            while (reader.Read())
            {
                var simulation = ScriptableObject.CreateInstance<DatabaseSystem.ScriptableObjects.Simulation>();
                simulation.Init(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt32(3));
                UnityEditor.AssetDatabase.CreateAsset(simulation, "Assets/Data/Simulations/simulation" + simulation.idSimulation + ".asset");
            }
        }
    }

    void LoadThemes(SqlConnection connection)
    {
        using (SqlDataReader reader = SendSqlRequest(logRequest, connection))
        {
            while (reader.Read())
            {
                Theme theme = ScriptableObject.CreateInstance<Theme>();
                theme.Init(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3));
                UnityEditor.AssetDatabase.CreateAsset(theme, "Assets/Data/Themes/theme" + theme.idTheme + ".asset");
            }
        }
    }*/
}