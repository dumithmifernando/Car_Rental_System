namespace CarRentalSystem
{
    partial class Rental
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rental));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            dateTimeRental = new DateTimePicker();
            dateTimeReturn = new DateTimePicker();
            txtRent = new TextBox();
            txtRental_ID = new TextBox();
            comboBoxCars = new ComboBox();
            comboBoxCustomers = new ComboBox();
            checkBox1 = new CheckBox();
            btnRent = new Button();
            btnClear = new Button();
            btnExit = new Button();
            btnTotalRent = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(40, 181, 222);
            label1.Location = new Point(126, 115);
            label1.Name = "label1";
            label1.Size = new Size(83, 21);
            label1.TabIndex = 0;
            label1.Text = "Rental_ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(40, 181, 222);
            label2.Location = new Point(126, 205);
            label2.Name = "label2";
            label2.Size = new Size(83, 21);
            label2.TabIndex = 1;
            label2.Text = "Customer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(40, 181, 222);
            label3.Location = new Point(126, 160);
            label3.Name = "label3";
            label3.Size = new Size(35, 21);
            label3.TabIndex = 2;
            label3.Text = "Car";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(40, 181, 222);
            label5.Location = new Point(126, 295);
            label5.Name = "label5";
            label5.Size = new Size(101, 21);
            label5.TabIndex = 4;
            label5.Text = "Return Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Black;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(40, 181, 222);
            label6.Location = new Point(126, 250);
            label6.Name = "label6";
            label6.Size = new Size(99, 21);
            label6.TabIndex = 5;
            label6.Text = "Rental Date";
            // 
            // dateTimeRental
            // 
            dateTimeRental.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimeRental.Location = new Point(284, 248);
            dateTimeRental.Name = "dateTimeRental";
            dateTimeRental.Size = new Size(415, 25);
            dateTimeRental.TabIndex = 7;
            // 
            // dateTimeReturn
            // 
            dateTimeReturn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimeReturn.Location = new Point(284, 293);
            dateTimeReturn.Name = "dateTimeReturn";
            dateTimeReturn.Size = new Size(415, 25);
            dateTimeReturn.TabIndex = 8;
            // 
            // txtRent
            // 
            txtRent.BackColor = Color.FromArgb(40, 181, 222);
            txtRent.BorderStyle = BorderStyle.None;
            txtRent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtRent.Location = new Point(284, 345);
            txtRent.Name = "txtRent";
            txtRent.Size = new Size(415, 22);
            txtRent.TabIndex = 9;
            // 
            // txtRental_ID
            // 
            txtRental_ID.BackColor = Color.FromArgb(40, 181, 222);
            txtRental_ID.BorderStyle = BorderStyle.None;
            txtRental_ID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRental_ID.Location = new Point(284, 113);
            txtRental_ID.Name = "txtRental_ID";
            txtRental_ID.Size = new Size(415, 18);
            txtRental_ID.TabIndex = 10;
            // 
            // comboBoxCars
            // 
            comboBoxCars.BackColor = Color.FromArgb(40, 181, 222);
            comboBoxCars.FlatStyle = FlatStyle.Flat;
            comboBoxCars.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxCars.FormattingEnabled = true;
            comboBoxCars.Location = new Point(284, 158);
            comboBoxCars.Name = "comboBoxCars";
            comboBoxCars.Size = new Size(415, 25);
            comboBoxCars.TabIndex = 11;
            comboBoxCars.SelectedIndexChanged += comboBoxCars_SelectedIndexChanged;
            // 
            // comboBoxCustomers
            // 
            comboBoxCustomers.BackColor = Color.FromArgb(40, 181, 222);
            comboBoxCustomers.FlatStyle = FlatStyle.Flat;
            comboBoxCustomers.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxCustomers.FormattingEnabled = true;
            comboBoxCustomers.Location = new Point(284, 203);
            comboBoxCustomers.Name = "comboBoxCustomers";
            comboBoxCustomers.Size = new Size(415, 25);
            comboBoxCustomers.TabIndex = 12;
            comboBoxCustomers.SelectedIndexChanged += comboBoxCustomers_SelectedIndexChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.FromArgb(40, 181, 222);
            checkBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            checkBox1.ForeColor = Color.Black;
            checkBox1.Location = new Point(126, 400);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(91, 25);
            checkBox1.TabIndex = 13;
            checkBox1.Text = "Confirm";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnRent
            // 
            btnRent.BackColor = Color.Black;
            btnRent.FlatStyle = FlatStyle.Flat;
            btnRent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRent.ForeColor = Color.FromArgb(40, 181, 222);
            btnRent.Location = new Point(284, 400);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(100, 30);
            btnRent.TabIndex = 14;
            btnRent.Text = "Rent";
            btnRent.UseVisualStyleBackColor = false;
            btnRent.Click += btnRent_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Black;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(40, 181, 222);
            btnClear.Location = new Point(442, 400);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Black;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.FromArgb(40, 181, 222);
            btnExit.Location = new Point(599, 400);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 16;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnTotalRent
            // 
            btnTotalRent.BackColor = Color.FromArgb(40, 181, 222);
            btnTotalRent.FlatStyle = FlatStyle.Flat;
            btnTotalRent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTotalRent.ForeColor = Color.Black;
            btnTotalRent.Location = new Point(126, 340);
            btnTotalRent.Name = "btnTotalRent";
            btnTotalRent.Size = new Size(100, 30);
            btnTotalRent.TabIndex = 18;
            btnTotalRent.Text = "Total Rent";
            btnTotalRent.UseVisualStyleBackColor = false;
            btnTotalRent.Click += btnTotalRent_Click;
            // 
            // Rental
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnTotalRent);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnRent);
            Controls.Add(checkBox1);
            Controls.Add(comboBoxCustomers);
            Controls.Add(comboBoxCars);
            Controls.Add(txtRental_ID);
            Controls.Add(txtRent);
            Controls.Add(dateTimeReturn);
            Controls.Add(dateTimeRental);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Rental";
            Text = "Rental";
            Load += Rental_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private DateTimePicker dateTimeRental;
        private DateTimePicker dateTimeReturn;
        private TextBox txtRent;
        private TextBox txtRental_ID;
        private ComboBox comboBoxCars;
        private ComboBox comboBoxCustomers;
        private CheckBox checkBox1;
        private Button btnRent;
        private Button btnClear;
        private Button btnExit;
        private Button btnTotalRent;
    }
}