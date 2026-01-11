using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class Form2 : Form
    {
        string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";

        private bool IsValidUsername(string username)
        {
            bool IsValid_username = false;

            string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";
            using SqlConnection connection = new SqlConnection(connectionString);
            string sql = "SELECT COUNT(*) FROM Login WHERE username=@Username;";
            using SqlCommand cmd = new SqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@Username", username);

            try
            {
                connection.Open();
                int count = (int)cmd.ExecuteScalar(); //Executes the query and get the number of rows that matches.
                IsValid_username = count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database:\n" + ex.Message);
            }
            return IsValid_username;
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;


            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsValidUsername(username))
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                string sql = "INSERT INTO Login(username, password) VALUES (@Username, @Password)";
                SqlCommand CMD = new SqlCommand(sql, connection);
                CMD.Parameters.AddWithValue("@Username", txtUsername.Text);
                CMD.Parameters.AddWithValue("@password", txtPassword.Text);
                connection.Open();
                CMD.ExecuteNonQuery();
            
                DialogResult result = MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (result == DialogResult.OK)
                {
                    ClearFields();
                    this.Hide();
                }
            }
            else  
            {
                MessageBox.Show("Entered username is already exist.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
