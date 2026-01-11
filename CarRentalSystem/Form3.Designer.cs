namespace CarRentalSystem
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            pictureBox1 = new PictureBox();
            btnCars = new Button();
            btnRentals = new Button();
            btnCustomers = new Button();
            btnUsers = new Button();
            contextMenuStripCars = new ContextMenuStrip(components);
            ManageCarToolStripMenuItem = new ToolStripMenuItem();
            viewCarsToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStripRentals = new ContextMenuStrip(components);
            rentCarToolStripMenuItem = new ToolStripMenuItem();
            viewRentalsToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStripCustomers = new ContextMenuStrip(components);
            ManageCustomersToolStripMenuItem = new ToolStripMenuItem();
            viewCustomerToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStripUsers = new ContextMenuStrip(components);
            viewUsersToolStripMenuItem = new ToolStripMenuItem();
            btnReport = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            contextMenuStripCars.SuspendLayout();
            contextMenuStripRentals.SuspendLayout();
            contextMenuStripCustomers.SuspendLayout();
            contextMenuStripUsers.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-10, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(820, 463);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnCars
            // 
            btnCars.BackColor = Color.Black;
            btnCars.FlatStyle = FlatStyle.Flat;
            btnCars.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCars.ForeColor = Color.FromArgb(40, 181, 222);
            btnCars.Location = new Point(95, 129);
            btnCars.Name = "btnCars";
            btnCars.Size = new Size(244, 40);
            btnCars.TabIndex = 1;
            btnCars.Text = "Cars";
            btnCars.UseVisualStyleBackColor = false;
            btnCars.Click += btnCars_Click;
            // 
            // btnRentals
            // 
            btnRentals.BackColor = Color.Black;
            btnRentals.FlatStyle = FlatStyle.Flat;
            btnRentals.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRentals.ForeColor = Color.FromArgb(40, 181, 222);
            btnRentals.Location = new Point(95, 192);
            btnRentals.Name = "btnRentals";
            btnRentals.Size = new Size(244, 40);
            btnRentals.TabIndex = 2;
            btnRentals.Text = "Rentals";
            btnRentals.UseVisualStyleBackColor = false;
            btnRentals.Click += btnRentals_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.Black;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCustomers.ForeColor = Color.FromArgb(40, 181, 222);
            btnCustomers.Location = new Point(95, 255);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(244, 40);
            btnCustomers.TabIndex = 3;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.Black;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsers.ForeColor = Color.FromArgb(40, 181, 222);
            btnUsers.Location = new Point(95, 318);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(244, 40);
            btnUsers.TabIndex = 4;
            btnUsers.Text = "Users";
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // contextMenuStripCars
            // 
            contextMenuStripCars.BackColor = Color.FromArgb(40, 181, 222);
            contextMenuStripCars.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contextMenuStripCars.Items.AddRange(new ToolStripItem[] { ManageCarToolStripMenuItem, viewCarsToolStripMenuItem });
            contextMenuStripCars.Name = "contextMenuStripCars";
            contextMenuStripCars.RenderMode = ToolStripRenderMode.System;
            contextMenuStripCars.Size = new Size(178, 56);
            // 
            // ManageCarToolStripMenuItem
            // 
            ManageCarToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ManageCarToolStripMenuItem.Name = "ManageCarToolStripMenuItem";
            ManageCarToolStripMenuItem.Size = new Size(177, 26);
            ManageCarToolStripMenuItem.Text = "Manage Cars";
          ManageCarToolStripMenuItem.Click += ManageCarToolStripMenuItem_Click;
            // 
            // viewCarsToolStripMenuItem
            // 
            viewCarsToolStripMenuItem.Name = "viewCarsToolStripMenuItem";
            viewCarsToolStripMenuItem.Size = new Size(177, 26);
            viewCarsToolStripMenuItem.Text = "View Cars";
            viewCarsToolStripMenuItem.Click += viewCarsToolStripMenuItem_Click;
            // 
            // contextMenuStripRentals
            // 
            contextMenuStripRentals.BackColor = Color.FromArgb(40, 181, 222);
            contextMenuStripRentals.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contextMenuStripRentals.Items.AddRange(new ToolStripItem[] { rentCarToolStripMenuItem, viewRentalsToolStripMenuItem });
            contextMenuStripRentals.Name = "contextMenuStripRentals";
            contextMenuStripRentals.RenderMode = ToolStripRenderMode.System;
            contextMenuStripRentals.Size = new Size(179, 56);
            // 
            // rentCarToolStripMenuItem
            // 
            rentCarToolStripMenuItem.Name = "rentCarToolStripMenuItem";
            rentCarToolStripMenuItem.Size = new Size(178, 26);
            rentCarToolStripMenuItem.Text = "Rent Car";
            rentCarToolStripMenuItem.Click += rentCarToolStripMenuItem_Click;
            // 
            // viewRentalsToolStripMenuItem
            // 
            viewRentalsToolStripMenuItem.Name = "viewRentalsToolStripMenuItem";
            viewRentalsToolStripMenuItem.Size = new Size(178, 26);
            viewRentalsToolStripMenuItem.Text = "View Rentals";
            viewRentalsToolStripMenuItem.Click += viewRentalsToolStripMenuItem_Click;
            // 
            // contextMenuStripCustomers
            // 
            contextMenuStripCustomers.BackColor = Color.FromArgb(40, 181, 222);
            contextMenuStripCustomers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contextMenuStripCustomers.Items.AddRange(new ToolStripItem[] { ManageCustomersToolStripMenuItem, viewCustomerToolStripMenuItem });
            contextMenuStripCustomers.Name = "contextMenuStripCustomers";
            contextMenuStripCustomers.RenderMode = ToolStripRenderMode.System;
            contextMenuStripCustomers.Size = new Size(227, 78);
            // 
            // ManageCustomersToolStripMenuItem
            // 
            ManageCustomersToolStripMenuItem.Name = "ManageCustomersToolStripMenuItem";
            ManageCustomersToolStripMenuItem.Size = new Size(226, 26);
            ManageCustomersToolStripMenuItem.Text = "Manage Customers";
            ManageCustomersToolStripMenuItem.Click += ManageCustomersToolStripMenuItem_Click;
            // 
            // viewCustomerToolStripMenuItem
            // 
            viewCustomerToolStripMenuItem.Name = "viewCustomerToolStripMenuItem";
            viewCustomerToolStripMenuItem.Size = new Size(202, 26);
            viewCustomerToolStripMenuItem.Text = "View Customers";
            viewCustomerToolStripMenuItem.Click += viewCustomerToolStripMenuItem_Click;
            // 
            // contextMenuStripUsers
            // 
            contextMenuStripUsers.BackColor = Color.FromArgb(40, 181, 222);
            contextMenuStripUsers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contextMenuStripUsers.Items.AddRange(new ToolStripItem[] { viewUsersToolStripMenuItem });
            contextMenuStripUsers.Name = "contextMenuStripUsers";
            contextMenuStripUsers.RenderMode = ToolStripRenderMode.System;
            contextMenuStripUsers.Size = new Size(164, 30);
            // 
            // viewUsersToolStripMenuItem
            // 
            viewUsersToolStripMenuItem.Name = "viewUsersToolStripMenuItem";
            viewUsersToolStripMenuItem.Size = new Size(163, 26);
            viewUsersToolStripMenuItem.Text = "View Users";
            viewUsersToolStripMenuItem.Click += viewUsersToolStripMenuItem_Click;
            // 
            // btnReport
            // 
            btnReport.BackColor = Color.Black;
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReport.ForeColor = Color.FromArgb(40, 181, 222);
            btnReport.Location = new Point(95, 381);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(244, 40);
            btnReport.TabIndex = 5;
            btnReport.Text = "Rental Summary";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnReport_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(40, 181, 222);
            ClientSize = new Size(800, 450);
            Controls.Add(btnReport);
            Controls.Add(btnUsers);
            Controls.Add(btnCustomers);
            Controls.Add(btnRentals);
            Controls.Add(btnCars);
            Controls.Add(pictureBox1);
            Name = "Form3";
            Text = "Main Form";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            contextMenuStripCars.ResumeLayout(false);
            contextMenuStripRentals.ResumeLayout(false);
            contextMenuStripCustomers.ResumeLayout(false);
            contextMenuStripUsers.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnCars;
        private Button btnRentals;
        private Button btnCustomers;
        private Button btnUsers;
        private ContextMenuStrip contextMenuStripCars;
        private ToolStripMenuItem ManageCarToolStripMenuItem;
        private ToolStripMenuItem viewCarsToolStripMenuItem;
        private ContextMenuStrip contextMenuStripRentals;
        private ToolStripMenuItem rentCarToolStripMenuItem;
        private ToolStripMenuItem viewRentalsToolStripMenuItem;
        private ContextMenuStrip contextMenuStripCustomers;
        private ToolStripMenuItem ManageCustomersToolStripMenuItem;
        private ToolStripMenuItem viewCustomerToolStripMenuItem;
        private ContextMenuStrip contextMenuStripUsers;
        private ToolStripMenuItem viewUsersToolStripMenuItem;
        private Button btnReport;
    }
}