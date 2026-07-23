namespace AH.ModuleController.UI.BILLING.Reports.ParameterForms
{
    partial class frmBillReport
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdoPaymentStatus = new System.Windows.Forms.RadioButton();
            this.rdo_aging_report = new System.Windows.Forms.RadioButton();
            this.radreturnPha = new System.Windows.Forms.RadioButton();
            this.radForwadedPhar = new System.Windows.Forms.RadioButton();
            this.radBillPharmacy = new System.Windows.Forms.RadioButton();
            this.radForwaded = new System.Windows.Forms.RadioButton();
            this.radBillReceipt = new System.Windows.Forms.RadioButton();
            this.radSupplierDetails = new System.Windows.Forms.RadioButton();
            this.radSupplierDueList = new System.Windows.Forms.RadioButton();
            this.radAll = new System.Windows.Forms.RadioButton();
            this.radreturn = new System.Windows.Forms.RadioButton();
            this.radReceipt = new System.Windows.Forms.RadioButton();
            this.grpSelDate = new System.Windows.Forms.GroupBox();
            this.mskTDate = new System.Windows.Forms.DateTimePicker();
            this.mskFDate = new System.Windows.Forms.DateTimePicker();
            this.lblTdate = new AtiqsControlLibrary.SmartLabel();
            this.lblFDate = new AtiqsControlLibrary.SmartLabel();
            this.chkBangleEng = new System.Windows.Forms.CheckBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.grpSupplierDetails = new System.Windows.Forms.GroupBox();
            this.lblReceivedStatus = new AtiqsControlLibrary.SmartLabel();
            this.cboReceivedStatus = new AtiqsControlLibrary.SmartComboBox();
            this.btnserach = new System.Windows.Forms.Button();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.pnl_Payment = new System.Windows.Forms.Panel();
            this.cboStoreType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpSelDate.SuspendLayout();
            this.grpSupplierDetails.SuspendLayout();
            this.pnl_Payment.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(322, 9);
            this.frmLabel.Size = new System.Drawing.Size(107, 33);
            this.frmLabel.Text = "Reports";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnl_Payment);
            this.pnlMain.Controls.Add(this.textBox2);
            this.pnlMain.Controls.Add(this.grpSupplierDetails);
            this.pnlMain.Controls.Add(this.textBox1);
            this.pnlMain.Controls.Add(this.chkBangleEng);
            this.pnlMain.Controls.Add(this.grpSelDate);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Size = new System.Drawing.Size(764, 598);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(780, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(321, 517);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(208, 517);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(434, 517);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(95, 517);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(656, 517);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(545, 517);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 560);
            this.groupBox1.Size = new System.Drawing.Size(780, 25);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdoPaymentStatus);
            this.groupBox2.Controls.Add(this.rdo_aging_report);
            this.groupBox2.Controls.Add(this.radreturnPha);
            this.groupBox2.Controls.Add(this.radForwadedPhar);
            this.groupBox2.Controls.Add(this.radBillPharmacy);
            this.groupBox2.Controls.Add(this.radForwaded);
            this.groupBox2.Controls.Add(this.radBillReceipt);
            this.groupBox2.Controls.Add(this.radSupplierDetails);
            this.groupBox2.Controls.Add(this.radSupplierDueList);
            this.groupBox2.Controls.Add(this.radAll);
            this.groupBox2.Controls.Add(this.radreturn);
            this.groupBox2.Controls.Add(this.radReceipt);
            this.groupBox2.Location = new System.Drawing.Point(11, 150);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(209, 415);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Selection";
            // 
            // rdoPaymentStatus
            // 
            this.rdoPaymentStatus.AutoSize = true;
            this.rdoPaymentStatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoPaymentStatus.Location = new System.Drawing.Point(24, 315);
            this.rdoPaymentStatus.Name = "rdoPaymentStatus";
            this.rdoPaymentStatus.Size = new System.Drawing.Size(132, 20);
            this.rdoPaymentStatus.TabIndex = 12;
            this.rdoPaymentStatus.Text = "Payment Status";
            this.rdoPaymentStatus.UseVisualStyleBackColor = true;
            this.rdoPaymentStatus.CheckedChanged += new System.EventHandler(this.rdoPaymentStatus_CheckedChanged);
            // 
            // rdo_aging_report
            // 
            this.rdo_aging_report.AutoSize = true;
            this.rdo_aging_report.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_aging_report.Location = new System.Drawing.Point(24, 289);
            this.rdo_aging_report.Name = "rdo_aging_report";
            this.rdo_aging_report.Size = new System.Drawing.Size(118, 20);
            this.rdo_aging_report.TabIndex = 11;
            this.rdo_aging_report.Text = "Ageing Report";
            this.rdo_aging_report.UseVisualStyleBackColor = true;
            // 
            // radreturnPha
            // 
            this.radreturnPha.AutoSize = true;
            this.radreturnPha.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radreturnPha.Location = new System.Drawing.Point(24, 159);
            this.radreturnPha.Name = "radreturnPha";
            this.radreturnPha.Size = new System.Drawing.Size(134, 20);
            this.radreturnPha.TabIndex = 10;
            this.radreturnPha.Text = "A/C Return(Pha)";
            this.radreturnPha.UseVisualStyleBackColor = true;
            // 
            // radForwadedPhar
            // 
            this.radForwadedPhar.AutoSize = true;
            this.radForwadedPhar.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radForwadedPhar.Location = new System.Drawing.Point(24, 263);
            this.radForwadedPhar.Name = "radForwadedPhar";
            this.radForwadedPhar.Size = new System.Drawing.Size(179, 20);
            this.radForwadedPhar.TabIndex = 9;
            this.radForwadedPhar.Text = "Forwaded to A/C(Pha.)";
            this.radForwadedPhar.UseVisualStyleBackColor = true;
            this.radForwadedPhar.CheckedChanged += new System.EventHandler(this.radForwadedPhar_CheckedChanged);
            // 
            // radBillPharmacy
            // 
            this.radBillPharmacy.AutoSize = true;
            this.radBillPharmacy.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radBillPharmacy.Location = new System.Drawing.Point(24, 75);
            this.radBillPharmacy.Name = "radBillPharmacy";
            this.radBillPharmacy.Size = new System.Drawing.Size(166, 20);
            this.radBillPharmacy.TabIndex = 8;
            this.radBillPharmacy.Text = "Bill Receipt Pharmacy";
            this.radBillPharmacy.UseVisualStyleBackColor = true;
            this.radBillPharmacy.CheckedChanged += new System.EventHandler(this.radBillPharmacy_CheckedChanged);
            // 
            // radForwaded
            // 
            this.radForwaded.AutoSize = true;
            this.radForwaded.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radForwaded.Location = new System.Drawing.Point(24, 238);
            this.radForwaded.Name = "radForwaded";
            this.radForwaded.Size = new System.Drawing.Size(175, 20);
            this.radForwaded.TabIndex = 7;
            this.radForwaded.Text = "Forwaded to A/C(Inv.)";
            this.radForwaded.UseVisualStyleBackColor = true;
            this.radForwaded.CheckedChanged += new System.EventHandler(this.radForwaded_CheckedChanged);
            // 
            // radBillReceipt
            // 
            this.radBillReceipt.AutoSize = true;
            this.radBillReceipt.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radBillReceipt.Location = new System.Drawing.Point(24, 51);
            this.radBillReceipt.Name = "radBillReceipt";
            this.radBillReceipt.Size = new System.Drawing.Size(166, 20);
            this.radBillReceipt.TabIndex = 6;
            this.radBillReceipt.Text = "Bill Receipt Inventory";
            this.radBillReceipt.UseVisualStyleBackColor = true;
            this.radBillReceipt.CheckedChanged += new System.EventHandler(this.radBillReceipt_CheckedChanged);
            // 
            // radSupplierDetails
            // 
            this.radSupplierDetails.AutoSize = true;
            this.radSupplierDetails.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radSupplierDetails.Location = new System.Drawing.Point(24, 214);
            this.radSupplierDetails.Name = "radSupplierDetails";
            this.radSupplierDetails.Size = new System.Drawing.Size(127, 20);
            this.radSupplierDetails.TabIndex = 5;
            this.radSupplierDetails.Text = "Supplier Details";
            this.radSupplierDetails.UseVisualStyleBackColor = true;
            this.radSupplierDetails.CheckedChanged += new System.EventHandler(this.radSupplierDetails_CheckedChanged);
            // 
            // radSupplierDueList
            // 
            this.radSupplierDueList.AutoSize = true;
            this.radSupplierDueList.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radSupplierDueList.Location = new System.Drawing.Point(24, 187);
            this.radSupplierDueList.Name = "radSupplierDueList";
            this.radSupplierDueList.Size = new System.Drawing.Size(136, 20);
            this.radSupplierDueList.TabIndex = 4;
            this.radSupplierDueList.Text = "Supplier Due List";
            this.radSupplierDueList.UseVisualStyleBackColor = true;
            this.radSupplierDueList.CheckedChanged += new System.EventHandler(this.radSupplierDueList_CheckedChanged);
            // 
            // radAll
            // 
            this.radAll.AutoSize = true;
            this.radAll.Checked = true;
            this.radAll.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radAll.Location = new System.Drawing.Point(24, 24);
            this.radAll.Name = "radAll";
            this.radAll.Size = new System.Drawing.Size(104, 20);
            this.radAll.TabIndex = 3;
            this.radAll.TabStop = true;
            this.radAll.Text = "Pending Bill ";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // radreturn
            // 
            this.radreturn.AutoSize = true;
            this.radreturn.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radreturn.Location = new System.Drawing.Point(24, 129);
            this.radreturn.Name = "radreturn";
            this.radreturn.Size = new System.Drawing.Size(133, 20);
            this.radreturn.TabIndex = 2;
            this.radreturn.Text = "A/C Return(INV)";
            this.radreturn.UseVisualStyleBackColor = true;
            this.radreturn.CheckedChanged += new System.EventHandler(this.radreturn_CheckedChanged);
            // 
            // radReceipt
            // 
            this.radReceipt.AutoSize = true;
            this.radReceipt.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radReceipt.Location = new System.Drawing.Point(24, 102);
            this.radReceipt.Name = "radReceipt";
            this.radReceipt.Size = new System.Drawing.Size(104, 20);
            this.radReceipt.TabIndex = 0;
            this.radReceipt.Text = "A/C Receipt";
            this.radReceipt.UseVisualStyleBackColor = true;
            this.radReceipt.CheckedChanged += new System.EventHandler(this.radReceipt_CheckedChanged);
            // 
            // grpSelDate
            // 
            this.grpSelDate.Controls.Add(this.mskTDate);
            this.grpSelDate.Controls.Add(this.mskFDate);
            this.grpSelDate.Controls.Add(this.lblTdate);
            this.grpSelDate.Controls.Add(this.lblFDate);
            this.grpSelDate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSelDate.Location = new System.Drawing.Point(327, 353);
            this.grpSelDate.Name = "grpSelDate";
            this.grpSelDate.Size = new System.Drawing.Size(409, 111);
            this.grpSelDate.TabIndex = 25;
            this.grpSelDate.TabStop = false;
            this.grpSelDate.Text = "Date";
            // 
            // mskTDate
            // 
            this.mskTDate.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskTDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.mskTDate.Location = new System.Drawing.Point(152, 65);
            this.mskTDate.Name = "mskTDate";
            this.mskTDate.Size = new System.Drawing.Size(200, 23);
            this.mskTDate.TabIndex = 30;
            // 
            // mskFDate
            // 
            this.mskFDate.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskFDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.mskFDate.Location = new System.Drawing.Point(152, 28);
            this.mskFDate.Name = "mskFDate";
            this.mskFDate.Size = new System.Drawing.Size(200, 23);
            this.mskFDate.TabIndex = 29;
            // 
            // lblTdate
            // 
            this.lblTdate.AutoSize = true;
            this.lblTdate.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTdate.Location = new System.Drawing.Point(85, 69);
            this.lblTdate.Name = "lblTdate";
            this.lblTdate.Size = new System.Drawing.Size(61, 13);
            this.lblTdate.TabIndex = 28;
            this.lblTdate.Text = "To Date:";
            // 
            // lblFDate
            // 
            this.lblFDate.AutoSize = true;
            this.lblFDate.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFDate.Location = new System.Drawing.Point(67, 32);
            this.lblFDate.Name = "lblFDate";
            this.lblFDate.Size = new System.Drawing.Size(79, 13);
            this.lblFDate.TabIndex = 27;
            this.lblFDate.Text = "From Date:";
            // 
            // chkBangleEng
            // 
            this.chkBangleEng.AutoSize = true;
            this.chkBangleEng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkBangleEng.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBangleEng.ForeColor = System.Drawing.Color.Blue;
            this.chkBangleEng.Location = new System.Drawing.Point(248, 340);
            this.chkBangleEng.Name = "chkBangleEng";
            this.chkBangleEng.Size = new System.Drawing.Size(67, 20);
            this.chkBangleEng.TabIndex = 26;
            this.chkBangleEng.Text = "Bangla";
            this.chkBangleEng.UseVisualStyleBackColor = true;
            this.chkBangleEng.Visible = false;
            this.chkBangleEng.CheckedChanged += new System.EventHandler(this.chkBangleEng_CheckedChanged);
            this.chkBangleEng.Click += new System.EventHandler(this.chkBangleEng_Click);
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(11, 571);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(741, 22);
            this.textBox1.TabIndex = 27;
            this.textBox1.Text = "আসগর আলী হাসপাতাল লি: এর বকেয়া বিলের টাকা বি.ই.এফ.এন –এর মাধ্যমে পরিশোধের জন্য প্" +
    "রেরন করা হলো";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox1.Visible = false;
            // 
            // grpSupplierDetails
            // 
            this.grpSupplierDetails.Controls.Add(this.lblReceivedStatus);
            this.grpSupplierDetails.Controls.Add(this.cboReceivedStatus);
            this.grpSupplierDetails.Controls.Add(this.btnserach);
            this.grpSupplierDetails.Controls.Add(this.smartLabel2);
            this.grpSupplierDetails.Controls.Add(this.smartLabel1);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierName);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierCode);
            this.grpSupplierDetails.Location = new System.Drawing.Point(320, 150);
            this.grpSupplierDetails.Name = "grpSupplierDetails";
            this.grpSupplierDetails.Size = new System.Drawing.Size(416, 122);
            this.grpSupplierDetails.TabIndex = 29;
            this.grpSupplierDetails.TabStop = false;
            this.grpSupplierDetails.Visible = false;
            // 
            // lblReceivedStatus
            // 
            this.lblReceivedStatus.AutoSize = true;
            this.lblReceivedStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblReceivedStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblReceivedStatus.Location = new System.Drawing.Point(50, 78);
            this.lblReceivedStatus.Name = "lblReceivedStatus";
            this.lblReceivedStatus.Size = new System.Drawing.Size(62, 17);
            this.lblReceivedStatus.TabIndex = 408;
            this.lblReceivedStatus.Text = "Substore";
            this.lblReceivedStatus.Visible = false;
            // 
            // cboReceivedStatus
            // 
            this.cboReceivedStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReceivedStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboReceivedStatus.ForeColor = System.Drawing.Color.Blue;
            this.cboReceivedStatus.FormattingEnabled = true;
            this.cboReceivedStatus.Location = new System.Drawing.Point(120, 72);
            this.cboReceivedStatus.Name = "cboReceivedStatus";
            this.cboReceivedStatus.Size = new System.Drawing.Size(212, 26);
            this.cboReceivedStatus.TabIndex = 407;
            this.cboReceivedStatus.Visible = false;
            // 
            // btnserach
            // 
            this.btnserach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnserach.Location = new System.Drawing.Point(337, 13);
            this.btnserach.Name = "btnserach";
            this.btnserach.Size = new System.Drawing.Size(28, 23);
            this.btnserach.TabIndex = 33;
            this.btnserach.Text = "..";
            this.btnserach.UseVisualStyleBackColor = false;
            this.btnserach.Click += new System.EventHandler(this.btnserach_Click);
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(6, 42);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(106, 13);
            this.smartLabel2.TabIndex = 32;
            this.smartLabel2.Text = "Supplier Name:";
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(6, 17);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(101, 13);
            this.smartLabel1.TabIndex = 31;
            this.smartLabel1.Text = "Supplier Code:";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Location = new System.Drawing.Point(120, 40);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(276, 20);
            this.txtSupplierName.TabIndex = 30;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Location = new System.Drawing.Point(120, 15);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(212, 20);
            this.txtSupplierCode.TabIndex = 29;
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Location = new System.Drawing.Point(228, 219);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(31, 20);
            this.textBox2.TabIndex = 30;
            this.textBox2.Visible = false;
            // 
            // pnl_Payment
            // 
            this.pnl_Payment.Controls.Add(this.smartLabel3);
            this.pnl_Payment.Controls.Add(this.cboStoreType);
            this.pnl_Payment.Location = new System.Drawing.Point(320, 482);
            this.pnl_Payment.Name = "pnl_Payment";
            this.pnl_Payment.Size = new System.Drawing.Size(416, 63);
            this.pnl_Payment.TabIndex = 31;
            this.pnl_Payment.Visible = false;
            // 
            // cboStoreType
            // 
            this.cboStoreType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStoreType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStoreType.ForeColor = System.Drawing.Color.Blue;
            this.cboStoreType.FormattingEnabled = true;
            this.cboStoreType.Location = new System.Drawing.Point(159, 15);
            this.cboStoreType.Name = "cboStoreType";
            this.cboStoreType.Size = new System.Drawing.Size(254, 26);
            this.cboStoreType.TabIndex = 299;
            this.cboStoreType.SelectedIndexChanged += new System.EventHandler(this.cboStoreType_SelectedIndexChanged);
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(65, 19);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(88, 17);
            this.smartLabel3.TabIndex = 409;
            this.smartLabel3.Text = "Store Name :";
            // 
            // frmBillReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(780, 585);
            this.isEnterTabAllow = true;
            this.Name = "frmBillReport";
            this.Load += new System.EventHandler(this.frmBillReport_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpSelDate.ResumeLayout(false);
            this.grpSelDate.PerformLayout();
            this.grpSupplierDetails.ResumeLayout(false);
            this.grpSupplierDetails.PerformLayout();
            this.pnl_Payment.ResumeLayout(false);
            this.pnl_Payment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radAll;
        private System.Windows.Forms.RadioButton radreturn;
        private System.Windows.Forms.RadioButton radReceipt;
        private System.Windows.Forms.GroupBox grpSelDate;
        private System.Windows.Forms.DateTimePicker mskTDate;
        private System.Windows.Forms.DateTimePicker mskFDate;
        private AtiqsControlLibrary.SmartLabel lblTdate;
        private AtiqsControlLibrary.SmartLabel lblFDate;
        private System.Windows.Forms.CheckBox chkBangleEng;
        private System.Windows.Forms.RadioButton radSupplierDueList;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton radSupplierDetails;
        private System.Windows.Forms.GroupBox grpSupplierDetails;
        private System.Windows.Forms.Button btnserach;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.RadioButton radBillReceipt;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.RadioButton radForwaded;
        private System.Windows.Forms.RadioButton radBillPharmacy;
        private System.Windows.Forms.RadioButton radForwadedPhar;
        private System.Windows.Forms.RadioButton radreturnPha;
        private System.Windows.Forms.RadioButton rdo_aging_report;
        private AtiqsControlLibrary.SmartLabel lblReceivedStatus;
        private AtiqsControlLibrary.SmartComboBox cboReceivedStatus;
        private System.Windows.Forms.RadioButton rdoPaymentStatus;
        private System.Windows.Forms.Panel pnl_Payment;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartComboBox cboStoreType;
    }
}
