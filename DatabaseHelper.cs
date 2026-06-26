using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace MemoryRecall
{
    public class DatabaseHelper
    {
        // This line safely grabs the connection string from your App.config file
        private string connectionString = ConfigurationManager.ConnectionStrings["TalklyDB"].ConnectionString;

        // Adds a new task directly into the SQL database
        public void AddTask(string title, string description)
        {
            string query = @"INSERT INTO [dbo].[Tasks] (Title, Description) VALUES (@Title, @Description)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                // Parameters prevent SQL injection attacks!
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Description", description);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // Retrieves all tasks from the SQL database and converts them into CyberTask objects
        public List<CyberTask> GetTasks()
        {
            List<CyberTask> tasks = new List<CyberTask>();
            string query = "SELECT Title, Description FROM [dbo].[Tasks]";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(new CyberTask
                    {
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        IsCompleted = false // Since our basic table doesn't have a status column yet
                    });
                }
            }
            return tasks;
        }

        public void DeleteTask(string title)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("DELETE FROM Tasks WHERE Title = @Title", connection))
                {
                    command.Parameters.AddWithValue("@Title", title);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}