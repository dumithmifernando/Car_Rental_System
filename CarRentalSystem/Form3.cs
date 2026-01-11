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

namespace CarRentalSystem
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnCars_Click(object sender, EventArgs e)
        {
            contextMenuStripCars.Show(btnCars, new Point(btnCars.Width, 0));
        }

        private void btnRentals_Click(object sender, EventArgs e)
        {
            contextMenuStripRentals.Show(btnRentals, new Point(btnRentals.Width, 0));
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            contextMenuStripCustomers.Show(btnCustomers, new Point(btnCustomers.Width, 0));
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            contextMenuStripUsers.Show(btnUsers, new Point(btnUsers.Width, 0));
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.ShowDialog();
        }

        private void ManageCarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void viewCarsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewCars viewCars = new ViewCars();
            viewCars.Show();
        }

        private void rentCarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Rental rental = new Rental();
            rental.Show();
        }

        private void viewRentalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewRentals viewRentals = new ViewRentals();    
            viewRentals.Show();
        }

        private void ManageCustomersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Manage_Customers manage_Customers = new Manage_Customers(); 
            manage_Customers.Show();
        }

        private void viewCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewCustomers viewCustomers = new ViewCustomers();
            viewCustomers.Show();
        }

        private void viewUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewUsers viewUsers = new ViewUsers();
            viewUsers.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
