namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmPoReceiptforBill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPoReceiptforBill));
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.dteBillDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.frmpoSerach = new System.Windows.Forms.Button();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtPoNo = new System.Windows.Forms.TextBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.DG = new System.Windows.Forms.DataGridView();
            this.btnSerach = new System.Windows.Forms.Button();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(384, 9);
            this.frmLabel.Size = new System.Drawing.Size(140, 33);
            this.frmLabel.Text = "Po Receipt";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.smartLabel5);
            this.pnlMain.Controls.Add(this.txtSupplierCode);
            this.pnlMain.Controls.Add(this.btnSerach);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Controls.Add(this.radPhramacy);
            this.pnlMain.Controls.Add(this.radInventory);
            this.pnlMain.Controls.Add(this.dteBillDate);
            this.pnlMain.Controls.Add(this.smartLabel7);
            this.pnlMain.Controls.Add(this.frmpoSerach);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.txtSupplierName);
            this.pnlMain.Controls.Add(this.txtPoNo);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Size = new System.Drawing.Size(953, 657);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(956, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(495, 575);
            this.btnEdit.Size = new System.Drawing.Size(119, 39);
            this.btnEdit.Text = "Details";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(731, 576);
            this.btnSave.TabIndex = 5;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(129, 576);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(618, 576);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(845, 576);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(240, 576);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 621);
            this.groupBox1.Size = new System.Drawing.Size(956, 25);
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.ForeColor = System.Drawing.Color.Blue;
            this.radPhramacy.Location = new System.Drawing.Point(722, 192);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 322;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.ForeColor = System.Drawing.Color.Blue;
            this.radInventory.Location = new System.Drawing.Point(593, 192);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 320;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            // 
            // dteBillDate
            // 
            this.dteBillDate.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteBillDate.Location = new System.Drawing.Point(141, 219);
            this.dteBillDate.Name = "dteBillDate";
            this.dteBillDate.Size = new System.Drawing.Size(117, 23);
            this.dteBillDate.TabIndex = 2;
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel7.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(6, 222);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(127, 16);
            this.smartLabel7.TabIndex = 319;
            this.smartLabel7.Text = "Po Receipt Date:";
            // 
            // frmpoSerach
            // 
            this.frmpoSerach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.frmpoSerach.Image = ((System.Drawing.Image)(resources.GetObject("frmpoSerach.Image")));
            this.frmpoSerach.Location = new System.Drawing.Point(454, 188);
            this.frmpoSerach.Name = "frmpoSerach";
            this.frmpoSerach.Size = new System.Drawing.Size(41, 25);
            this.frmpoSerach.TabIndex = 318;
            this.frmpoSerach.UseVisualStyleBackColor = false;
            this.frmpoSerach.Click += new System.EventHandler(this.frmpoSerach_Click);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel6.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(81, 188);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(56, 16);
            this.smartLabel6.TabIndex = 317;
            this.smartLabel6.Text = "PO No:";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(141, 162);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(749, 21);
            this.txtSupplierName.TabIndex = 0;
            // 
            // txtPoNo
            // 
            this.txtPoNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtPoNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPoNo.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPoNo.Location = new System.Drawing.Point(141, 189);
            this.txtPoNo.Name = "txtPoNo";
            this.txtPoNo.Size = new System.Drawing.Size(311, 21);
            this.txtPoNo.TabIndex = 1;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(19, 163);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(118, 16);
            this.smartLabel2.TabIndex = 314;
            this.smartLabel2.Text = "Supplier Name:";
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(59, 627);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(76, 16);
            this.smartLabel4.TabIndex = 325;
            this.smartLabel4.Text = "Remarks:";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(141, 623);
            this.txtRemarks.MaxLength = 200;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(737, 23);
            this.txtRemarks.TabIndex = 4;
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(5, 254);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(934, 363);
            this.DG.TabIndex = 3;
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // btnSerach
            // 
            this.btnSerach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSerach.Image = ((System.Drawing.Image)(resources.GetObject("btnSerach.Image")));
            this.btnSerach.Location = new System.Drawing.Point(892, 160);
            this.btnSerach.Name = "btnSerach";
            this.btnSerach.Size = new System.Drawing.Size(37, 23);
            this.btnSerach.TabIndex = 326;
            this.btnSerach.UseVisualStyleBackColor = false;
            this.btnSerach.Click += new System.EventHandler(this.btnSerach_Click);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel5.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(296, 224);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(109, 16);
            this.smartLabel5.TabIndex = 328;
            this.smartLabel5.Text = "Suppler Code:";
            this.smartLabel5.Visible = false;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(416, 226);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(180, 21);
            this.txtSupplierCode.TabIndex = 327;
            this.txtSupplierCode.Visible = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Blue;
            this.btnAdd.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Yellow;
            this.btnAdd.Location = new System.Drawing.Point(882, 222);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(55, 30);
            this.btnAdd.TabIndex = 329;
            this.btnAdd.Text = ">>";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmPoReceiptforBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(956, 646);
            this.isEnterTabAllow = true;
            this.Name = "frmPoReceiptforBill";
            this.Load += new System.EventHandler(this.frmPoReceiptforBill_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;
        private System.Windows.Forms.DateTimePicker dteBillDate;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private System.Windows.Forms.Button frmpoSerach;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtPoNo;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.Button btnSerach;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.Button btnAdd;
    }
}
