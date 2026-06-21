namespace pixel_mart_gangu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtReturnID = new TextBox();
            label4 = new Label();
            label6 = new Label();
            txtCustomerName = new TextBox();
            txtItemName = new TextBox();
            label5 = new Label();
            label7 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            txtLateDays = new TextBox();
            txtLateFee = new TextBox();
            label10 = new Label();
            label14 = new Label();
            txtDamageFee = new TextBox();
            txtTotalCharge = new TextBox();
            btnCalculateCharges = new Button();
            btnSaveReturn = new Button();
            btnClear = new Button();
            dtpDueDate = new DateTimePicker();
            dtpReturnDate = new DateTimePicker();
            cmbRentalID = new ComboBox();
            dgvReturns = new DataGridView();
            colRentalID = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colReturnDate = new DataGridViewTextBoxColumn();
            colLateDays = new DataGridViewTextBoxColumn();
            colLateFee = new DataGridViewTextBoxColumn();
            colDamageFee = new DataGridViewTextBoxColumn();
            colTotalCharge = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnConnectDB = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReturns).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(57, 51);
            label1.Name = "label1";
            label1.Size = new Size(533, 58);
            label1.TabIndex = 0;
            label1.Text = "RETURN MANAGEMENT";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(57, 140);
            label2.Name = "label2";
            label2.Size = new Size(103, 28);
            label2.TabIndex = 1;
            label2.Text = "Return ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(193, 140);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 2;
            // 
            // txtReturnID
            // 
            txtReturnID.Location = new Point(243, 144);
            txtReturnID.Name = "txtReturnID";
            txtReturnID.Size = new Size(371, 27);
            txtReturnID.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(60, 201);
            label4.Name = "label4";
            label4.Size = new Size(100, 28);
            label4.TabIndex = 4;
            label4.Text = "Rental ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(60, 276);
            label6.Name = "label6";
            label6.Size = new Size(164, 28);
            label6.TabIndex = 6;
            label6.Text = "Customer Name";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(243, 276);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(371, 27);
            txtCustomerName.TabIndex = 7;
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(243, 320);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(371, 27);
            txtItemName.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(57, 320);
            label5.Name = "label5";
            label5.Size = new Size(117, 28);
            label5.TabIndex = 8;
            label5.Text = "Item Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(57, 368);
            label7.Name = "label7";
            label7.Size = new Size(101, 28);
            label7.TabIndex = 8;
            label7.Text = "Due Date";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(57, 413);
            label11.Name = "label11";
            label11.Size = new Size(127, 28);
            label11.TabIndex = 10;
            label11.Text = "Return Date";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(54, 457);
            label12.Name = "label12";
            label12.Size = new Size(104, 28);
            label12.TabIndex = 13;
            label12.Text = "Late Days";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(54, 505);
            label13.Name = "label13";
            label13.Size = new Size(137, 28);
            label13.TabIndex = 12;
            label13.Text = "Late Fee (Rs.)";
            // 
            // txtLateDays
            // 
            txtLateDays.Location = new Point(240, 457);
            txtLateDays.Name = "txtLateDays";
            txtLateDays.ReadOnly = true;
            txtLateDays.Size = new Size(371, 27);
            txtLateDays.TabIndex = 15;
            // 
            // txtLateFee
            // 
            txtLateFee.Location = new Point(240, 505);
            txtLateFee.Name = "txtLateFee";
            txtLateFee.ReadOnly = true;
            txtLateFee.Size = new Size(371, 27);
            txtLateFee.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(54, 554);
            label10.Name = "label10";
            label10.Size = new Size(175, 28);
            label10.TabIndex = 17;
            label10.Text = "Damage Fee (Rs.)";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(54, 602);
            label14.Name = "label14";
            label14.Size = new Size(178, 28);
            label14.TabIndex = 16;
            label14.Text = "Total Charge (Rs.)";
            // 
            // txtDamageFee
            // 
            txtDamageFee.Location = new Point(240, 554);
            txtDamageFee.Name = "txtDamageFee";
            txtDamageFee.Size = new Size(371, 27);
            txtDamageFee.TabIndex = 19;
            // 
            // txtTotalCharge
            // 
            txtTotalCharge.Location = new Point(240, 602);
            txtTotalCharge.Name = "txtTotalCharge";
            txtTotalCharge.ReadOnly = true;
            txtTotalCharge.Size = new Size(371, 27);
            txtTotalCharge.TabIndex = 18;
            // 
            // btnCalculateCharges
            // 
            btnCalculateCharges.BackColor = SystemColors.InactiveCaption;
            btnCalculateCharges.Location = new Point(97, 769);
            btnCalculateCharges.Name = "btnCalculateCharges";
            btnCalculateCharges.Size = new Size(148, 56);
            btnCalculateCharges.TabIndex = 20;
            btnCalculateCharges.Text = "Calculate Charges";
            btnCalculateCharges.UseVisualStyleBackColor = false;
            btnCalculateCharges.Click += btnCalculateCharges_Click;
            // 
            // btnSaveReturn
            // 
            btnSaveReturn.BackColor = SystemColors.InactiveCaption;
            btnSaveReturn.Location = new Point(267, 769);
            btnSaveReturn.Name = "btnSaveReturn";
            btnSaveReturn.Size = new Size(153, 56);
            btnSaveReturn.TabIndex = 21;
            btnSaveReturn.Text = "Save/Return";
            btnSaveReturn.UseVisualStyleBackColor = false;
            btnSaveReturn.Click += btnSaveReturn_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.InactiveCaption;
            btnClear.Location = new Point(437, 769);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(153, 56);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Location = new Point(243, 369);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(371, 27);
            dtpDueDate.TabIndex = 23;
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Location = new Point(240, 413);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(371, 27);
            dtpReturnDate.TabIndex = 24;
            // 
            // cmbRentalID
            // 
            cmbRentalID.FormattingEnabled = true;
            cmbRentalID.Location = new Point(243, 201);
            cmbRentalID.Name = "cmbRentalID";
            cmbRentalID.Size = new Size(370, 28);
            cmbRentalID.TabIndex = 25;
            // 
            // dgvReturns
            // 
            dgvReturns.BackgroundColor = SystemColors.ActiveCaption;
            dgvReturns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReturns.Columns.AddRange(new DataGridViewColumn[] { colRentalID, colCustomerName, colDueDate, colReturnDate, colLateDays, colLateFee, colDamageFee, colTotalCharge });
            dgvReturns.Location = new Point(696, 189);
            dgvReturns.Name = "dgvReturns";
            dgvReturns.RowHeadersWidth = 51;
            dgvReturns.Size = new Size(1046, 593);
            dgvReturns.TabIndex = 26;
            dgvReturns.CellContentClick += dgvReturns_CellContentClick;
            // 
            // colRentalID
            // 
            colRentalID.HeaderText = "Rental ID";
            colRentalID.MinimumWidth = 6;
            colRentalID.Name = "colRentalID";
            colRentalID.Width = 125;
            // 
            // colCustomerName
            // 
            colCustomerName.HeaderText = "Customer Name";
            colCustomerName.MinimumWidth = 6;
            colCustomerName.Name = "colCustomerName";
            colCustomerName.Width = 125;
            // 
            // colDueDate
            // 
            colDueDate.HeaderText = "Due Date";
            colDueDate.MinimumWidth = 6;
            colDueDate.Name = "colDueDate";
            colDueDate.Width = 125;
            // 
            // colReturnDate
            // 
            colReturnDate.HeaderText = "Return Date";
            colReturnDate.MinimumWidth = 6;
            colReturnDate.Name = "colReturnDate";
            colReturnDate.Width = 125;
            // 
            // colLateDays
            // 
            colLateDays.HeaderText = "Late Days";
            colLateDays.MinimumWidth = 6;
            colLateDays.Name = "colLateDays";
            colLateDays.Width = 125;
            // 
            // colLateFee
            // 
            colLateFee.HeaderText = "Late Fee (Rs.)";
            colLateFee.MinimumWidth = 6;
            colLateFee.Name = "colLateFee";
            colLateFee.Width = 125;
            // 
            // colDamageFee
            // 
            colDamageFee.HeaderText = "Damage Fee (Rs.)";
            colDamageFee.MinimumWidth = 6;
            colDamageFee.Name = "colDamageFee";
            colDamageFee.Width = 125;
            // 
            // colTotalCharge
            // 
            colTotalCharge.HeaderText = "Total Charge (Rs.)";
            colTotalCharge.MinimumWidth = 6;
            colTotalCharge.Name = "colTotalCharge";
            colTotalCharge.Width = 125;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(1550, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(72, 45);
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(1617, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(140, 45);
            pictureBox2.TabIndex = 28;
            pictureBox2.TabStop = false;
            // 
            // btnConnectDB
            // 
            btnConnectDB.BackColor = SystemColors.InactiveCaption;
            btnConnectDB.Location = new Point(203, 852);
            btnConnectDB.Name = "btnConnectDB";
            btnConnectDB.Size = new Size(268, 45);
            btnConnectDB.TabIndex = 29;
            btnConnectDB.Text = "Connect Database";
            btnConnectDB.UseVisualStyleBackColor = false;
            btnConnectDB.Click += btnConnectDB_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1769, 927);
            Controls.Add(btnConnectDB);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(dgvReturns);
            Controls.Add(cmbRentalID);
            Controls.Add(dtpReturnDate);
            Controls.Add(dtpDueDate);
            Controls.Add(btnClear);
            Controls.Add(btnSaveReturn);
            Controls.Add(btnCalculateCharges);
            Controls.Add(txtTotalCharge);
            Controls.Add(txtDamageFee);
            Controls.Add(label14);
            Controls.Add(label10);
            Controls.Add(txtLateFee);
            Controls.Add(txtLateDays);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(txtItemName);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(txtCustomerName);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txtReturnID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Return Management ";
            ((System.ComponentModel.ISupportInitialize)dgvReturns).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtReturnID;
        private Label label4;
        private Label label6;
        private TextBox txtCustomerName;
        private TextBox txtItemName;
        private Label label5;
        private Label label7;
        private Label label11;
        private Label label12;
        private Label label13;
        private TextBox txtLateDays;
        private TextBox txtLateFee;
        private Label label10;
        private Label label14;
        private TextBox txtDamageFee;
        private TextBox txtTotalCharge;
        private Button btnCalculateCharges;
        private Button btnSaveReturn;
        private Button btnClear;
        private DateTimePicker dtpDueDate;
        private DateTimePicker dtpReturnDate;
        private ComboBox cmbRentalID;
        private DataGridView dgvReturns;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private DataGridViewTextBoxColumn colRentalID;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colDueDate;
        private DataGridViewTextBoxColumn colReturnDate;
        private DataGridViewTextBoxColumn colLateDays;
        private DataGridViewTextBoxColumn colLateFee;
        private DataGridViewTextBoxColumn colDamageFee;
        private DataGridViewTextBoxColumn colTotalCharge;
        private Button btnConnectDB;
    }
}
