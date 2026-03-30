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
    public partial class AdminServieces : Form
    {
        public AdminServieces()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AdminFormMain main = new AdminFormMain();
            main.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.EditService(dataGridView1, textBox5.Text, textBox6.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.Select(dataGridView1, textBox4, textBox5, textBox6);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.AddService(dataGridView1, textBox4, textBox5, textBox6);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.DeleteService(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.Search(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void AdminServieces_Load(object sender, EventArgs e)
        {
            Service a = new Service();
            a.GetServices();
            a.ServiceTable(dataGridView1, a.services);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Service a = new Service();
            a.Sort(dataGridView1, radioButton1, radioButton2, radioButton3);
        }
    }
}
