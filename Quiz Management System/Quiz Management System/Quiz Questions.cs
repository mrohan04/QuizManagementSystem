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
    public partial class Quiz_Questions : Form
    {
        public Quiz_Questions()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            Load += Quiz_Questions_Load;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Quiz_Questions_Load(object sender, EventArgs e)
        {
            LoadQuizzes();
            LoadQuestions();
            LoadQuizQuestions();
        }

        private void LoadQuizzes()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, title FROM QUIZ ORDER BY id", connection))
                {
                    DataTable quizzes = new DataTable();
                    adapter.Fill(quizzes);
                    comboBox1.DataSource = quizzes;
                    comboBox1.DisplayMember = "title";
                    comboBox1.ValueMember = "id";
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("Quizzes could not be loaded.", ex);
            }
        }

        private void LoadQuestions()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, text, CAST(id AS VARCHAR(10)) + ': ' + text AS display_text FROM QUESTION ORDER BY id", connection))
                {
                    DataTable questions = new DataTable();
                    adapter.Fill(questions);
                    comboBox2.DataSource = questions;
                    comboBox2.DisplayMember = "display_text";
                    comboBox2.ValueMember = "id";
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("Questions could not be loaded.", ex);
            }
        }

        private void LoadQuizQuestions()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT QQ.quiz_id, Q.title AS quiz_title, QQ.question_id, QU.text AS question_text " +
                    "FROM QUIZ_QUESTION QQ JOIN QUIZ Q ON QQ.quiz_id = Q.id " +
                    "JOIN QUESTION QU ON QQ.question_id = QU.id ORDER BY QQ.quiz_id, QQ.question_id", connection))
                {
                    DataTable mappings = new DataTable();
                    adapter.Fill(mappings);
                    dataGridView1.DataSource = mappings;
                    dataGridView1.Columns["quiz_id"].HeaderText = "Quiz ID";
                    dataGridView1.Columns["quiz_title"].HeaderText = "Quiz";
                    dataGridView1.Columns["question_id"].HeaderText = "Question ID";
                    dataGridView1.Columns["question_text"].HeaderText = "Question";
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("Quiz questions could not be loaded.", ex);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 0 || comboBox2.SelectedIndex < 0)
            {
                MessageBox.Show("Select both a quiz and a question.", "Quiz Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "INS_QUIZ_QUESTION";
                    connection.InfoMessage += Connection_InfoMessage;
                    command.Parameters.Add("@quiz_id", System.Data.SqlDbType.Int).Value = Convert.ToInt32(comboBox1.SelectedValue);
                    command.Parameters.Add("@question_id", System.Data.SqlDbType.Int).Value = Convert.ToInt32(comboBox2.SelectedValue);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                LoadQuizQuestions();
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("The quiz-question mapping could not be saved.", ex);
            }
        }

        private void Connection_InfoMessage(object infoSender, SqlInfoMessageEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(args.Message))
                MessageBox.Show(args.Message, "Quiz Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowDatabaseError(string message, SqlException exception)
        {
            MessageBox.Show(message + "\r\n\r\n" + exception.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
