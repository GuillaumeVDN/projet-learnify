using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Connection : MonoBehavior
    {
        void login(string teacherLogin, string teacherPassword) {

            string connectionString = @"Data Source=34.22.191.171,1433;Initial Catalog=learnify;User ID=sqlserver;Password=52mXag!3D!288i&ZUVMX";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();

            using (SqlCommand command = new SqlCommand($"SELECT * FROM teacher WHERE login = {teacherLogin} AND password = HASHBYTES('SHA2_256', '{teacherPassword}')", connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    LoadData.load(teacherLogin);
                }
                reader.Close();
            }

            cnn.Close();
        }
    }
}
