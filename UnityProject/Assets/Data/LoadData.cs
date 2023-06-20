using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Data;
using System.Data.SqlClient;

public class LoadData : MonoBehaviour
{
    // TODO : adapt to new classes system
    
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