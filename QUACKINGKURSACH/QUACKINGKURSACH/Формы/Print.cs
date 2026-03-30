using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QUACKINGKURSACH
{
    public partial class Print : Form
    {
        public Print()
        {
            InitializeComponent();
        }

        private void Print_Load(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Appointmentstaff(comboBox1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Document(checkBox1, checkBox2, comboBox1, dateTimePicker1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminAppointmentsForm a = new AdminAppointmentsForm();
            a.Show();
            this.Close();
        }
    }
}
