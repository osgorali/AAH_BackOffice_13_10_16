namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmTaxVatMapping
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.DGRight = new System.Windows.Forms.DataGridView();
            this.DGLeft = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboSupplierType = new AtiqsControlLibrary.SmartComboBox();
            this.txtVat = new System.Windows.Forms.TextBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtFRange = new System.Windows.Forms.TextBox();
            this.txtTRange = new System.Windows.Forms.TextBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radcontartcor = new System.Windows.Forms.RadioButton();
            this.chkSelect = new System.Windows.Forms.CheckBox();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.txtSerachNew = new System.Windows.Forms.TextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGLeft)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(491, 9);
            this.frmLabel.Size = new System.Drawing.Size(220, 33);
            this.frmLabel.Text = "Supplier Mapping";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.txtSerachNew);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.chkSelect);
            this.pnlMain.Controls.Add(this.radcontartcor);
            this.pnlMain.Controls.Add(this.radPhramacy);
            this.pnlMain.Controls.Add(this.radInventory);
            this.pnlMain.Controls.Add(this.smartLabel5);
            this.pnlMain.Controls.Add(this.txtTax);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.smartLabel3);
            this.pnlMain.Controls.Add(this.txtTRange);
            this.pnlMain.Controls.Add(this.txtFRange);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.txtVat);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.DGRight);
            this.pnlMain.Controls.Add(this.DGLeft);
            this.pnlMain.Controls.Add(this.textBox1);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.cboSupplierType);
            this.pnlMain.Size = new System.Drawing.Size(1198, 672);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1201, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(176, 595);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(976, 591);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(396, 595);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(862, 591);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1090, 591);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(282, 595);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 640);
            this.groupBox1.Size = new System.Drawing.Size(1201, 25);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAdd.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(479, 460);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(53, 31);
            this.btnAdd.TabIndex = 171;
            this.btnAdd.Text = ">>";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // DGRight
            // 
            this.DGRight.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.DGRight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGRight.Location = new System.Drawing.Point(539, 297);
            this.DGRight.Name = "DGRight";
            this.DGRight.Size = new System.Drawing.Size(654, 366);
            this.DGRight.TabIndex = 170;
            this.DGRight.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGRight_CellContentClick);
            // 
            // DGLeft
            // 
            this.DGLeft.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.DGLeft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGLeft.Location = new System.Drawing.Point(17, 311);
            this.DGLeft.Name = "DGLeft";
            this.DGLeft.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGLeft.Size = new System.Drawing.Size(456, 352);
            this.DGLeft.TabIndex = 169;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(17, 278);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(456, 27);
            this.textBox1.TabIndex = 168;
            this.textBox1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyUp);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(286, 154);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(103, 14);
            this.smartLabel1.TabIndex = 167;
            this.smartLabel1.Text = "Supplier Type:";
            // 
            // cboSupplierType
            // 
            this.cboSupplierType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplierType.Font = new System.Drawing.Font("ArialMJ", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplierType.ForeColor = System.Drawing.Color.Blue;
            this.cboSupplierType.FormattingEnabled = true;
            this.cboSupplierType.Location = new System.Drawing.Point(402, 150);
            this.cboSupplierType.Name = "cboSupplierType";
            this.cboSupplierType.Size = new System.Drawing.Size(401, 26);
            this.cboSupplierType.TabIndex = 166;
            this.cboSupplierType.SelectedIndexChanged += new System.EventHandler(this.cboSupplierType_SelectedIndexChanged);
            // 
            // txtVat
            // 
            this.txtVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVat.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVat.Location = new System.Drawing.Point(402, 179);
            this.txtVat.Name = "txtVat";
            this.txtVat.Size = new System.Drawing.Size(118, 27);
            this.txtVat.TabIndex = 172;
            this.txtVat.Text = "0";
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(355, 184);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(34, 14);
            this.smartLabel2.TabIndex = 173;
            this.smartLabel2.Text = "Vat:";
            // 
            // txtFRange
            // 
            this.txtFRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFRange.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFRange.Location = new System.Drawing.Point(17, 171);
            this.txtFRange.Name = "txtFRange";
            this.txtFRange.ReadOnly = true;
            this.txtFRange.Size = new System.Drawing.Size(172, 27);
            this.txtFRange.TabIndex = 174;
            this.txtFRange.Text = "0";
            this.txtFRange.Visible = false;
            // 
            // txtTRange
            // 
            this.txtTRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTRange.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTRange.Location = new System.Drawing.Point(860, 154);
            this.txtTRange.Name = "txtTRange";
            this.txtTRange.ReadOnly = true;
            this.txtTRange.Size = new System.Drawing.Size(186, 27);
            this.txtTRange.TabIndex = 175;
            this.txtTRange.Text = "0";
            this.txtTRange.Visible = false;
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(834, 158);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(20, 14);
            this.smartLabel3.TabIndex = 176;
            this.smartLabel3.Text = "to";
            this.smartLabel3.Visible = false;
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(29, 154);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(53, 14);
            this.smartLabel4.TabIndex = 177;
            this.smartLabel4.Text = "Range:";
            this.smartLabel4.Visible = false;
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(29, 201);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(36, 14);
            this.smartLabel5.TabIndex = 179;
            this.smartLabel5.Text = "Tax:";
            this.smartLabel5.Visible = false;
            // 
            // txtTax
            // 
            this.txtTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTax.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTax.Location = new System.Drawing.Point(402, 209);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(119, 27);
            this.txtTax.TabIndex = 178;
            this.txtTax.Text = "0";
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.Location = new System.Drawing.Point(21, 246);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 180;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.CheckedChanged += new System.EventHandler(this.radInventory_CheckedChanged);
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.Location = new System.Drawing.Point(150, 246);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 181;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            this.radPhramacy.CheckedChanged += new System.EventHandler(this.radPhramacy_CheckedChanged);
            // 
            // radcontartcor
            // 
            this.radcontartcor.AutoSize = true;
            this.radcontartcor.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radcontartcor.Location = new System.Drawing.Point(317, 246);
            this.radcontartcor.Name = "radcontartcor";
            this.radcontartcor.Size = new System.Drawing.Size(92, 18);
            this.radcontartcor.TabIndex = 182;
            this.radcontartcor.Text = "Contractor";
            this.radcontartcor.UseVisualStyleBackColor = true;
            this.radcontartcor.CheckedChanged += new System.EventHandler(this.radcontartcor_CheckedChanged);
            // 
            // chkSelect
            // 
            this.chkSelect.AutoSize = true;
            this.chkSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkSelect.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelect.Location = new System.Drawing.Point(485, 645);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.Size = new System.Drawing.Size(40, 18);
            this.chkSelect.TabIndex = 183;
            this.chkSelect.Text = "All";
            this.chkSelect.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.chkSelect.UseVisualStyleBackColor = true;
            this.chkSelect.CheckedChanged += new System.EventHandler(this.chkSelect_CheckedChanged);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(356, 214);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(36, 14);
            this.smartLabel6.TabIndex = 185;
            this.smartLabel6.Text = "Tax:";
            // 
            // txtSerachNew
            // 
            this.txtSerachNew.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSerachNew.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerachNew.Location = new System.Drawing.Point(539, 267);
            this.txtSerachNew.Name = "txtSerachNew";
            this.txtSerachNew.Size = new System.Drawing.Size(456, 27);
            this.txtSerachNew.TabIndex = 186;
            this.txtSerachNew.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSerachNew_KeyUp);
            // 
            // frmTaxVatMapping
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1201, 665);
            this.isEnterTabAllow = true;
            this.Name = "frmTaxVatMapping";
            this.Load += new System.EventHandler(this.frmTaxVatMapping_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGLeft)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView DGRight;
        private System.Windows.Forms.DataGridView DGLeft;
        private System.Windows.Forms.TextBox textBox1;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboSupplierType;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private System.Windows.Forms.TextBox txtVat;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private System.Windows.Forms.TextBox txtTRange;
        private System.Windows.Forms.TextBox txtFRange;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.RadioButton radcontartcor;
        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;
        private System.Windows.Forms.CheckBox chkSelect;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private System.Windows.Forms.TextBox txtSerachNew;
    }
}
