namespace CarRentalSystem
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            checkBox1 = new CheckBox();
            txtCarID = new TextBox();
            txtMake = new TextBox();
            txtModel = new TextBox();
            numericUpDown1 = new NumericUpDown();
            txtYear = new TextBox();
            btnExit = new Button();
            btn_Search = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Black;
            btnAdd.BackgroundImageLayout = ImageLayout.Center;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.FromArgb(40, 181, 222);
            btnAdd.Location = new Point(579, 120);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 30);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Black;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.FromArgb(40, 181, 222);
            btnUpdate.Location = new Point(579, 170);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Black;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.FromArgb(40, 181, 222);
            btnDelete.Location = new Point(579, 220);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 30);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Black;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(40, 181, 222);
            btnClear.Location = new Point(579, 320);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(40, 181, 222);
            label1.Location = new Point(84, 129);
            label1.Name = "label1";
            label1.Size = new Size(56, 21);
            label1.TabIndex = 4;
            label1.Text = "Car ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(40, 181, 222);
            label2.Location = new Point(84, 179);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 5;
            label2.Text = "Make";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(40, 181, 222);
            label3.Location = new Point(84, 229);
            label3.Name = "label3";
            label3.Size = new Size(59, 21);
            label3.TabIndex = 6;
            label3.Text = "Model";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(40, 181, 222);
            label4.Location = new Point(84, 279);
            label4.Name = "label4";
            label4.Size = new Size(43, 21);
            label4.TabIndex = 7;
            label4.Text = "Year";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(40, 181, 222);
            label5.Location = new Point(84, 329);
            label5.Name = "label5";
            label5.Size = new Size(101, 21);
            label5.TabIndex = 8;
            label5.Text = "Rental Price";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.FromArgb(40, 181, 222);
            checkBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            checkBox1.Location = new Point(84, 375);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(101, 25);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Available";
            checkBox1.UseVisualStyleBackColor = false;
            // 
            // txtCarID
            // 
            txtCarID.BackColor = Color.FromArgb(40, 181, 222);
            txtCarID.BorderStyle = BorderStyle.None;
            txtCarID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCarID.Location = new Point(274, 128);
            txtCarID.Name = "txtCarID";
            txtCarID.Size = new Size(178, 22);
            txtCarID.TabIndex = 10;
            // 
            // txtMake
            // 
            txtMake.BackColor = Color.FromArgb(40, 181, 222);
            txtMake.BorderStyle = BorderStyle.None;
            txtMake.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMake.Location = new Point(274, 178);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(178, 22);
            txtMake.TabIndex = 11;
            // 
            // txtModel
            // 
            txtModel.BackColor = Color.FromArgb(40, 181, 222);
            txtModel.BorderStyle = BorderStyle.None;
            txtModel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtModel.Location = new Point(274, 228);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(178, 22);
            txtModel.TabIndex = 12;
            txtModel.TextChanged += txtModel_TextChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BackColor = Color.FromArgb(40, 181, 222);
            numericUpDown1.BorderStyle = BorderStyle.None;
            numericUpDown1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numericUpDown1.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDown1.Location = new Point(274, 325);
            numericUpDown1.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 5000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(178, 25);
            numericUpDown1.TabIndex = 13;
            numericUpDown1.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // txtYear
            // 
            txtYear.BackColor = Color.FromArgb(40, 181, 222);
            txtYear.BorderStyle = BorderStyle.None;
            txtYear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtYear.Location = new Point(274, 278);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(178, 22);
            txtYear.TabIndex = 14;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Black;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(40, 181, 222);
            btnExit.Location = new Point(579, 370);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 15;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btn_Search
            // 
            btn_Search.BackColor = Color.Black;
            btn_Search.BackgroundImageLayout = ImageLayout.Stretch;
            btn_Search.FlatStyle = FlatStyle.Flat;
            btn_Search.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_Search.ForeColor = Color.FromArgb(40, 181, 222);
            btn_Search.Location = new Point(579, 270);
            btn_Search.Name = "btn_Search";
            btn_Search.Size = new Size(100, 30);
            btn_Search.TabIndex = 16;
            btn_Search.Text = "Search";
            btn_Search.UseVisualStyleBackColor = false;
            btn_Search.Click += btn_Search_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Search);
            Controls.Add(btnExit);
            Controls.Add(txtYear);
            Controls.Add(numericUpDown1);
            Controls.Add(txtModel);
            Controls.Add(txtMake);
            Controls.Add(txtCarID);
            Controls.Add(checkBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "Form4";
            Text = "Manage Cars";
            Load += Form4_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private CheckBox checkBox1;
        private TextBox txtCarID;
        private TextBox txtMake;
        private TextBox txtModel;
        private NumericUpDown numericUpDown1;
        private TextBox txtYear;
        private Button btnExit;
        private Button btn_Search;
    }
}