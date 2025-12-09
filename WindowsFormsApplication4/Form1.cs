using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string log = textBox1.Text;
            string pas = textBox2.Text;
            if (log == login && pas == password)
            {
                Form2 newForm2 = new Form2();
                this.Hide();
                newForm2.Show();
            }
            else
            {
                MessageBox.Show("Не правильно введен логин или пароль!", "Внимание!");

            }
        }
        string login = "1234";
        string password = "2025";
    }

}
