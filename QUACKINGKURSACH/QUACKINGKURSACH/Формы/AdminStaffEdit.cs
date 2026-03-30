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
    public partial class AdminStaffEdit : Form
    {
        public AdminStaffEdit()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AdminStaffMain a = new AdminStaffMain();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.Select(dataGridView1, textBox5, textBox6, textBox7, textBox4, textBox8, textBox9);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.AddEmployee(dataGridView1, textBox5, textBox6, textBox7, textBox4, textBox8, textBox9);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.DeleteEmployee(dataGridView1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.EditEmployee(dataGridView1, textBox6.Text, textBox5.Text, textBox7.Text, textBox8.Text, textBox9.Text);
        }

        private void AdminStaffEdit_Load(object sender, EventArgs e)
        {
            Staff a = new Staff();
            a.GetStaff();
            a.StaffTable(dataGridView1, a.staff);
        }
    }
}
