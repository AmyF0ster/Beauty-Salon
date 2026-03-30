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
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.GetStaff();
            a.StaffTable(dataGridView1, a.staff);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.Search(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AppointmentForm a = new AppointmentForm();
            a.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.Sort(dataGridView1, radioButton1, radioButton2, radioButton3);
        }
    }
}
