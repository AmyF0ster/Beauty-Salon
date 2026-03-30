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
    public partial class StaffForm : Form
    {
        
        public StaffForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 a = new Form1();
            a.Show();
            this.Close();
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.GetAppointments();
            a.Appointmentable(dataGridView1, a.appointments);
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Search(dataGridView1, textBox1, textBox2, textBox3);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Sort(dataGridView1, radioButton1, radioButton2, radioButton3);
        }
    }
}
