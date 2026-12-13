using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_Management_System
{
    public partial class Student_Dashboard : Form
    {
        private readonly int studentId;

        public Student_Dashboard()
            : this(0)
        {
        }

        public Student_Dashboard(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            button1.Click += (sender, e) => OpenScreen(new Quizes(true, this.studentId));
            button3.Click += (sender, e) => OpenScreen(new Attemps(this.studentId));
        }

        private void OpenScreen(Form screen)
        {
            using (screen)
            {
                screen.ShowDialog(this);
            }
        }
    }
}
