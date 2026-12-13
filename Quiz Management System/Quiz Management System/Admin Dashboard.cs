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
    public partial class Admin_Dashboard : Form
    {
        private readonly int adminId;

        public Admin_Dashboard()
            : this(0)
        {
        }

        public Admin_Dashboard(int adminId)
        {
            InitializeComponent();
            this.adminId = adminId;
            button1.Click += (sender, e) => OpenScreen(new Students());
            button3.Click += (sender, e) => OpenScreen(new Questions());
            button4.Click += (sender, e) => OpenScreen(new Quiz_Questions());
            button6.Click += (sender, e) => OpenScreen(new Quizes(this.adminId));
            button7.Click += (sender, e) => OpenScreen(new Results());
            button9.Click += (sender, e) => OpenScreen(new Attemps());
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
