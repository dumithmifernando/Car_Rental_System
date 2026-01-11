using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CarRentalSystem
{
    public partial class Form4 : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";
        string availability;

        private void ClearFields()
        {
            txtCarID.Clear();
            txtMake.Clear();
            txtModel.Clear();
            txtYear.Clear();
            numericUpDown1.Value = 5000;
            checkBox1.Checked = false;
        }
        public Form4()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            string sql = "INSERT INTO Cars (CarID,Make,Model,Year,Rental_Price,Availability) VALUES (@CarID,@Make,@Model,@Year,@Rental_Price,@Availability)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@CarID", txtCarID.Text);
            cmd.Parameters.AddWithValue("@Make", txtMake.Text);
            cmd.Parameters.AddWithValue("@Model", txtModel.Text);
            cmd.Parameters.AddWithValue("@Year", txtYear.Text);
            cmd.Parameters.AddWithValue("@Rental_Price", numericUpDown1.Value);

            if (checkBox1.Checked.ToString() == "True")
            {
                availability = "Available";
            }
            else
            {
                availability = "Not Available";
            }

            cmd.Parameters.AddWithValue("@Availability", availability);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                ClearFields();
                MessageBox.Show("Car Added Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            string sql = "UPDATE Cars SET Make=@Make, Model=@Model, Year=@Year,Rental_Price=@Rental_Price,Availability=@Availability WHERE CarID=@CarID";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CarID", txtCarID.Text);
            cmd.Parameters.AddWithValue("@Make", txtMake.Text);
            cmd.Parameters.AddWithValue("@Model", txtModel.Text);
            cmd.Parameters.AddWithValue("@Year", txtYear.Text);
            cmd.Parameters.AddWithValue("@Rental_Price", numericUpDown1.Value);

            string availability;
            if (checkBox1.Checked.ToString() == "True")
            {
                availability = "Available";
            }
            else
            {
                availability = "Not Available";
            }

            cmd.Parameters.AddWithValue("@Availability", availability);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                ClearFields();
                MessageBox.Show("Car Updated Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            string sql = "DELETE FROM Cars WHERE CarID=@CarID";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CarID", txtCarID.Text);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                ClearFields();
                MessageBox.Show("Car Deleted Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ClearFields();
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            string sql2 = "SELECT MAX(CarID) FROM Cars";
            SqlCommand cmd2 = new SqlCommand(sql2, conn);

            string CarID;
            try
            {
                conn.Open();
                int count = (int)cmd2.ExecuteScalar(); //Executes the query and get the number of rows that matches.
                count++;
                CarID = Convert.ToString(count);

                txtCarID.Text = CarID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database:\n" + ex.Message);
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarID.Text))
            {
                MessageBox.Show("Please enter a CarID to search.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Cars WHERE CarID = @CarID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CarID", txtCarID.Text);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtCarID.Text = reader["CarID"].ToString();
                                txtMake.Text = reader["Make"].ToString();
                                txtModel.Text = reader["Model"].ToString();
                                txtYear.Text = reader["Year"].ToString();
                                numericUpDown1.Value = (decimal)reader["Rental_Price"];
                                availability = reader["Availability"].ToString();

                                if (availability == "Available")
                                {
                                    checkBox1.Checked = true;
                                }
                                else
                                {
                                    checkBox1.Checked = false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("No car found with the provided CarID.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void txtModel_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
