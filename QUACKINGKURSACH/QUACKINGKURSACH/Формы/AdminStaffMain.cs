using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    public partial class AdminStaffMain : Form
    {
        public AdminStaffMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           ClientForm a = new ClientForm();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminFormMain a = new AdminFormMain();
            a.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminStaffEdit a = new AdminStaffEdit();
            a.Show();
            this.Close();
        }
    }
}
