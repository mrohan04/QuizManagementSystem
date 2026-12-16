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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            AcceptButton = button1;
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter both username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Select Student or Admin.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userType = radioButton2.Checked ? "ADMIN" : "STUDENT";
            try
            {
                using (SqlConnection connection = DatabaseConnection.Instance.CreateConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "dbo.LOGIN_USER";
                    command.Parameters.Add("@username", System.Data.SqlDbType.VarChar, 20).Value = username;
                    command.Parameters.Add("@password", System.Data.SqlDbType.VarChar, 20).Value = password;
                    command.Parameters.Add("@user_type", System.Data.SqlDbType.VarChar, 10).Value = userType;

                    connection.Open();
                    object userId = command.ExecuteScalar();

                    if (userId == null)
                    {
                        MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    Hide();
                    Form dashboard = radioButton2.Checked
                        ? (Form)new Admin_Dashboard(Convert.ToInt32(userId))
                        : new Student_Dashboard(Convert.ToInt32(userId));

                    using (dashboard)
                    {
                        dashboard.ShowDialog(this);
                    }

                    textBox2.Clear();
                    Show();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The database could not be reached. Check the SQL Server connection.\r\n\r\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
