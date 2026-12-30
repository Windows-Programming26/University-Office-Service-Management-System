using System;
using System.Windows.Forms;

namespace UniverstiyOfficeService
{
    public partial class Form1 : Form
    {
        public Form1() { InitializeComponent(); }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "1234" && comboBox1.Text == "Admin")
            {
                new Form2(textBox1.Text).Show();
                this.Hide();
            }
            else MessageBox.Show("Wrong username, password or role.");
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}