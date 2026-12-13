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
    public partial class Questions : Form
    {
        private int? selectedQuestionId;

        public Questions()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
            Load += Questions_Load;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void Questions_Load(object sender, EventArgs e)
        {
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, text, option_a, option_b, option_c, option_d, correct_option FROM QUESTION ORDER BY id", connection))
                {
                    DataTable questions = new DataTable();
                    adapter.Fill(questions);
                    dataGridView1.DataSource = questions;
                    dataGridView1.Columns["id"].HeaderText = "ID";
                    dataGridView1.Columns["text"].HeaderText = "Question";
                    dataGridView1.Columns["option_a"].HeaderText = "Option A";
                    dataGridView1.Columns["option_b"].HeaderText = "Option B";
                    dataGridView1.Columns["option_c"].HeaderText = "Option C";
                    dataGridView1.Columns["option_d"].HeaderText = "Option D";
                    dataGridView1.Columns["correct_option"].HeaderText = "Correct";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Questions could not be loaded.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string question = textBox3.Text.Trim();
            string optionA = textBox1.Text.Trim();
            string optionB = textBox4.Text.Trim();
            string optionC = textBox6.Text.Trim();
            string optionD = textBox5.Text.Trim();

            if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(optionA) ||
                string.IsNullOrWhiteSpace(optionB) || string.IsNullOrWhiteSpace(optionC) ||
                string.IsNullOrWhiteSpace(optionD) || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Enter the question, all four options, and select the correct option.",
                    "Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = selectedQuestionId.HasValue ? "UPD_QUESTION" : "INS_QUESTION";
                    connection.InfoMessage += Connection_InfoMessage;

                    if (selectedQuestionId.HasValue)
                        command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = selectedQuestionId.Value;

                    command.Parameters.Add("@text", System.Data.SqlDbType.VarChar, 255).Value = question;
                    command.Parameters.Add("@option_a", System.Data.SqlDbType.VarChar, 100).Value = optionA;
                    command.Parameters.Add("@option_b", System.Data.SqlDbType.VarChar, 100).Value = optionB;
                    command.Parameters.Add("@option_c", System.Data.SqlDbType.VarChar, 100).Value = optionC;
                    command.Parameters.Add("@option_d", System.Data.SqlDbType.VarChar, 100).Value = optionD;
                    command.Parameters.Add("@correct_option", System.Data.SqlDbType.Char, 1).Value = comboBox1.SelectedItem.ToString().ToLowerInvariant();

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                ClearForm();
                LoadQuestions();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The question could not be saved.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].Cells["id"].Value == null)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            selectedQuestionId = Convert.ToInt32(row.Cells["id"].Value);
            textBox3.Text = Convert.ToString(row.Cells["text"].Value);
            textBox1.Text = Convert.ToString(row.Cells["option_a"].Value);
            textBox4.Text = Convert.ToString(row.Cells["option_b"].Value);
            textBox6.Text = Convert.ToString(row.Cells["option_c"].Value);
            textBox5.Text = Convert.ToString(row.Cells["option_d"].Value);
            comboBox1.SelectedItem = Convert.ToString(row.Cells["correct_option"].Value).ToUpperInvariant();
            button1.Text = "Update";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!selectedQuestionId.HasValue)
            {
                MessageBox.Show("Select a question to delete.", "Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this question and its quiz mappings and saved answers?", "Confirm delete",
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
                        command.CommandText = "DELETE FROM ANSWER WHERE question_id = @id; DELETE FROM QUIZ_QUESTION WHERE question_id = @id; DELETE FROM QUESTION WHERE id = @id;";
                        command.Parameters.Add("@id", SqlDbType.Int).Value = selectedQuestionId.Value;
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
                LoadQuestions();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The question could not be deleted.\r\n\r\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Connection_InfoMessage(object infoSender, SqlInfoMessageEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(args.Message))
                MessageBox.Show(args.Message, "Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ClearForm()
        {
            selectedQuestionId = null;
            textBox3.Clear();
            textBox1.Clear();
            textBox4.Clear();
            textBox6.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
            button1.Text = "Save";
            dataGridView1.ClearSelection();
        }
    }
}
