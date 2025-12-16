using MySql.Data.MySqlClient;

namespace regform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            textBox2.UseSystemPasswordChar = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            register sForm = new register();
            sForm.Show();
            this.Hide();


        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        public void button1_Click(object sender, EventArgs e)
        {
            string sql = @"
            SELECT username, password
            FROM Users
            WHERE username = @username AND password = @password;";

            using (var cmd = new MySqlCommand(sql, register.connection))
            {
                cmd.Parameters.AddWithValue("@username", textBox1.Text);
                cmd.Parameters.AddWithValue("@password", textBox2.Text);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        MessageBox.Show("Login successful! ");
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password ");
                    }
                }
            }


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;

            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
