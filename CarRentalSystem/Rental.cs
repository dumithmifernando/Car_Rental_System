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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace CarRentalSystem
{
    public partial class Rental : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";
        private decimal rentalPrice;
        private int car_ID;
        private string carMake;
        private string carModel;
        private string customerID;

        private void LoadCars()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT CarID, CAST(CarID AS NVARCHAR) + ' ' + Make + ' ' + Model + ' (' + CAST(Year AS NVARCHAR) + ')' AS CarDisplay FROM Cars WHERE Availability = 'Available'";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxCars.DataSource = dt;
                comboBoxCars.DisplayMember = "CarDisplay"; // what is shown to the user
                comboBoxCars.ValueMember = "CarID";        // CarID is used as selected value for the other methods
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT NIC, NIC + '-' + FirstName + ' ' + LastName  AS CustomerDisplay FROM Customer ";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxCustomers.DataSource = dt;
                comboBoxCustomers.DisplayMember = "CustomerDisplay"; // what is shown to the user
                comboBoxCustomers.ValueMember = "NIC";        // NIC is used as selected value for the other methods
            }
        }

        private int getCar_ID()
        {
            string carEntity = comboBoxCars.SelectedValue.ToString();
            string[] car = carEntity.Split(' ');
            car_ID = Convert.ToInt32(car[0]);
            return car_ID;
        }

        private void getCarMakeAndModel(int carId, out string make, out string model)
        {
            make = string.Empty;
            model = string.Empty;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Make, Model FROM Cars WHERE CarID = @CarID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CarID", carId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            make = reader["Make"].ToString();
                            model = reader["Model"].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving car make and model: " + ex.Message);
                }
            }
        }

        private string getCustomerID()
        {
            string customerEntity = comboBoxCustomers.SelectedValue.ToString();
            string[] customer = customerEntity.Split('-');
            customerID = customer[0];
            return customerID;
        }

        private void ClearFields()
        {
            txtRental_ID.Clear();
            txtRent.Clear();
            checkBox1.Checked = false;
        }

        public Rental()
        {
            InitializeComponent();
        }

        private void dateTimeReturn_ValueChanged(object sender, EventArgs e)
        {
            //CalculateTotalRent();
        }


        private void btnRent_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                getCar_ID();
                getCarMakeAndModel(car_ID, out carMake, out carModel);
                getCustomerID();
                SqlConnection con = new SqlConnection(connectionString);
                string query = @"INSERT INTO Rental (Rental_ID, CustomerID, CarID, CarMake, CarModel, RentalDate, ReturnDate, Total_Rent) VALUES (@Rental_ID, @CustomerID, @CarID, @CarMake, @CarModel, @RentalDate, @ReturnDate, @Total_Rent)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Rental_ID", txtRental_ID.Text);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@CarID", car_ID);
                cmd.Parameters.AddWithValue("@CarMake", carMake);
                cmd.Parameters.AddWithValue("@CarModel", carModel);
                cmd.Parameters.AddWithValue("@RentalDate", dateTimeRental.Value);
                cmd.Parameters.AddWithValue("@ReturnDate", dateTimeReturn.Value);
                decimal TotalRent = Convert.ToDecimal(txtRent.Text);
                cmd.Parameters.AddWithValue("@Total_Rent", TotalRent);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClearFields();
                    MessageBox.Show("Rental Added Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please Confirm Your Rental.");
            }
        }

        private void Rental_Load(object sender, EventArgs e)
        {
            LoadCars();
            LoadCustomers();

            using SqlConnection conn = new SqlConnection(connectionString);
            string sql2 = "SELECT MAX(Rental_ID) FROM Rental";
            SqlCommand cmd2 = new SqlCommand(sql2, conn);

            string Rental_ID;
            try
            {
                conn.Open();
                int count = (int)cmd2.ExecuteScalar(); //Executes the query and get the number of rows that matches.
                count++;
                Rental_ID = Convert.ToString(count);

                txtRental_ID.Text = Rental_ID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database:\n" + ex.Message);
            }
        }

        private void btnTotalRent_Click(object sender, EventArgs e)
        {
            // Ensure a car is selected
            if (comboBoxCars.SelectedValue == null)
            {
                MessageBox.Show("Please select a car", "Missing Inputs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            getCar_ID();

            DateTime rentDate = dateTimeRental.Value.Date;
            DateTime returnDate = dateTimeReturn.Value.Date;

            // Ensure date range is valid
            if (returnDate <= rentDate)
            {
                MessageBox.Show("Return Date must be after Rental Date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Calculate number of rental days
            int totalDays = (returnDate - rentDate).Days;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Get rental price for the selected car
                SqlCommand cmd = new SqlCommand("SELECT Rental_Price FROM Cars WHERE CarID = @CarID", con);
                cmd.Parameters.AddWithValue("@CarID", car_ID);

                rentalPrice = (decimal)cmd.ExecuteScalar();
                if (rentalPrice != null)
                {
                    decimal totalAmount = totalDays * rentalPrice;

                    txtRent.Text = totalAmount.ToString(); // Currency format
                }
                else
                {
                    MessageBox.Show("Price Not Found", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxCars_SelectedIndexChanged(object sender, EventArgs e)
        {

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
    }
}
