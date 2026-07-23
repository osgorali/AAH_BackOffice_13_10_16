namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmBillReceipt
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
            this.DG = new System.Windows.Forms.DataGridView();
            this.btnShow = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dteTDate = new System.Windows.Forms.DateTimePicker();
            this.dteFdate = new System.Windows.Forms.DateTimePicker();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.grpSup = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNetAmount = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVatPer = new System.Windows.Forms.TextBox();
            this.txttaxPer = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radPharmacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.btnReferesh = new System.Windows.Forms.Button();
            this.btnReceiptList = new System.Windows.Forms.Button();
            this.btnNotReceipt = new System.Windows.Forms.Button();
            this.btnNotReturn = new System.Windows.Forms.Button();
            this.rdoOthers = new System.Windows.Forms.RadioButton();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.grpSup.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(692, 9);
            this.frmLabel.Size = new System.Drawing.Size(288, 33);
            this.frmLabel.Text = "A/C Bill Receipt System";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.grpSup);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.dteTDate);
            this.pnlMain.Controls.Add(this.dteFdate);
            this.pnlMain.Controls.Add(this.lblSearch);
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Size = new System.Drawing.Size(1806, 929);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnNotReturn);
            this.pnlTop.Controls.Add(this.btnNotReceipt);
            this.pnlTop.Controls.Add(this.btnReceiptList);
            this.pnlTop.Controls.Add(this.btnReferesh);
            this.pnlTop.Controls.Add(this.groupBox2);
            this.pnlTop.Size = new System.Drawing.Size(1809, 58);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.groupBox2, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnReferesh, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnReceiptList, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnNotReceipt, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnNotReturn, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(637, 634);
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(524, 634);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(750, 634);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(411, 634);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1402, 634);
            this.btnClose.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(861, 634);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 848);
            this.groupBox1.Size = new System.Drawing.Size(1809, 25);
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(5, 196);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(1796, 728);
            this.DG.TabIndex = 295;
            this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnShow.ForeColor = System.Drawing.Color.Blue;
            this.btnShow.Location = new System.Drawing.Point(1716, 159);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(54, 22);
            this.btnShow.TabIndex = 302;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1509, 159);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 14);
            this.label3.TabIndex = 301;
            this.label3.Text = "To Date:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1281, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 14);
            this.label1.TabIndex = 300;
            this.label1.Text = "From Date:";
            // 
            // dteTDate
            // 
            this.dteTDate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteTDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteTDate.Location = new System.Drawing.Point(1575, 159);
            this.dteTDate.Name = "dteTDate";
            this.dteTDate.Size = new System.Drawing.Size(136, 22);
            this.dteTDate.TabIndex = 299;
            // 
            // dteFdate
            // 
            this.dteFdate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteFdate.Location = new System.Drawing.Point(1364, 159);
            this.dteFdate.Name = "dteFdate";
            this.dteFdate.Size = new System.Drawing.Size(139, 22);
            this.dteFdate.TabIndex = 298;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(11, 168);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(76, 13);
            this.lblSearch.TabIndex = 297;
            this.lblSearch.Text = "Supplier Name";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(138, 163);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(302, 27);
            this.txtSearch.TabIndex = 296;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // grpSup
            // 
            this.grpSup.BackColor = System.Drawing.Color.Silver;
            this.grpSup.Controls.Add(this.btnClear);
            this.grpSup.Controls.Add(this.label8);
            this.grpSup.Controls.Add(this.label6);
            this.grpSup.Controls.Add(this.txtNetAmount);
            this.grpSup.Controls.Add(this.label5);
            this.grpSup.Controls.Add(this.label4);
            this.grpSup.Controls.Add(this.txtVatPer);
            this.grpSup.Controls.Add(this.txttaxPer);
            this.grpSup.Location = new System.Drawing.Point(468, 144);
            this.grpSup.Name = "grpSup";
            this.grpSup.Size = new System.Drawing.Size(793, 42);
            this.grpSup.TabIndex = 303;
            this.grpSup.TabStop = false;
            // 
            // btnClear
            // 
            this.btnClear.ForeColor = System.Drawing.Color.Red;
            this.btnClear.Location = new System.Drawing.Point(723, 13);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(44, 21);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(499, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "NetAmount";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(459, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(13, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "=";
            // 
            // txtNetAmount
            // 
            this.txtNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetAmount.ForeColor = System.Drawing.Color.Red;
            this.txtNetAmount.Location = new System.Drawing.Point(565, 14);
            this.txtNetAmount.Name = "txtNetAmount";
            this.txtNetAmount.Size = new System.Drawing.Size(152, 20);
            this.txtNetAmount.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(313, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Vat(%)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(136, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tax(%)";
            // 
            // txtVatPer
            // 
            this.txtVatPer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVatPer.ForeColor = System.Drawing.Color.Red;
            this.txtVatPer.Location = new System.Drawing.Point(369, 14);
            this.txtVatPer.Name = "txtVatPer";
            this.txtVatPer.Size = new System.Drawing.Size(74, 20);
            this.txtVatPer.TabIndex = 1;
            // 
            // txttaxPer
            // 
            this.txttaxPer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttaxPer.ForeColor = System.Drawing.Color.Red;
            this.txttaxPer.Location = new System.Drawing.Point(181, 14);
            this.txttaxPer.Name = "txttaxPer";
            this.txttaxPer.Size = new System.Drawing.Size(107, 20);
            this.txttaxPer.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.rdoOthers);
            this.groupBox2.Controls.Add(this.radPharmacy);
            this.groupBox2.Controls.Add(this.radInventory);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(358, 46);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            // 
            // radPharmacy
            // 
            this.radPharmacy.AutoSize = true;
            this.radPharmacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPharmacy.Location = new System.Drawing.Point(161, 15);
            this.radPharmacy.Name = "radPharmacy";
            this.radPharmacy.Size = new System.Drawing.Size(91, 18);
            this.radPharmacy.TabIndex = 1;
            this.radPharmacy.Text = "Pharmacy";
            this.radPharmacy.UseVisualStyleBackColor = true;
            this.radPharmacy.CheckedChanged += new System.EventHandler(this.radPharmacy_CheckedChanged);
            this.radPharmacy.Click += new System.EventHandler(this.radPharmacy_Click);
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.Location = new System.Drawing.Point(31, 15);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(90, 18);
            this.radInventory.TabIndex = 0;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.CheckedChanged += new System.EventHandler(this.radInventory_CheckedChanged);
            this.radInventory.Click += new System.EventHandler(this.radInventory_Click);
            // 
            // btnReferesh
            // 
            this.btnReferesh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnReferesh.ForeColor = System.Drawing.Color.Blue;
            this.btnReferesh.Location = new System.Drawing.Point(367, 4);
            this.btnReferesh.Name = "btnReferesh";
            this.btnReferesh.Size = new System.Drawing.Size(78, 42);
            this.btnReferesh.TabIndex = 303;
            this.btnReferesh.Text = "Refresh";
            this.btnReferesh.UseVisualStyleBackColor = false;
            this.btnReferesh.Click += new System.EventHandler(this.btnReferesh_Click);
            // 
            // btnReceiptList
            // 
            this.btnReceiptList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnReceiptList.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReceiptList.ForeColor = System.Drawing.Color.Navy;
            this.btnReceiptList.Location = new System.Drawing.Point(1423, 4);
            this.btnReceiptList.Name = "btnReceiptList";
            this.btnReceiptList.Size = new System.Drawing.Size(92, 37);
            this.btnReceiptList.TabIndex = 304;
            this.btnReceiptList.Text = "Receipt List";
            this.btnReceiptList.UseVisualStyleBackColor = false;
            this.btnReceiptList.Click += new System.EventHandler(this.btnReceiptList_Click);
            // 
            // btnNotReceipt
            // 
            this.btnNotReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnNotReceipt.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotReceipt.ForeColor = System.Drawing.Color.Navy;
            this.btnNotReceipt.Location = new System.Drawing.Point(1516, 4);
            this.btnNotReceipt.Name = "btnNotReceipt";
            this.btnNotReceipt.Size = new System.Drawing.Size(121, 37);
            this.btnNotReceipt.TabIndex = 305;
            this.btnNotReceipt.Text = "Not Receipt List";
            this.btnNotReceipt.UseVisualStyleBackColor = false;
            this.btnNotReceipt.Click += new System.EventHandler(this.btnNotReceipt_Click);
            // 
            // btnNotReturn
            // 
            this.btnNotReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnNotReturn.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotReturn.ForeColor = System.Drawing.Color.Navy;
            this.btnNotReturn.Location = new System.Drawing.Point(1637, 4);
            this.btnNotReturn.Name = "btnNotReturn";
            this.btnNotReturn.Size = new System.Drawing.Size(94, 36);
            this.btnNotReturn.TabIndex = 306;
            this.btnNotReturn.Text = "Return List";
            this.btnNotReturn.UseVisualStyleBackColor = false;
            this.btnNotReturn.Click += new System.EventHandler(this.btnNotReturn_Click);
            // 
            // rdoOthers
            // 
            this.rdoOthers.AutoSize = true;
            this.rdoOthers.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoOthers.Location = new System.Drawing.Point(258, 15);
            this.rdoOthers.Name = "rdoOthers";
            this.rdoOthers.Size = new System.Drawing.Size(70, 18);
            this.rdoOthers.TabIndex = 2;
            this.rdoOthers.Text = "Others";
            this.rdoOthers.UseVisualStyleBackColor = true;
            this.rdoOthers.CheckedChanged += new System.EventHandler(this.rdoOthers_CheckedChanged);
            this.rdoOthers.Click += new System.EventHandler(this.rdoOthers_Click);
            // 
            // frmBillReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScroll = false;
            this.ClientSize = new System.Drawing.Size(1809, 873);
            this.isEnterTabAllow = true;
            this.KeyPreview = false;
            this.Name = "frmBillReceipt";
            this.Opacity = 1D;
            this.Load += new System.EventHandler(this.frmBillReceipt_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.grpSup.ResumeLayout(false);
            this.grpSup.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dteTDate;
        private System.Windows.Forms.DateTimePicker dteFdate;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.GroupBox grpSup;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNetAmount;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtVatPer;
        private System.Windows.Forms.TextBox txttaxPer;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radPharmacy;
        private System.Windows.Forms.RadioButton radInventory;
        private System.Windows.Forms.Button btnReferesh;
        private System.Windows.Forms.Button btnNotReturn;
        private System.Windows.Forms.Button btnNotReceipt;
        private System.Windows.Forms.Button btnReceiptList;
        private System.Windows.Forms.RadioButton rdoOthers;
    }
}
