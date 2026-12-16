using System;
using System.Data;
using System.Data.SqlClient;

namespace Quiz_Management_System
{
    internal sealed class DatabaseConnection
    {
        private const string ConnectionString = "Data Source=ROHAN;Initial Catalog=QuizManagementSystem;Integrated Security=True;TrustServerCertificate=True";
        private static readonly Lazy<DatabaseConnection> instance = new Lazy<DatabaseConnection>(() => new DatabaseConnection());
        private DatabaseConnection() { }
        public static DatabaseConnection Instance { get { return instance.Value; } }
        public SqlConnection CreateConnection() { return new SqlConnection(ConnectionString); }

        public void ExecuteInTransaction(string commandText, string parameterName, int parameterValue)
        {
            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = commandText;
                    command.Parameters.Add(parameterName, SqlDbType.Int).Value = parameterValue;

                    try
                    {
                        command.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
