using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
                string FIO, Adress, Phone;
                FIO = textBox1.Text;
                Adress = textBox2.Text;
                Phone = textBox3.Text;
                

                string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\\WindowsFormsApplication4\\Clients.accdb";
                OleDbConnection dbConnection = new OleDbConnection(connectionString);

                dbConnection.Open();
                string query = "INSERT INTO Clients VALUES (" + FIO + "','" + Adress+ "', '" + Phone + "')";
                OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

                if (dbCommand.ExecuteNonQuery() != 1)
                    MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
                else
                    MessageBox.Show("Данные добавлены", "Внимание!");
                dbConnection.Close();

                Form3 newForm3 = new Form3();
                this.Close();
                newForm3.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
