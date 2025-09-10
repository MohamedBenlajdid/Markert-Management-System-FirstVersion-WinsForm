namespace Market_Management_System.clsInvoice_UI
{
    partial class UCInvoiceUI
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDeleteInvoice = new System.Windows.Forms.Button();
            this.btnFindInvoice = new System.Windows.Forms.Button();
            this.btnNewInvoice = new System.Windows.Forms.Button();
            this.lblInvoiceID = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnResetInvoice = new System.Windows.Forms.Button();
            this.btnSaveInvoice = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvInvoiceItems = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UpDownInvoiceBalance = new System.Windows.Forms.NumericUpDown();
            this.UpDownInvoicePaidAmount = new System.Windows.Forms.NumericUpDown();
            this.UpDownInvoiceTotalAmount = new System.Windows.Forms.NumericUpDown();
            this.dateInvoice = new System.Windows.Forms.DateTimePicker();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.txtEmployeeID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoiceBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoicePaidAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoiceTotalAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDeleteInvoice
            // 
            this.btnDeleteInvoice.FlatAppearance.BorderSize = 0;
            this.btnDeleteInvoice.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnDeleteInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDeleteInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteInvoice.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteInvoice.Location = new System.Drawing.Point(45, 454);
            this.btnDeleteInvoice.Name = "btnDeleteInvoice";
            this.btnDeleteInvoice.Size = new System.Drawing.Size(242, 49);
            this.btnDeleteInvoice.TabIndex = 77;
            this.btnDeleteInvoice.Text = "DELETE THIS INVOICE";
            this.btnDeleteInvoice.UseVisualStyleBackColor = true;
            this.btnDeleteInvoice.Click += new System.EventHandler(this.btnDeleteInvoice_Click);
            // 
            // btnFindInvoice
            // 
            this.btnFindInvoice.FlatAppearance.BorderSize = 0;
            this.btnFindInvoice.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnFindInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnFindInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindInvoice.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindInvoice.Location = new System.Drawing.Point(176, 399);
            this.btnFindInvoice.Name = "btnFindInvoice";
            this.btnFindInvoice.Size = new System.Drawing.Size(78, 49);
            this.btnFindInvoice.TabIndex = 76;
            this.btnFindInvoice.Text = "FIND";
            this.btnFindInvoice.UseVisualStyleBackColor = true;
            this.btnFindInvoice.Click += new System.EventHandler(this.btnFindInvoice_Click);
            // 
            // btnNewInvoice
            // 
            this.btnNewInvoice.FlatAppearance.BorderSize = 0;
            this.btnNewInvoice.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnNewInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnNewInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewInvoice.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewInvoice.Location = new System.Drawing.Point(69, 399);
            this.btnNewInvoice.Name = "btnNewInvoice";
            this.btnNewInvoice.Size = new System.Drawing.Size(78, 49);
            this.btnNewInvoice.TabIndex = 75;
            this.btnNewInvoice.Text = "NEW";
            this.btnNewInvoice.UseVisualStyleBackColor = true;
            this.btnNewInvoice.Click += new System.EventHandler(this.btnNewInvoice_Click);
            // 
            // lblInvoiceID
            // 
            this.lblInvoiceID.AutoSize = true;
            this.lblInvoiceID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoiceID.Location = new System.Drawing.Point(96, 19);
            this.lblInvoiceID.Name = "lblInvoiceID";
            this.lblInvoiceID.Size = new System.Drawing.Size(20, 23);
            this.lblInvoiceID.TabIndex = 74;
            this.lblInvoiceID.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(41, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 23);
            this.label9.TabIndex = 73;
            this.label9.Text = "ID  :";
            // 
            // btnResetInvoice
            // 
            this.btnResetInvoice.FlatAppearance.BorderSize = 0;
            this.btnResetInvoice.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnResetInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnResetInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetInvoice.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetInvoice.Location = new System.Drawing.Point(176, 338);
            this.btnResetInvoice.Name = "btnResetInvoice";
            this.btnResetInvoice.Size = new System.Drawing.Size(89, 49);
            this.btnResetInvoice.TabIndex = 72;
            this.btnResetInvoice.Text = "RESET";
            this.btnResetInvoice.UseVisualStyleBackColor = true;
            this.btnResetInvoice.Click += new System.EventHandler(this.btnResetInvoice_Click);
            // 
            // btnSaveInvoice
            // 
            this.btnSaveInvoice.FlatAppearance.BorderSize = 0;
            this.btnSaveInvoice.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnSaveInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveInvoice.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveInvoice.Location = new System.Drawing.Point(69, 338);
            this.btnSaveInvoice.Name = "btnSaveInvoice";
            this.btnSaveInvoice.Size = new System.Drawing.Size(78, 49);
            this.btnSaveInvoice.TabIndex = 71;
            this.btnSaveInvoice.Text = "SAVE";
            this.btnSaveInvoice.UseVisualStyleBackColor = true;
            this.btnSaveInvoice.Click += new System.EventHandler(this.btnSaveInvoice_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveItem.Location = new System.Drawing.Point(505, 454);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(104, 49);
            this.btnRemoveItem.TabIndex = 70;
            this.btnRemoveItem.Text = "REMOVE";
            this.btnRemoveItem.UseVisualStyleBackColor = true;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnAddItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.Location = new System.Drawing.Point(421, 454);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(78, 49);
            this.btnAddItem.TabIndex = 69;
            this.btnAddItem.Text = "ADD";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // dgvInvoiceItems
            // 
            this.dgvInvoiceItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoiceItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.ProductName,
            this.Price,
            this.Quantity});
            this.dgvInvoiceItems.Location = new System.Drawing.Point(377, 120);
            this.dgvInvoiceItems.Name = "dgvInvoiceItems";
            this.dgvInvoiceItems.Size = new System.Drawing.Size(293, 328);
            this.dgvInvoiceItems.TabIndex = 68;
            // 
            // ID
            // 
            this.ID.FillWeight = 50F;
            this.ID.HeaderText = "ID";
            this.ID.MaxInputLength = 5;
            this.ID.Name = "ID";
            this.ID.Width = 50;
            // 
            // ProductName
            // 
            this.ProductName.HeaderText = "Product Name";
            this.ProductName.MaxInputLength = 100;
            this.ProductName.Name = "ProductName";
            // 
            // Price
            // 
            this.Price.FillWeight = 50F;
            this.Price.HeaderText = "Price";
            this.Price.MaxInputLength = 100;
            this.Price.Name = "Price";
            this.Price.Width = 50;
            // 
            // Quantity
            // 
            this.Quantity.FillWeight = 50F;
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.MaxInputLength = 100;
            this.Quantity.Name = "Quantity";
            this.Quantity.Width = 50;
            // 
            // UpDownInvoiceBalance
            // 
            this.UpDownInvoiceBalance.Location = new System.Drawing.Point(176, 280);
            this.UpDownInvoiceBalance.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.UpDownInvoiceBalance.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.UpDownInvoiceBalance.Name = "UpDownInvoiceBalance";
            this.UpDownInvoiceBalance.ReadOnly = true;
            this.UpDownInvoiceBalance.Size = new System.Drawing.Size(69, 20);
            this.UpDownInvoiceBalance.TabIndex = 67;
            // 
            // UpDownInvoicePaidAmount
            // 
            this.UpDownInvoicePaidAmount.Location = new System.Drawing.Point(176, 234);
            this.UpDownInvoicePaidAmount.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.UpDownInvoicePaidAmount.Name = "UpDownInvoicePaidAmount";
            this.UpDownInvoicePaidAmount.Size = new System.Drawing.Size(69, 20);
            this.UpDownInvoicePaidAmount.TabIndex = 66;
            // 
            // UpDownInvoiceTotalAmount
            // 
            this.UpDownInvoiceTotalAmount.Location = new System.Drawing.Point(176, 199);
            this.UpDownInvoiceTotalAmount.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.UpDownInvoiceTotalAmount.Name = "UpDownInvoiceTotalAmount";
            this.UpDownInvoiceTotalAmount.Size = new System.Drawing.Size(69, 20);
            this.UpDownInvoiceTotalAmount.TabIndex = 65;
            // 
            // dateInvoice
            // 
            this.dateInvoice.Location = new System.Drawing.Point(153, 157);
            this.dateInvoice.Name = "dateInvoice";
            this.dateInvoice.Size = new System.Drawing.Size(189, 20);
            this.dateInvoice.TabIndex = 64;
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Location = new System.Drawing.Point(155, 120);
            this.txtCustomerID.MaxLength = 5;
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(61, 20);
            this.txtCustomerID.TabIndex = 63;
            // 
            // txtEmployeeID
            // 
            this.txtEmployeeID.Location = new System.Drawing.Point(155, 86);
            this.txtEmployeeID.MaxLength = 5;
            this.txtEmployeeID.Name = "txtEmployeeID";
            this.txtEmployeeID.Size = new System.Drawing.Size(61, 20);
            this.txtEmployeeID.TabIndex = 62;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(461, 83);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 23);
            this.label8.TabIndex = 61;
            this.label8.Text = "Items  :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(19, 280);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(130, 23);
            this.label7.TabIndex = 60;
            this.label7.Text = "Balance        :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(19, 234);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 23);
            this.label6.TabIndex = 59;
            this.label6.Text = "Paid Amount  :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(19, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 23);
            this.label5.TabIndex = 58;
            this.label5.Text = "Total Amount  :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(19, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 23);
            this.label4.TabIndex = 57;
            this.label4.Text = "Date            :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(19, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 23);
            this.label3.TabIndex = 56;
            this.label3.Text = "Employee ID :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 23);
            this.label1.TabIndex = 55;
            this.label1.Text = "Customer ID :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(267, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 28);
            this.label2.TabIndex = 54;
            this.label2.Text = "Invoice";
            // 
            // UCInvoiceUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.Controls.Add(this.btnDeleteInvoice);
            this.Controls.Add(this.btnFindInvoice);
            this.Controls.Add(this.btnNewInvoice);
            this.Controls.Add(this.lblInvoiceID);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnResetInvoice);
            this.Controls.Add(this.btnSaveInvoice);
            this.Controls.Add(this.btnRemoveItem);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.dgvInvoiceItems);
            this.Controls.Add(this.UpDownInvoiceBalance);
            this.Controls.Add(this.UpDownInvoicePaidAmount);
            this.Controls.Add(this.UpDownInvoiceTotalAmount);
            this.Controls.Add(this.dateInvoice);
            this.Controls.Add(this.txtCustomerID);
            this.Controls.Add(this.txtEmployeeID);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "UCInvoiceUI";
            this.Size = new System.Drawing.Size(675, 505);
            this.Load += new System.EventHandler(this.UCInvoiceUI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoiceBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoicePaidAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownInvoiceTotalAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDeleteInvoice;
        private System.Windows.Forms.Button btnFindInvoice;
        private System.Windows.Forms.Button btnNewInvoice;
        private System.Windows.Forms.Label lblInvoiceID;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnResetInvoice;
        private System.Windows.Forms.Button btnSaveInvoice;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvInvoiceItems;
        private System.Windows.Forms.NumericUpDown UpDownInvoiceBalance;
        private System.Windows.Forms.NumericUpDown UpDownInvoicePaidAmount;
        private System.Windows.Forms.NumericUpDown UpDownInvoiceTotalAmount;
        private System.Windows.Forms.DateTimePicker dateInvoice;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.TextBox txtEmployeeID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
    }
}
