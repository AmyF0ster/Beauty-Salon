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
    public partial class AdminProviders : Form
    {
        public AdminProviders()
        {
            InitializeComponent();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AdminFormMain main = new AdminFormMain();
            main.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.DeleteProvider(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.AddProvider(dataGridView1, textBox4, textBox5, textBox6);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.EditProvider(dataGridView1, textBox5.Text, textBox6.Text, textBox4.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.Select(dataGridView1, textBox4, textBox5, textBox6);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.Search(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void AdminProviders_Load(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.GetProviders();
            a.ProviderTable(dataGridView1, a.providers);
            ProviderEmployee b = new ProviderEmployee();
            b.GetProvidersStaff();
            b.ProviderStaffTable(dataGridView2, b.ps);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ProviderEmployee a = new ProviderEmployee();
            a.DeletePS(dataGridView2);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ProviderEmployee a = new ProviderEmployee();
            a.EditPS(dataGridView2, textBox8.Text, textBox7.Text);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ProviderEmployee a = new ProviderEmployee();
            a.AddPS(dataGridView2, textBox7, textBox8);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ProviderEmployee a = new ProviderEmployee();
            a.Select(dataGridView2, textBox7, textBox8);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.Document();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Providers a = new Providers();
            a.Sort(dataGridView1, radioButton1, radioButton2);
        }
    }
}
