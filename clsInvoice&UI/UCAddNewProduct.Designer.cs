namespace Market_Management_System.clsInvoice_UI
{
    partial class UCAddNewProduct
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
            this.btnAddNewProductItem = new System.Windows.Forms.Button();
            this.btnSearchProduct = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.UpDwProductQuantity = new System.Windows.Forms.NumericUpDown();
            this.UpDwProductUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.UpDwProductQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDwProductUnitPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddNewProductItem
            // 
            this.btnAddNewProductItem.FlatAppearance.BorderSize = 0;
            this.btnAddNewProductItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnAddNewProductItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAddNewProductItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewProductItem.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewProductItem.Location = new System.Drawing.Point(331, 276);
            this.btnAddNewProductItem.Name = "btnAddNewProductItem";
            this.btnAddNewProductItem.Size = new System.Drawing.Size(98, 49);
            this.btnAddNewProductItem.TabIndex = 49;
            this.btnAddNewProductItem.Text = "ADD";
            this.btnAddNewProductItem.UseVisualStyleBackColor = true;
            this.btnAddNewProductItem.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearchProduct
            // 
            this.btnSearchProduct.FlatAppearance.BorderSize = 0;
            this.btnSearchProduct.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnSearchProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSearchProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchProduct.Font = new System.Drawing.Font("Tahoma", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchProduct.Location = new System.Drawing.Point(197, 276);
            this.btnSearchProduct.Name = "btnSearchProduct";
            this.btnSearchProduct.Size = new System.Drawing.Size(98, 49);
            this.btnSearchProduct.TabIndex = 48;
            this.btnSearchProduct.Text = "SEARCH";
            this.btnSearchProduct.UseVisualStyleBackColor = true;
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSaveInvoice_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(134, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(394, 23);
            this.label6.TabIndex = 47;
            this.label6.Text = "Please Enter ID or Product ID For Searching :";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // UpDwProductQuantity
            // 
            this.UpDwProductQuantity.Location = new System.Drawing.Point(331, 231);
            this.UpDwProductQuantity.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.UpDwProductQuantity.Name = "UpDwProductQuantity";
            this.UpDwProductQuantity.Size = new System.Drawing.Size(69, 20);
            this.UpDwProductQuantity.TabIndex = 46;
            this.UpDwProductQuantity.ValueChanged += new System.EventHandler(this.UpDownInvoicePaidAmount_ValueChanged);
            // 
            // UpDwProductUnitPrice
            // 
            this.UpDwProductUnitPrice.Location = new System.Drawing.Point(331, 196);
            this.UpDwProductUnitPrice.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.UpDwProductUnitPrice.Name = "UpDwProductUnitPrice";
            this.UpDwProductUnitPrice.ReadOnly = true;
            this.UpDwProductUnitPrice.Size = new System.Drawing.Size(69, 20);
            this.UpDwProductUnitPrice.TabIndex = 45;
            this.UpDwProductUnitPrice.ValueChanged += new System.EventHandler(this.UpDownInvoiceTotalAmount_ValueChanged);
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(331, 143);
            this.txtProductName.MaxLength = 50;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(147, 20);
            this.txtProductName.TabIndex = 44;
            this.txtProductName.TextChanged += new System.EventHandler(this.txtProductName_TextChanged);
            // 
            // txtProductID
            // 
            this.txtProductID.Location = new System.Drawing.Point(331, 109);
            this.txtProductID.MaxLength = 5;
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.Size = new System.Drawing.Size(60, 20);
            this.txtProductID.TabIndex = 43;
            this.txtProductID.TextChanged += new System.EventHandler(this.txtProductID_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(153, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 23);
            this.label5.TabIndex = 42;
            this.label5.Text = "Quantity :";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkOrange;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(153, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 23);
            this.label4.TabIndex = 41;
            this.label4.Text = "Unit Price :";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(153, 149);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 23);
            this.label1.TabIndex = 40;
            this.label1.Text = "Product Name :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(153, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 23);
            this.label3.TabIndex = 39;
            this.label3.Text = "Product ID :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(213, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 28);
            this.label2.TabIndex = 38;
            this.label2.Text = "Add Product Item";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // UCAddNewProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.Controls.Add(this.btnAddNewProductItem);
            this.Controls.Add(this.btnSearchProduct);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.UpDwProductQuantity);
            this.Controls.Add(this.UpDwProductUnitPrice);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.txtProductID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "UCAddNewProduct";
            this.Size = new System.Drawing.Size(675, 339);
            this.Load += new System.EventHandler(this.UCAddNewProduct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.UpDwProductQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDwProductUnitPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddNewProductItem;
        private System.Windows.Forms.Button btnSearchProduct;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown UpDwProductQuantity;
        private System.Windows.Forms.NumericUpDown UpDwProductUnitPrice;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}
