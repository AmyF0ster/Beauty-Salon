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
    public partial class AdminClientsEdit : Form
    {
        public AdminClientsEdit()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AdminFormMain a = new AdminFormMain();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.Select(dataGridView1, textBox5, textBox4, textBox3, textBox2, textBox1, dateTimePicker1);
        }

        private void AdminClientsEdit_Load(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.GetClient();
            a.ClientTable(dataGridView1, a.clients);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.DeleteClient(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.EditClient(dataGridView1, textBox5.Text, textBox4.Text, textBox3.Text, textBox1.Text, dateTimePicker1.Value);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.AddClient(dataGridView1, textBox5, textBox4, textBox3, textBox2, textBox1, dateTimePicker1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Clients a = new Clients();
            a.Document();
        }
    }
}
