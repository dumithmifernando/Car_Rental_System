using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class Form5 : Form
    {
        string connectionString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=CarRentalSystem; Integrated Security=True; ";

        public Form5()
        {
            InitializeComponent();
        }

        private List<RentalData> GetRentalData()
        {
            var list = new List<RentalData>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT CarMake, Total_Rent FROM Rental";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RentalData
                        {
                            CarMake = reader.GetString(0),
                            Total_Rent = reader.GetDecimal(1)
                        });
                    }
                }
            }
            return list;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            var reportViewer = new ReportViewer
            {
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local
            };
            this.Controls.Add(reportViewer);
            reportViewer.LocalReport.ReportPath = "E:\\Desktop\\COSC 31112 Visual Programming\\0_NEW\\CarRentalSystem\\Rentals_On_CarMake.rdlc";
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", GetRentalData()));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", GetRentalData()));
            reportViewer.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    public class RentalData
    {
        public string CarMake { get; set; }
        public decimal Total_Rent { get; set; }
    }
}


