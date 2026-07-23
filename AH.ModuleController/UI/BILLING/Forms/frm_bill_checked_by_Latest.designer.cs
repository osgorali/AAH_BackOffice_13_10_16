namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frm_bill_checked_by_Latest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_bill_checked_by_Latest));
            this.DG = new System.Windows.Forms.DataGridView();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dteInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtHisaberKath = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnShow = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtSupplierNameBangla = new System.Windows.Forms.TextBox();
            this.cachedrptIncomeExpense1 = new AH.ModuleController.UI.ACCMS.Reports.ReportUI.CachedrptIncomeExpense();
            this.txtdebitVoucherNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btndrNo = new System.Windows.Forms.Button();
            this.txtstatus = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBillPayNo = new System.Windows.Forms.TextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(513, 9);
            this.frmLabel.Size = new System.Drawing.Size(147, 33);
            this.frmLabel.Text = "Bill Process";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.label9);
            this.pnlMain.Controls.Add(this.txtBillPayNo);
            this.pnlMain.Controls.Add(this.btndrNo);
            this.pnlMain.Controls.Add(this.label8);
            this.pnlMain.Controls.Add(this.txtdebitVoucherNo);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.label6);
            this.pnlMain.Controls.Add(this.txtHisaberKath);
            this.pnlMain.Controls.Add(this.label5);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.dteInvoiceDate);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.txtSupplierCode);
            this.pnlMain.Controls.Add(this.txtSupplierName);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Size = new System.Drawing.Size(1248, 677);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.txtstatus);
            this.pnlTop.Controls.Add(this.txtSupplierNameBangla);
            this.pnlTop.Controls.Add(this.textBox1);
            this.pnlTop.Size = new System.Drawing.Size(1252, 58);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.textBox1, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtSupplierNameBangla, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtstatus, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(1021, 597);
            this.btnEdit.Text = "Save";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(595, 596);
            this.btnSave.Size = new System.Drawing.Size(111, 39);
            this.btnSave.Text = "List";
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(898, 597);
            this.btnDelete.Size = new System.Drawing.Size(117, 39);
            this.btnDelete.Text = "Cancel";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(738, 596);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1135, 597);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(404, 596);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 641);
            this.groupBox1.Size = new System.Drawing.Size(1252, 25);
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(11, 217);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(1228, 366);
            this.DG.TabIndex = 296;
            this.DG.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellEndEdit);
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(737, 156);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.ReadOnly = true;
            this.txtSupplierName.Size = new System.Drawing.Size(450, 27);
            this.txtSupplierName.TabIndex = 297;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(737, 186);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.ReadOnly = true;
            this.txtSupplierCode.Size = new System.Drawing.Size(152, 27);
            this.txtSupplierCode.TabIndex = 299;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(597, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 18);
            this.label1.TabIndex = 300;
            this.label1.Text = "Supplier Code:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(591, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 18);
            this.label3.TabIndex = 301;
            this.label3.Text = "Supplier Name:";
            // 
            // dteInvoiceDate
            // 
            this.dteInvoiceDate.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteInvoiceDate.Location = new System.Drawing.Point(139, 156);
            this.dteInvoiceDate.Name = "dteInvoiceDate";
            this.dteInvoiceDate.Size = new System.Drawing.Size(147, 27);
            this.dteInvoiceDate.TabIndex = 302;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(154, 623);
            this.txtRemarks.MaxLength = 200;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(1085, 26);
            this.txtRemarks.TabIndex = 303;
            this.txtRemarks.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRemarks_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 18);
            this.label4.TabIndex = 304;
            this.label4.Text = "Invoice Date:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(52, 612);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 38);
            this.label5.TabIndex = 305;
            this.label5.Text = "বিবরনঃ";
            // 
            // txtHisaberKath
            // 
            this.txtHisaberKath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHisaberKath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHisaberKath.Location = new System.Drawing.Point(154, 589);
            this.txtHisaberKath.MaxLength = 200;
            this.txtHisaberKath.Name = "txtHisaberKath";
            this.txtHisaberKath.Size = new System.Drawing.Size(1085, 26);
            this.txtHisaberKath.TabIndex = 306;
            this.txtHisaberKath.Text = "মেডিসিন ক্রয়";
            this.txtHisaberKath.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHisaberKath_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(11, 586);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 32);
            this.label6.TabIndex = 307;
            this.label6.Text = "হিসাবের খাত:";
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnShow.Image = ((System.Drawing.Image)(resources.GetObject("btnShow.Image")));
            this.btnShow.Location = new System.Drawing.Point(1190, 154);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(43, 27);
            this.btnShow.TabIndex = 166;
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Visible = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(18, 22);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 15;
            this.textBox1.Visible = false;
            // 
            // txtSupplierNameBangla
            // 
            this.txtSupplierNameBangla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierNameBangla.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierNameBangla.Location = new System.Drawing.Point(979, 18);
            this.txtSupplierNameBangla.Name = "txtSupplierNameBangla";
            this.txtSupplierNameBangla.Size = new System.Drawing.Size(194, 27);
            this.txtSupplierNameBangla.TabIndex = 298;
            this.txtSupplierNameBangla.Visible = false;
            // 
            // txtdebitVoucherNo
            // 
            this.txtdebitVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdebitVoucherNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdebitVoucherNo.Location = new System.Drawing.Point(1041, 184);
            this.txtdebitVoucherNo.Name = "txtdebitVoucherNo";
            this.txtdebitVoucherNo.Size = new System.Drawing.Size(146, 27);
            this.txtdebitVoucherNo.TabIndex = 308;
            this.txtdebitVoucherNo.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(971, 188);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 18);
            this.label8.TabIndex = 309;
            this.label8.Text = "Dr No:";
            this.label8.Visible = false;
            // 
            // btndrNo
            // 
            this.btndrNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btndrNo.Location = new System.Drawing.Point(1190, 184);
            this.btndrNo.Name = "btndrNo";
            this.btndrNo.Size = new System.Drawing.Size(43, 26);
            this.btndrNo.TabIndex = 310;
            this.btndrNo.Text = "Find";
            this.btndrNo.UseVisualStyleBackColor = false;
            this.btndrNo.Visible = false;
            this.btndrNo.Click += new System.EventHandler(this.btndrNo_Click);
            // 
            // txtstatus
            // 
            this.txtstatus.Location = new System.Drawing.Point(225, 12);
            this.txtstatus.Name = "txtstatus";
            this.txtstatus.Size = new System.Drawing.Size(100, 20);
            this.txtstatus.TabIndex = 299;
            this.txtstatus.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(295, 162);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(132, 18);
            this.label9.TabIndex = 312;
            this.label9.Text = "Payement No:";
            // 
            // txtBillPayNo
            // 
            this.txtBillPayNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillPayNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillPayNo.Location = new System.Drawing.Point(433, 155);
            this.txtBillPayNo.Name = "txtBillPayNo";
            this.txtBillPayNo.ReadOnly = true;
            this.txtBillPayNo.Size = new System.Drawing.Size(152, 27);
            this.txtBillPayNo.TabIndex = 311;
            // 
            // frm_bill_checked_by_Latest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1252, 666);
            this.isEnterTabAllow = true;
            this.Name = "frm_bill_checked_by_Latest";
            this.Load += new System.EventHandler(this.frmBillProcessApproved_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.DateTimePicker dteInvoiceDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtHisaberKath;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtSupplierNameBangla;
        private System.Windows.Forms.Button btndrNo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtdebitVoucherNo;
        private ACCMS.Reports.ReportUI.CachedrptIncomeExpense cachedrptIncomeExpense1;
        private System.Windows.Forms.TextBox txtstatus;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBillPayNo;
    }
}
