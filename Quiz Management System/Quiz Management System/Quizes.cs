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
    public partial class Quizes : Form
    {
        private readonly int adminId;
        private readonly bool readOnly;
        private readonly int studentId;

        public Quizes()
            : this(0, false)
        {
        }

        public Quizes(int adminId)
            : this(adminId, false)
        {
        }

        public Quizes(bool readOnly)
            : this(0, readOnly, 0)
        {
        }

        public Quizes(bool readOnly, int studentId)
            : this(0, readOnly, studentId)
        {
        }

        private Quizes(int adminId, bool readOnly)
            : this(adminId, readOnly, 0)
        {
        }

        private Quizes(int adminId, bool readOnly, int studentId)
        {
            InitializeComponent();
            this.adminId = adminId;
            this.readOnly = readOnly;
            this.studentId = studentId;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            Load += Quizes_Load;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (readOnly)
            {
                textBox3.Visible = false;
                label4.Visible = false;
                button1.Visible = false;
                button2.Visible = false;
                label1.Visible = false;
                dataGridView1.Dock = DockStyle.Fill;
                dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            }
        }

        private void Quizes_Load(object sender, EventArgs e)
        {
            LoadQuizes();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || studentId <= 0)
                return;

            object quizIdValue = dataGridView1.Rows[e.RowIndex].Cells["id"].Value;
            if (quizIdValue == null || quizIdValue == DBNull.Value)
                return;

            using (Attempt attempt = new Attempt(Convert.ToInt32(quizIdValue), studentId))
            {
                attempt.ShowDialog(this);
            }
        }

        private void LoadQuizes()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Q.id, Q.title, Q.admin_id, A.username AS created_by FROM QUIZ Q LEFT JOIN ADMIN A ON Q.admin_id = A.id ORDER BY Q.id", connection))
                {
                    DataTable quizes = new DataTable();
                    adapter.Fill(quizes);
                    dataGridView1.DataSource = quizes;
                    dataGridView1.Columns["id"].HeaderText = "ID";
                    dataGridView1.Columns["title"].HeaderText = "Title";
                    dataGridView1.Columns["admin_id"].HeaderText = "Admin ID";
                    dataGridView1.Columns["created_by"].HeaderText = "Created By";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Quizes could not be loaded.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (readOnly)
                return;

            string title = textBox3.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Enter a quiz title.", "Quizes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (adminId <= 0)
            {
                MessageBox.Show("The logged-in admin could not be identified.", "Quizes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "INS_QUIZ";
                    connection.InfoMessage += Connection_InfoMessage;
                    command.Parameters.Add("@title", System.Data.SqlDbType.VarChar, 50).Value = title;
                    command.Parameters.Add("@admin_id", System.Data.SqlDbType.Int).Value = adminId;

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                textBox3.Clear();
                LoadQuizes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The quiz could not be saved.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (readOnly || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a quiz to delete.", "Quizes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quizId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            if (MessageBox.Show("Delete this quiz and all of its attempts and question mappings?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM ANSWER WHERE attempt_id IN (SELECT id FROM ATTEMPT WHERE quiz_id = @id); DELETE FROM ATTEMPT WHERE quiz_id = @id; DELETE FROM QUIZ_QUESTION WHERE quiz_id = @id; DELETE FROM QUIZ WHERE id = @id;";
                        command.Parameters.Add("@id", SqlDbType.Int).Value = quizId;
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
                LoadQuizes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The quiz could not be deleted.\r\n\r\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Connection_InfoMessage(object infoSender, SqlInfoMessageEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(args.Message))
                MessageBox.Show(args.Message, "Quizes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
