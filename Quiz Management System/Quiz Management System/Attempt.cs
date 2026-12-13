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
    public partial class Attempt : Form
    {
        private readonly int quizId;
        private readonly int studentId;
        private readonly DataTable questions = new DataTable();
        private int attemptId;
        private int questionIndex;

        public Attempt()
        {
            InitializeComponent();
        }

        public Attempt(int quizId, int studentId)
        {
            InitializeComponent();
            this.quizId = quizId;
            this.studentId = studentId;
            button1.Click += button1_Click;
            Load += Attempt_Load;
        }

        private void Attempt_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("INS_ATTEMPT", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.Add("@quiz_id", System.Data.SqlDbType.Int).Value = quizId;
                        command.Parameters.Add("@student_id", System.Data.SqlDbType.Int).Value = studentId;
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(
                        "SELECT TOP 1 id FROM ATTEMPT WHERE quiz_id = @quiz_id AND student_id = @student_id ORDER BY id DESC", connection))
                    {
                        command.Parameters.Add("@quiz_id", System.Data.SqlDbType.Int).Value = quizId;
                        command.Parameters.Add("@student_id", System.Data.SqlDbType.Int).Value = studentId;
                        attemptId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Q.text, Q.option_a, Q.option_b, Q.option_c, Q.option_d " +
                    "FROM QUIZ_QUESTION QQ JOIN QUESTION Q ON QQ.question_id = Q.id " +
                    "WHERE QQ.quiz_id = @quiz_id ORDER BY QQ.question_id", connection))
                {
                    adapter.SelectCommand.Parameters.Add("@quiz_id", System.Data.SqlDbType.Int).Value = quizId;
                    adapter.Fill(questions);
                }

                if (questions.Rows.Count == 0)
                {
                    MessageBox.Show("This quiz has no questions.", "Attempt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                Text = "Attempt Quiz";
                questionIndex = 0;
                ShowQuestion();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The quiz attempt could not be started.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void ShowQuestion()
        {
            DataRow question = questions.Rows[questionIndex];
            label1.Text = "Question " + (questionIndex + 1) + " of " + questions.Rows.Count;
            label4.Text = Convert.ToString(question["text"]);
            radioButton1.Text = Convert.ToString(question["option_a"]);
            radioButton2.Text = Convert.ToString(question["option_b"]);
            radioButton4.Text = Convert.ToString(question["option_c"]);
            radioButton3.Text = Convert.ToString(question["option_d"]);
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            button1.Text = questionIndex == questions.Rows.Count - 1 ? "Submit" : "Save/Next";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedOption = null;
            if (radioButton1.Checked) selectedOption = "a";
            else if (radioButton2.Checked) selectedOption = "b";
            else if (radioButton4.Checked) selectedOption = "c";
            else if (radioButton3.Checked) selectedOption = "d";

            if (selectedOption == null)
            {
                MessageBox.Show("Select an answer before continuing.", "Attempt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = new SqlCommand("INS_ANSWER", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add("@attempt_id", System.Data.SqlDbType.Int).Value = attemptId;
                    command.Parameters.Add("@question_id", System.Data.SqlDbType.Int).Value = GetCurrentQuestionId();
                    command.Parameters.Add("@selected_option", System.Data.SqlDbType.Char, 1).Value = selectedOption;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                if (questionIndex < questions.Rows.Count - 1)
                {
                    questionIndex++;
                    ShowQuestion();
                }
                else
                {
                    int score = CalculateScore();
                    MessageBox.Show("Quiz submitted. Your score is " + score + ".", "Attempt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The answer could not be saved.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCurrentQuestionId()
        {
            using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT question_id FROM QUIZ_QUESTION WHERE quiz_id = @quiz_id ORDER BY question_id OFFSET @offset ROWS FETCH NEXT 1 ROWS ONLY", connection))
            {
                command.Parameters.Add("@quiz_id", System.Data.SqlDbType.Int).Value = quizId;
                command.Parameters.Add("@offset", System.Data.SqlDbType.Int).Value = questionIndex;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private int CalculateScore()
        {
            using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
            using (SqlCommand command = new SqlCommand("GET_ATTEMPT_SCORE", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.Add("@attempt_id", System.Data.SqlDbType.Int).Value = attemptId;
                SqlParameter score = command.Parameters.Add("@score", System.Data.SqlDbType.Int);
                score.Direction = System.Data.ParameterDirection.Output;
                connection.Open();
                command.ExecuteNonQuery();
                return Convert.ToInt32(score.Value);
            }
        }
    }
}
