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
    public partial class Students : Form
    {
        private int? selectedStudentId;

        public Students()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
            Load += Students_Load;
            textBox2.UseSystemPasswordChar = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Students_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, name, username, password FROM STUDENT ORDER BY id", connection))
                {
                    DataTable students = new DataTable();
                    adapter.Fill(students);
                    dataGridView1.DataSource = students;
                    dataGridView1.Columns["id"].HeaderText = "ID";
                    dataGridView1.Columns["name"].HeaderText = "Name";
                    dataGridView1.Columns["username"].HeaderText = "Username";
                    dataGridView1.Columns["password"].HeaderText = "Password";
                    dataGridView1.Columns["password"].Visible = false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Students could not be loaded.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox3.Text.Trim();
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter name, username, and password.", "Students", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = selectedStudentId.HasValue ? "UPD_STUDENT" : "INS_STUDENT";
                    connection.InfoMessage += Connection_InfoMessage;

                    if (selectedStudentId.HasValue)
                        command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = selectedStudentId.Value;

                    command.Parameters.Add("@name", System.Data.SqlDbType.VarChar, 20).Value = name;
                    command.Parameters.Add("@username", System.Data.SqlDbType.VarChar, 20).Value = username;
                    command.Parameters.Add("@password", System.Data.SqlDbType.VarChar, 20).Value = password;

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                ClearForm();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The student could not be saved.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].Cells["id"].Value == null)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row.Cells["id"].Value);
            textBox3.Text = Convert.ToString(row.Cells["name"].Value);
            textBox1.Text = Convert.ToString(row.Cells["username"].Value);
            textBox2.Text = Convert.ToString(row.Cells["password"].Value);
            button1.Text = "Update";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!selectedStudentId.HasValue)
            {
                MessageBox.Show("Select a student to delete.", "Students", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this student and all of their attempts and saved answers?", "Confirm delete",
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
                        command.CommandText = "DELETE FROM ANSWER WHERE attempt_id IN (SELECT id FROM ATTEMPT WHERE student_id = @id); DELETE FROM ATTEMPT WHERE student_id = @id; DELETE FROM STUDENT WHERE id = @id;";
                        command.Parameters.Add("@id", SqlDbType.Int).Value = selectedStudentId.Value;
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
                ClearForm();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The student could not be deleted.\r\n\r\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Connection_InfoMessage(object infoSender, SqlInfoMessageEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(args.Message))
                MessageBox.Show(args.Message, "Students", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ClearForm()
        {
            selectedStudentId = null;
            textBox3.Clear();
            textBox1.Clear();
            textBox2.Clear();
            button1.Text = "Save";
            dataGridView1.ClearSelection();
        }
    }
}
