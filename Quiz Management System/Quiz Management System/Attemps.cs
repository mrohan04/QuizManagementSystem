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
    public partial class Attemps : Form
    {
        private readonly int? studentId;

        public Attemps()
            : this(null)
        {
        }

        public Attemps(int studentId)
            : this((int?)studentId)
        {
        }

        private Attemps(int? studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            Load += Attemps_Load;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Attemps_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT A.id AS attempt_id, A.quiz_id, Q.title AS quiz_title, A.student_id, S.username AS student_username, A.score " +
                    "FROM ATTEMPT A JOIN QUIZ Q ON A.quiz_id = Q.id JOIN STUDENT S ON A.student_id = S.id " +
                    "WHERE (@student_id IS NULL OR A.student_id = @student_id) ORDER BY A.id", connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@student_id", SqlDbType.Int).Value = studentId.HasValue
                        ? (object)studentId.Value
                        : DBNull.Value;
                    DataTable attempts = new DataTable();
                    adapter.Fill(attempts);
                    dataGridView1.DataSource = attempts;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Attempts could not be loaded.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
