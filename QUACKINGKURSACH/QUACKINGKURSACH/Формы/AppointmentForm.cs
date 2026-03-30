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
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.MakeAnAppointment(textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, dateTimePicker2.Value, dateTimePicker1.Value, comboBox2, comboBox1);
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.AppointmentService(comboBox1);
            a.Appointmentstaff(comboBox2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClientForm a = new ClientForm();
            a.Show();
            this.Close();
        }
    }
}
