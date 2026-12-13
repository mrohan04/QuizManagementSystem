using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Quiz_Management_System
{
    public partial class Results : Form
    {
        public Results()
        {
            InitializeComponent();
            Load += Results_Load;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Results_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable results = new DataTable();

                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT A.id AS attempt_id, Q.title AS quiz_title, S.username AS student_username, A.score " +
                    "FROM ATTEMPT A JOIN QUIZ Q ON A.quiz_id = Q.id JOIN STUDENT S ON A.student_id = S.id ORDER BY A.id", connection))
                {
                    adapter.Fill(results);
                }

                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                {
                    connection.Open();

                    foreach (DataRow row in results.Rows)
                    {
                        using (SqlCommand command = new SqlCommand("GET_ATTEMPT_SCORE", connection))
                        {
                            command.CommandType = System.Data.CommandType.StoredProcedure;
                            command.Parameters.Add("@attempt_id", System.Data.SqlDbType.Int).Value = Convert.ToInt32(row["attempt_id"]);
                            SqlParameter score = command.Parameters.Add("@score", System.Data.SqlDbType.Int);
                            score.Direction = System.Data.ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            row["score"] = score.Value == DBNull.Value ? (object)DBNull.Value : score.Value;
                        }
                    }
                }

                dataGridView1.DataSource = results;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Results could not be loaded.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
