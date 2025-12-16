using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace regform
{
    public partial class register : Form
    {
        public static readonly string connectionString = "Server=localhost;User ID=root;Pooling=true;";
        public static MySqlConnection? connection;


        public static void Connect()
        {
            connection = new MySqlConnection(connectionString);
            connection.Open();
        }

        public static void Disconnect()
        {
            if (connection != null)
            {
                connection.Close();
                connection.Dispose();
                connection = null;
            }
        }
        public register()
        {
            InitializeComponent();

            textBox3.UseSystemPasswordChar = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            Form1 IForm = new Form1();
            IForm.Show();
            this.Hide();


        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public static void CreateAllTable()
        {
            string sql = @"
            CREATE DATABASE IF NOT EXISTS ConsoleApp1;
            USE ConsoleApp1;
            
            CREATE TABLE IF NOT EXISTS Users (
            user_id INT AUTO_INCREMENT PRIMARY KEY,
            email VARCHAR(100) NOT NULL UNIQUE,
            username VARCHAR(50) NOT NULL,
            password VARCHAR(255) NOT NULL            
            );";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.ExecuteNonQuery();
            Console.WriteLine("test success");
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.UseSystemPasswordChar = !checkBox1.Checked;

            if (checkBox1.Checked)
            {
                textBox3.UseSystemPasswordChar = false;
            }
            else
            {
                textBox3.UseSystemPasswordChar = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = @"
            INSERT INTO Users (email, username, password)
            VALUES (@email, @username, @password);
            ";
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@email", textBox1.Text);
                cmd.Parameters.AddWithValue("@username", textBox2.Text);
                cmd.Parameters.AddWithValue("@password", textBox3.Text); // hash later

                cmd.ExecuteNonQuery();
            }

            Form1 IForm = new Form1();
            IForm.Show();
            this.Hide();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
