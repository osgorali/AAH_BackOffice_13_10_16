namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmPoReceipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPoReceipt));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.dteBillDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.frmpoSerach = new System.Windows.Forms.Button();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.btnSerach = new System.Windows.Forms.Button();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.txtPoNo = new System.Windows.Forms.TextBox();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dteReceiptDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.DG = new System.Windows.Forms.DataGridView();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.smartLabel8 = new AtiqsControlLibrary.SmartLabel();
            this.txtGrnNo = new System.Windows.Forms.TextBox();
            this.btnGrnWiseAdd = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(639, 9);
            this.frmLabel.Size = new System.Drawing.Size(144, 33);
            this.frmLabel.Text = "Bill Receipt";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Size = new System.Drawing.Size(1414, 714);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1418, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(882, 631);
            this.btnEdit.Size = new System.Drawing.Size(188, 39);
            this.btnEdit.Text = "Bill Receipt ";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1187, 632);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(529, 628);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(1074, 632);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1301, 632);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(663, 633);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 675);
            this.groupBox1.Size = new System.Drawing.Size(1418, 25);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnGrnWiseAdd);
            this.groupBox2.Controls.Add(this.smartLabel8);
            this.groupBox2.Controls.Add(this.txtGrnNo);
            this.groupBox2.Controls.Add(this.radPhramacy);
            this.groupBox2.Controls.Add(this.radInventory);
            this.groupBox2.Controls.Add(this.dteBillDate);
            this.groupBox2.Controls.Add(this.smartLabel7);
            this.groupBox2.Controls.Add(this.frmpoSerach);
            this.groupBox2.Controls.Add(this.smartLabel6);
            this.groupBox2.Controls.Add(this.btnSerach);
            this.groupBox2.Controls.Add(this.smartLabel5);
            this.groupBox2.Controls.Add(this.txtSupplierName);
            this.groupBox2.Controls.Add(this.txtSupplierCode);
            this.groupBox2.Controls.Add(this.txtPoNo);
            this.groupBox2.Controls.Add(this.txtBillNo);
            this.groupBox2.Controls.Add(this.smartLabel1);
            this.groupBox2.Controls.Add(this.btnAdd);
            this.groupBox2.Controls.Add(this.dteReceiptDate);
            this.groupBox2.Controls.Add(this.smartLabel3);
            this.groupBox2.Controls.Add(this.smartLabel2);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Location = new System.Drawing.Point(23, 150);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1382, 144);
            this.groupBox2.TabIndex = 299;
            this.groupBox2.TabStop = false;
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.ForeColor = System.Drawing.Color.Blue;
            this.radPhramacy.Location = new System.Drawing.Point(1277, 19);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 313;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.ForeColor = System.Drawing.Color.Blue;
            this.radInventory.Location = new System.Drawing.Point(1148, 19);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 312;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            // 
            // dteBillDate
            // 
            this.dteBillDate.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteBillDate.Location = new System.Drawing.Point(560, 37);
            this.dteBillDate.Name = "dteBillDate";
            this.dteBillDate.Size = new System.Drawing.Size(129, 27);
            this.dteBillDate.TabIndex = 2;
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel7.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(481, 40);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(73, 16);
            this.smartLabel7.TabIndex = 311;
            this.smartLabel7.Text = "Bill Date:";
            // 
            // frmpoSerach
            // 
            this.frmpoSerach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.frmpoSerach.Image = ((System.Drawing.Image)(resources.GetObject("frmpoSerach.Image")));
            this.frmpoSerach.Location = new System.Drawing.Point(905, 13);
            this.frmpoSerach.Name = "frmpoSerach";
            this.frmpoSerach.Size = new System.Drawing.Size(41, 25);
            this.frmpoSerach.TabIndex = 310;
            this.frmpoSerach.UseVisualStyleBackColor = false;
            this.frmpoSerach.Visible = false;
            this.frmpoSerach.Click += new System.EventHandler(this.frmpoSerach_Click);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel6.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(63, 16);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(56, 16);
            this.smartLabel6.TabIndex = 309;
            this.smartLabel6.Text = "PO No:";
            // 
            // btnSerach
            // 
            this.btnSerach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSerach.Image = ((System.Drawing.Image)(resources.GetObject("btnSerach.Image")));
            this.btnSerach.Location = new System.Drawing.Point(858, 11);
            this.btnSerach.Name = "btnSerach";
            this.btnSerach.Size = new System.Drawing.Size(41, 27);
            this.btnSerach.TabIndex = 308;
            this.btnSerach.UseVisualStyleBackColor = false;
            this.btnSerach.Visible = false;
            this.btnSerach.Click += new System.EventHandler(this.btnSerach_Click);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel5.Enabled = false;
            this.smartLabel5.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(979, 52);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(109, 16);
            this.smartLabel5.TabIndex = 307;
            this.smartLabel5.Text = "Suppler Code:";
            this.smartLabel5.Visible = false;
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(133, 114);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.ReadOnly = true;
            this.txtSupplierName.Size = new System.Drawing.Size(556, 21);
            this.txtSupplierName.TabIndex = 306;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Enabled = false;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(1091, 50);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(252, 21);
            this.txtSupplierCode.TabIndex = 305;
            this.txtSupplierCode.Visible = false;
            // 
            // txtPoNo
            // 
            this.txtPoNo.BackColor = System.Drawing.Color.White;
            this.txtPoNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPoNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPoNo.ForeColor = System.Drawing.Color.Blue;
            this.txtPoNo.Location = new System.Drawing.Point(133, 16);
            this.txtPoNo.Name = "txtPoNo";
            this.txtPoNo.Size = new System.Drawing.Size(231, 27);
            this.txtPoNo.TabIndex = 0;
            this.txtPoNo.TextChanged += new System.EventHandler(this.txtPoNo_TextChanged);
            // 
            // txtBillNo
            // 
            this.txtBillNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillNo.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillNo.Location = new System.Drawing.Point(134, 83);
            this.txtBillNo.Name = "txtBillNo";
            this.txtBillNo.Size = new System.Drawing.Size(230, 26);
            this.txtBillNo.TabIndex = 1;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(63, 83);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(58, 16);
            this.smartLabel1.TabIndex = 302;
            this.smartLabel1.Text = "Bill No:";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAdd.ForeColor = System.Drawing.Color.Red;
            this.btnAdd.Location = new System.Drawing.Point(696, 112);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 25);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dteReceiptDate
            // 
            this.dteReceiptDate.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteReceiptDate.Location = new System.Drawing.Point(560, 72);
            this.dteReceiptDate.Name = "dteReceiptDate";
            this.dteReceiptDate.Size = new System.Drawing.Size(129, 27);
            this.dteReceiptDate.TabIndex = 3;
            this.dteReceiptDate.ValueChanged += new System.EventHandler(this.dteReceiptDate_ValueChanged);
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(423, 80);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(131, 16);
            this.smartLabel3.TabIndex = 297;
            this.smartLabel3.Text = "Bill Receipt Date:";
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(3, 114);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(118, 16);
            this.smartLabel2.TabIndex = 295;
            this.smartLabel2.Text = "Supplier Name:";
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(23, 323);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(1382, 332);
            this.DG.TabIndex = 300;
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(177, 663);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(76, 16);
            this.smartLabel4.TabIndex = 311;
            this.smartLabel4.Text = "Remarks:";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(259, 661);
            this.txtRemarks.MaxLength = 200;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(860, 23);
            this.txtRemarks.TabIndex = 310;
            // 
            // smartLabel8
            // 
            this.smartLabel8.AutoSize = true;
            this.smartLabel8.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel8.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel8.Location = new System.Drawing.Point(54, 53);
            this.smartLabel8.Name = "smartLabel8";
            this.smartLabel8.Size = new System.Drawing.Size(65, 16);
            this.smartLabel8.TabIndex = 315;
            this.smartLabel8.Text = "GRN No:";
            // 
            // txtGrnNo
            // 
            this.txtGrnNo.BackColor = System.Drawing.Color.White;
            this.txtGrnNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrnNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrnNo.ForeColor = System.Drawing.Color.Blue;
            this.txtGrnNo.Location = new System.Drawing.Point(133, 50);
            this.txtGrnNo.Name = "txtGrnNo";
            this.txtGrnNo.Size = new System.Drawing.Size(231, 27);
            this.txtGrnNo.TabIndex = 314;
            // 
            // btnGrnWiseAdd
            // 
            this.btnGrnWiseAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnGrnWiseAdd.ForeColor = System.Drawing.Color.Red;
            this.btnGrnWiseAdd.Location = new System.Drawing.Point(370, 50);
            this.btnGrnWiseAdd.Name = "btnGrnWiseAdd";
            this.btnGrnWiseAdd.Size = new System.Drawing.Size(85, 25);
            this.btnGrnWiseAdd.TabIndex = 316;
            this.btnGrnWiseAdd.Text = "Add";
            this.btnGrnWiseAdd.UseVisualStyleBackColor = false;
            this.btnGrnWiseAdd.Click += new System.EventHandler(this.btnGrnWiseAdd_Click);
            // 
            // frmPoReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1418, 700);
            this.isEnterTabAllow = true;
            this.Name = "frmPoReceipt";
            this.Load += new System.EventHandler(this.frmPoReceipt_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtBillNo;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dteReceiptDate;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private System.Windows.Forms.DataGridView DG;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.TextBox txtPoNo;
        private System.Windows.Forms.Button btnSerach;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private System.Windows.Forms.Button frmpoSerach;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.DateTimePicker dteBillDate;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;
        private AtiqsControlLibrary.SmartLabel smartLabel8;
        private System.Windows.Forms.TextBox txtGrnNo;
        private System.Windows.Forms.Button btnGrnWiseAdd;

    }
}
