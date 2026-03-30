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
    public partial class AdminAppointmentsForm : Form
    {
        public AdminAppointmentsForm()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AdminFormMain a =new AdminFormMain();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.EditAppointments(dataGridView1, textBox4.Text, comboBox2.Text, comboBox1.Text, comboBox3.Text, dateTimePicker1.Value, textBox6, textBox7);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Select(dataGridView1, textBox4, comboBox2, comboBox1, comboBox3,  dateTimePicker1, textBox6, textBox7);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.AddAppointment(dataGridView1, textBox4, comboBox2, comboBox1, comboBox3, dateTimePicker1, textBox6, textBox7);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.DeleteAppointment(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.AdminSearch(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void AdminAppointmentsForm_Load(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.GetAppointments();
            a.Appointmentable(dataGridView1, a.appointments);
            a.AppointmentClient(comboBox2);
            a.AppointmentService(comboBox3);
            a.Appointmentstaff(comboBox1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Print a = new Print();
            a.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Appointment a = new Appointment();
            a.Sort(dataGridView1, radioButton1, radioButton2, radioButton3);
        }
    }
}
