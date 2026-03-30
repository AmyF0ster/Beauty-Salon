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
    public partial class AdminFormMain : Form
    {
        public AdminFormMain()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminClientsEdit a = new AdminClientsEdit();
            a.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminStaffMain a = new AdminStaffMain();
            a.Show();
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AdminUsersForm a = new AdminUsersForm();
            a.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminProviders a =new AdminProviders();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminAppointmentsForm a = new AdminAppointmentsForm();
            a.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminProducts a = new AdminProducts();
            a.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AdminServieces a = new AdminServieces();
            a.Show();
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form1 a = new Form1();
            a.Show();
            this.Close();
        }
    }
}
