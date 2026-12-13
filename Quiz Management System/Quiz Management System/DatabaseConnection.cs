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
        public DataTable GetQuizCursorReport()
        {
            const string sql = "DECLARE ADMINCURSOR CURSOR LOCAL FAST_FORWARD FOR SELECT Q.id, Q.title, A.username FROM QUIZ Q JOIN ADMIN A ON Q.admin_id = A.id; DECLARE @id INT, @title VARCHAR(50), @admin VARCHAR(20); DECLARE @report TABLE (id INT, title VARCHAR(50), created_by VARCHAR(20)); OPEN ADMINCURSOR; FETCH NEXT FROM ADMINCURSOR INTO @id, @title, @admin; WHILE @@FETCH_STATUS = 0 BEGIN INSERT INTO @report VALUES (@id, @title, @admin); FETCH NEXT FROM ADMINCURSOR INTO @id, @title, @admin; END; CLOSE ADMINCURSOR; DEALLOCATE ADMINCURSOR; SELECT id, title, created_by FROM @report ORDER BY id;";
            using (SqlConnection connection = CreateConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
            {
                DataTable report = new DataTable();
                adapter.Fill(report);
                return report;
            }
        }
    }
}
