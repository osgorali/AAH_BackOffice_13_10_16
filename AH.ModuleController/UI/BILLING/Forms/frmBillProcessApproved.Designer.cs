namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmBillProcessApproved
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBillProcessApproved));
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
            this.txt_other_remarks = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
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
            this.pnlMain.Controls.Add(this.txt_other_remarks);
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
            this.pnlMain.Size = new System.Drawing.Size(1248, 700);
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
            this.btnEdit.Location = new System.Drawing.Point(1021, 620);
            this.btnEdit.Text = "Save";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(793, 620);
            this.btnSave.Size = new System.Drawing.Size(111, 39);
            this.btnSave.Text = "List";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(293, 619);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(907, 620);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1135, 620);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(404, 619);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 665);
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
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(737, 156);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(450, 27);
            this.txtSupplierName.TabIndex = 297;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(431, 155);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(152, 27);
            this.txtSupplierCode.TabIndex = 299;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(292, 160);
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
            this.txtdebitVoucherNo.Location = new System.Drawing.Point(737, 184);
            this.txtdebitVoucherNo.Name = "txtdebitVoucherNo";
            this.txtdebitVoucherNo.Size = new System.Drawing.Size(450, 27);
            this.txtdebitVoucherNo.TabIndex = 308;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(665, 187);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 18);
            this.label8.TabIndex = 309;
            this.label8.Text = "Dr No:";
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
            // txt_other_remarks
            // 
            this.txt_other_remarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_other_remarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_other_remarks.Location = new System.Drawing.Point(154, 655);
            this.txt_other_remarks.MaxLength = 200;
            this.txt_other_remarks.Name = "txt_other_remarks";
            this.txt_other_remarks.Size = new System.Drawing.Size(1085, 26);
            this.txt_other_remarks.TabIndex = 311;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(4, 658);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 18);
            this.label9.TabIndex = 312;
            this.label9.Text = "Other Remarks:";
            // 
            // frmBillProcessApproved
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1252, 690);
            this.isEnterTabAllow = true;
            this.Name = "frmBillProcessApproved";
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
        private System.Windows.Forms.TextBox txt_other_remarks;
    }
}
