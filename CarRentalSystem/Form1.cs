using System.Data;
using System.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class Form1 : Form
    {
        private bool IsValid;
        private int count;

        private bool IsValidUser(string username, string password)
        {
            bool isValid = false;

            string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";
            using SqlConnection connection = new SqlConnection(connectionString);
            string sql = "SELECT COUNT(*) FROM Login WHERE username=@Username AND password=@Password;";
            using SqlCommand cmd = new SqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            try
            {
                connection.Open();
                count = (int)cmd.ExecuteScalar(); //Executes the query and get the number of rows that matches.
                IsValid = count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database:\n" + ex.Message);
            }
            return IsValid;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (IsValidUser(username, password))
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Proceed to next form
                Form3 form3 = new Form3();
                this.Hide();
                form3.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
