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
    public partial class AdminUsersForm : Form
    {
        public AdminUsersForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminFormMain a =new AdminFormMain();
            a.Show();
            this.Close();
        }

        private void AdminUsersForm_Load(object sender, EventArgs e)
        {
            Users a = new Users();
            a.users.Clear();
            a.GetUser();
            a.UserTable(dataGridView1, a.users);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Select(dataGridView1, textBox3, textBox4, textBox5);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.AddUser(dataGridView1, textBox3, textBox4, textBox5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.DeleteUser(dataGridView1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.EditUser(dataGridView1, textBox3.Text, textBox4.Text, textBox5.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Search(dataGridView1, textBox1, textBox2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Sort(dataGridView1, radioButton1, radioButton2);
        }
    }
}
