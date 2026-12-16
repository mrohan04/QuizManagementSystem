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
            button1.Click += (sender, e) => FormHelpers.ShowDialog(this, new Students());
            button3.Click += (sender, e) => FormHelpers.ShowDialog(this, new Questions());
            button4.Click += (sender, e) => FormHelpers.ShowDialog(this, new Quiz_Questions());
            button6.Click += (sender, e) => FormHelpers.ShowDialog(this, new Quizes(this.adminId));
            button7.Click += (sender, e) => FormHelpers.ShowDialog(this, new Results());
            button9.Click += (sender, e) => FormHelpers.ShowDialog(this, new Attemps());
        }
    }
}
