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
    public partial class AdminProducts : Form
    {
        public AdminProducts()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AdminFormMain a = new AdminFormMain();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.EditProduct(dataGridView1, comboBox1.Text, textBox6.Text,textBox7.Text, textBox5.Text, textBox8.Text, textBox9.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.AddProduct(dataGridView1, textBox4, comboBox1, textBox6, textBox7, textBox5, textBox8, textBox9);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.DeleteProduct(dataGridView1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.Select(dataGridView1, textBox4, comboBox1, textBox6, textBox7, textBox5, textBox8, textBox9);
        }

        private void AdminProducts_Load(object sender, EventArgs e)
        {
            Product a = new Product();
            a.GetProducts();
            a.CompanyId(comboBox1);
            a.ProductTable(dataGridView1, a.products);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.Search(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.Document();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.Sort(dataGridView1, radioButton1, radioButton2, radioButton3);
        }
    }
}
