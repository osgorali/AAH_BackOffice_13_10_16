namespace AH.ModuleController.UI.UNI.Reports.ParameterForms
{
    partial class frmUNIReportManager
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
            this.gbReportOption = new System.Windows.Forms.GroupBox();
            this.tabSelection = new AtiqsControlLibrary.SmartTab();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.grpEquip = new System.Windows.Forms.GroupBox();
            this.rdo_emp_wise_req_stock = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoUniItemWiseEmp = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoUniReREquested = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoSubstrWiseConsumNew = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoTrnfrIssueOld = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoSubstoreWiseConsumtion = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoTrnfrIssue = new AtiqsControlLibrary.SmartRadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dtEndDay = new System.Windows.Forms.DateTimePicker();
            this.dtStartDay = new System.Windows.Forms.DateTimePicker();
            this.cboDateType = new AtiqsControlLibrary.SmartComboBox();
            this.lvlDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.gbInformationControlls = new System.Windows.Forms.GroupBox();
            this.txtTRRNo = new AtiqsControlLibrary.SmartTextBox();
            this.lblTrnsIsu = new AtiqsControlLibrary.SmartLabel();
            this.lblSubstore = new AtiqsControlLibrary.SmartLabel();
            this.cboSubstore = new AtiqsControlLibrary.SmartComboBox();
            this.gbDateRange = new System.Windows.Forms.GroupBox();
            this.txtMonth = new AtiqsControlLibrary.SmartTextBox();
            this.lblMonth = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.gbReportOption.SuspendLayout();
            this.tabSelection.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.grpEquip.SuspendLayout();
            this.gbDateRange.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(787, 630);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(673, 630);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(299, 5);
            this.frmLabel.Size = new System.Drawing.Size(324, 32);
            this.frmLabel.Text = "Uniform Report Manager";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.lblMonth);
            this.pnlMain.Controls.Add(this.txtMonth);
            this.pnlMain.Controls.Add(this.gbDateRange);
            this.pnlMain.Controls.Add(this.lblSubstore);
            this.pnlMain.Controls.Add(this.cboSubstore);
            this.pnlMain.Controls.Add(this.txtTRRNo);
            this.pnlMain.Controls.Add(this.lblTrnsIsu);
            this.pnlMain.Controls.Add(this.gbReportOption);
            this.pnlMain.Location = new System.Drawing.Point(0, 51);
            this.pnlMain.Size = new System.Drawing.Size(905, 575);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(905, 51);
            // 
            // gbReportOption
            // 
            this.gbReportOption.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbReportOption.Controls.Add(this.tabSelection);
            this.gbReportOption.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbReportOption.Location = new System.Drawing.Point(3, 4);
            this.gbReportOption.Name = "gbReportOption";
            this.gbReportOption.Size = new System.Drawing.Size(423, 570);
            this.gbReportOption.TabIndex = 8;
            this.gbReportOption.TabStop = false;
            this.gbReportOption.Text = "Report Option";
            // 
            // tabSelection
            // 
            this.tabSelection.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabSelection.Controls.Add(this.tabPage1);
            this.tabSelection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabSelection.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSelection.Location = new System.Drawing.Point(6, 20);
            this.tabSelection.Name = "tabSelection";
            this.tabSelection.SelectedIndex = 0;
            this.tabSelection.Size = new System.Drawing.Size(407, 550);
            this.tabSelection.TabIndex = 64;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage1.Controls.Add(this.grpEquip);
            this.tabPage1.Controls.Add(this.panel3);
            this.tabPage1.Location = new System.Drawing.Point(4, 31);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(399, 515);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Uniform Report";
            // 
            // grpEquip
            // 
            this.grpEquip.Controls.Add(this.rdo_emp_wise_req_stock);
            this.grpEquip.Controls.Add(this.rdoUniItemWiseEmp);
            this.grpEquip.Controls.Add(this.rdoUniReREquested);
            this.grpEquip.Controls.Add(this.rdoSubstrWiseConsumNew);
            this.grpEquip.Controls.Add(this.rdoTrnfrIssueOld);
            this.grpEquip.Controls.Add(this.rdoSubstoreWiseConsumtion);
            this.grpEquip.Controls.Add(this.rdoTrnfrIssue);
            this.grpEquip.Location = new System.Drawing.Point(6, 22);
            this.grpEquip.Name = "grpEquip";
            this.grpEquip.Size = new System.Drawing.Size(387, 477);
            this.grpEquip.TabIndex = 39;
            this.grpEquip.TabStop = false;
            // 
            // rdo_emp_wise_req_stock
            // 
            this.rdo_emp_wise_req_stock.AutoSize = true;
            this.rdo_emp_wise_req_stock.BackColor = System.Drawing.Color.Transparent;
            this.rdo_emp_wise_req_stock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdo_emp_wise_req_stock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdo_emp_wise_req_stock.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdo_emp_wise_req_stock.ForeColor = System.Drawing.Color.Gray;
            this.rdo_emp_wise_req_stock.Location = new System.Drawing.Point(17, 205);
            this.rdo_emp_wise_req_stock.Name = "rdo_emp_wise_req_stock";
            this.rdo_emp_wise_req_stock.Size = new System.Drawing.Size(213, 22);
            this.rdo_emp_wise_req_stock.TabIndex = 48;
            this.rdo_emp_wise_req_stock.Tag = "";
            this.rdo_emp_wise_req_stock.Text = "Employee Wise Item Report";
            this.rdo_emp_wise_req_stock.UseVisualStyleBackColor = false;
            this.rdo_emp_wise_req_stock.CheckedChanged += new System.EventHandler(this.rdo_emp_wise_req_stock_CheckedChanged);
            // 
            // rdoUniItemWiseEmp
            // 
            this.rdoUniItemWiseEmp.AutoSize = true;
            this.rdoUniItemWiseEmp.BackColor = System.Drawing.Color.Transparent;
            this.rdoUniItemWiseEmp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoUniItemWiseEmp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoUniItemWiseEmp.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoUniItemWiseEmp.ForeColor = System.Drawing.Color.Gray;
            this.rdoUniItemWiseEmp.Location = new System.Drawing.Point(17, 177);
            this.rdoUniItemWiseEmp.Name = "rdoUniItemWiseEmp";
            this.rdoUniItemWiseEmp.Size = new System.Drawing.Size(213, 22);
            this.rdoUniItemWiseEmp.TabIndex = 47;
            this.rdoUniItemWiseEmp.Tag = "";
            this.rdoUniItemWiseEmp.Text = "Employee Wise Item Report";
            this.rdoUniItemWiseEmp.UseVisualStyleBackColor = false;
            this.rdoUniItemWiseEmp.CheckedChanged += new System.EventHandler(this.rdoUniItemWiseEmp_CheckedChanged);
            // 
            // rdoUniReREquested
            // 
            this.rdoUniReREquested.AutoSize = true;
            this.rdoUniReREquested.BackColor = System.Drawing.Color.Transparent;
            this.rdoUniReREquested.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoUniReREquested.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoUniReREquested.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoUniReREquested.ForeColor = System.Drawing.Color.Gray;
            this.rdoUniReREquested.Location = new System.Drawing.Point(17, 149);
            this.rdoUniReREquested.Name = "rdoUniReREquested";
            this.rdoUniReREquested.Size = new System.Drawing.Size(173, 22);
            this.rdoUniReREquested.TabIndex = 46;
            this.rdoUniReREquested.Tag = "";
            this.rdoUniReREquested.Text = "Uniform ReRequested";
            this.rdoUniReREquested.UseVisualStyleBackColor = false;
            this.rdoUniReREquested.CheckedChanged += new System.EventHandler(this.rdoUniReREquested_CheckedChanged);
            // 
            // rdoSubstrWiseConsumNew
            // 
            this.rdoSubstrWiseConsumNew.AutoSize = true;
            this.rdoSubstrWiseConsumNew.BackColor = System.Drawing.Color.Transparent;
            this.rdoSubstrWiseConsumNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoSubstrWiseConsumNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoSubstrWiseConsumNew.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoSubstrWiseConsumNew.ForeColor = System.Drawing.Color.Gray;
            this.rdoSubstrWiseConsumNew.Location = new System.Drawing.Point(17, 121);
            this.rdoSubstrWiseConsumNew.Name = "rdoSubstrWiseConsumNew";
            this.rdoSubstrWiseConsumNew.Size = new System.Drawing.Size(344, 22);
            this.rdoSubstrWiseConsumNew.TabIndex = 45;
            this.rdoSubstrWiseConsumNew.Tag = "";
            this.rdoSubstrWiseConsumNew.Text = "Substr wise Issue Detail(Uniform) Report(New)";
            this.rdoSubstrWiseConsumNew.UseVisualStyleBackColor = false;
            this.rdoSubstrWiseConsumNew.CheckedChanged += new System.EventHandler(this.rdoSubstrWiseConsumNew_CheckedChanged);
            // 
            // rdoTrnfrIssueOld
            // 
            this.rdoTrnfrIssueOld.AutoSize = true;
            this.rdoTrnfrIssueOld.BackColor = System.Drawing.Color.Transparent;
            this.rdoTrnfrIssueOld.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTrnfrIssueOld.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoTrnfrIssueOld.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoTrnfrIssueOld.ForeColor = System.Drawing.Color.Gray;
            this.rdoTrnfrIssueOld.Location = new System.Drawing.Point(17, 37);
            this.rdoTrnfrIssueOld.Name = "rdoTrnfrIssueOld";
            this.rdoTrnfrIssueOld.Size = new System.Drawing.Size(252, 22);
            this.rdoTrnfrIssueOld.TabIndex = 44;
            this.rdoTrnfrIssueOld.Text = "Transfer Issue (TRR) Report(Old)";
            this.rdoTrnfrIssueOld.UseVisualStyleBackColor = false;
            this.rdoTrnfrIssueOld.CheckedChanged += new System.EventHandler(this.rdoTrnfrIssueOld_CheckedChanged);
            // 
            // rdoSubstoreWiseConsumtion
            // 
            this.rdoSubstoreWiseConsumtion.AutoSize = true;
            this.rdoSubstoreWiseConsumtion.BackColor = System.Drawing.Color.Transparent;
            this.rdoSubstoreWiseConsumtion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoSubstoreWiseConsumtion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoSubstoreWiseConsumtion.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoSubstoreWiseConsumtion.ForeColor = System.Drawing.Color.Gray;
            this.rdoSubstoreWiseConsumtion.Location = new System.Drawing.Point(17, 93);
            this.rdoSubstoreWiseConsumtion.Name = "rdoSubstoreWiseConsumtion";
            this.rdoSubstoreWiseConsumtion.Size = new System.Drawing.Size(362, 22);
            this.rdoSubstoreWiseConsumtion.TabIndex = 43;
            this.rdoSubstoreWiseConsumtion.Text = "Substore wise Issue Details (Uniform) Report(Old)";
            this.rdoSubstoreWiseConsumtion.UseVisualStyleBackColor = false;
            this.rdoSubstoreWiseConsumtion.CheckedChanged += new System.EventHandler(this.rdoSubstoreWiseConsumtion_CheckedChanged);
            // 
            // rdoTrnfrIssue
            // 
            this.rdoTrnfrIssue.AutoSize = true;
            this.rdoTrnfrIssue.BackColor = System.Drawing.Color.Transparent;
            this.rdoTrnfrIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTrnfrIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoTrnfrIssue.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoTrnfrIssue.ForeColor = System.Drawing.Color.Gray;
            this.rdoTrnfrIssue.Location = new System.Drawing.Point(17, 65);
            this.rdoTrnfrIssue.Name = "rdoTrnfrIssue";
            this.rdoTrnfrIssue.Size = new System.Drawing.Size(259, 22);
            this.rdoTrnfrIssue.TabIndex = 42;
            this.rdoTrnfrIssue.Text = "Transfer Issue (TRR) Report(New)";
            this.rdoTrnfrIssue.UseVisualStyleBackColor = false;
            this.rdoTrnfrIssue.CheckedChanged += new System.EventHandler(this.rdoTrnfrIssue_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(4, 1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(395, 2);
            this.panel3.TabIndex = 38;
            // 
            // dtEndDay
            // 
            this.dtEndDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDay.Location = new System.Drawing.Point(290, 85);
            this.dtEndDay.Name = "dtEndDay";
            this.dtEndDay.Size = new System.Drawing.Size(130, 23);
            this.dtEndDay.TabIndex = 6;
            // 
            // dtStartDay
            // 
            this.dtStartDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDay.Location = new System.Drawing.Point(89, 85);
            this.dtStartDay.Name = "dtStartDay";
            this.dtStartDay.Size = new System.Drawing.Size(122, 23);
            this.dtStartDay.TabIndex = 6;
            this.dtStartDay.Visible = false;
            // 
            // cboDateType
            // 
            this.cboDateType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDateType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDateType.ForeColor = System.Drawing.Color.Blue;
            this.cboDateType.FormattingEnabled = true;
            this.cboDateType.Items.AddRange(new object[] {
            "Select Date",
            "Last One Month",
            "Last Three Month",
            "Last Six Month",
            "Last One Year"});
            this.cboDateType.Location = new System.Drawing.Point(89, 28);
            this.cboDateType.Name = "cboDateType";
            this.cboDateType.Size = new System.Drawing.Size(331, 26);
            this.cboDateType.TabIndex = 5;
            this.cboDateType.Visible = false;
            this.cboDateType.SelectedIndexChanged += new System.EventHandler(this.cboDateTypefrom_SelectedIndexChanged);
            // 
            // lvlDate
            // 
            this.lvlDate.AutoSize = true;
            this.lvlDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlDate.Location = new System.Drawing.Point(9, 34);
            this.lvlDate.Name = "lvlDate";
            this.lvlDate.Size = new System.Drawing.Size(70, 15);
            this.lvlDate.TabIndex = 4;
            this.lvlDate.Text = "Date Range";
            this.lvlDate.Visible = false;
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(227, 89);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(55, 15);
            this.lvlEndDate.TabIndex = 3;
            this.lvlEndDate.Text = "End Date";
            this.lvlEndDate.Visible = false;
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(11, 89);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(63, 15);
            this.lvlStartDate.TabIndex = 2;
            this.lvlStartDate.Text = "Start Date";
            this.lvlStartDate.Visible = false;
            // 
            // gbInformationControlls
            // 
            this.gbInformationControlls.Location = new System.Drawing.Point(51, 641);
            this.gbInformationControlls.Name = "gbInformationControlls";
            this.gbInformationControlls.Size = new System.Drawing.Size(166, 23);
            this.gbInformationControlls.TabIndex = 15;
            this.gbInformationControlls.TabStop = false;
            this.gbInformationControlls.Text = "Information";
            this.gbInformationControlls.Visible = false;
            // 
            // txtTRRNo
            // 
            this.txtTRRNo.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtTRRNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTRRNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTRRNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.txtTRRNo.Location = new System.Drawing.Point(616, 357);
            this.txtTRRNo.Name = "txtTRRNo";
            this.txtTRRNo.Size = new System.Drawing.Size(256, 24);
            this.txtTRRNo.TabIndex = 403;
            this.txtTRRNo.Visible = false;
            // 
            // lblTrnsIsu
            // 
            this.lblTrnsIsu.AutoSize = true;
            this.lblTrnsIsu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTrnsIsu.ForeColor = System.Drawing.Color.Black;
            this.lblTrnsIsu.Location = new System.Drawing.Point(438, 360);
            this.lblTrnsIsu.Name = "lblTrnsIsu";
            this.lblTrnsIsu.Size = new System.Drawing.Size(163, 17);
            this.lblTrnsIsu.TabIndex = 404;
            this.lblTrnsIsu.Text = "Transfer Issue NO (TRR) :";
            this.lblTrnsIsu.Visible = false;
            // 
            // lblSubstore
            // 
            this.lblSubstore.AutoSize = true;
            this.lblSubstore.BackColor = System.Drawing.Color.Transparent;
            this.lblSubstore.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSubstore.Location = new System.Drawing.Point(546, 331);
            this.lblSubstore.Name = "lblSubstore";
            this.lblSubstore.Size = new System.Drawing.Size(62, 17);
            this.lblSubstore.TabIndex = 406;
            this.lblSubstore.Text = "Substore";
            this.lblSubstore.Visible = false;
            // 
            // cboSubstore
            // 
            this.cboSubstore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubstore.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSubstore.ForeColor = System.Drawing.Color.Blue;
            this.cboSubstore.FormattingEnabled = true;
            this.cboSubstore.Location = new System.Drawing.Point(616, 325);
            this.cboSubstore.Name = "cboSubstore";
            this.cboSubstore.Size = new System.Drawing.Size(260, 26);
            this.cboSubstore.TabIndex = 405;
            this.cboSubstore.Visible = false;
            // 
            // gbDateRange
            // 
            this.gbDateRange.Controls.Add(this.dtEndDay);
            this.gbDateRange.Controls.Add(this.lvlStartDate);
            this.gbDateRange.Controls.Add(this.dtStartDay);
            this.gbDateRange.Controls.Add(this.lvlEndDate);
            this.gbDateRange.Controls.Add(this.lvlDate);
            this.gbDateRange.Controls.Add(this.cboDateType);
            this.gbDateRange.Location = new System.Drawing.Point(441, 413);
            this.gbDateRange.Name = "gbDateRange";
            this.gbDateRange.Size = new System.Drawing.Size(435, 128);
            this.gbDateRange.TabIndex = 407;
            this.gbDateRange.TabStop = false;
            this.gbDateRange.Text = "Date Range";
            this.gbDateRange.Visible = false;
            // 
            // txtMonth
            // 
            this.txtMonth.BackColor = System.Drawing.Color.White;
            this.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMonth.ForeColor = System.Drawing.Color.RoyalBlue;
            this.txtMonth.Location = new System.Drawing.Point(616, 384);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.Size = new System.Drawing.Size(256, 24);
            this.txtMonth.TabIndex = 408;
            this.txtMonth.Text = "11";
            this.txtMonth.Visible = false;
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.BackColor = System.Drawing.Color.Transparent;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMonth.Location = new System.Drawing.Point(555, 387);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(53, 17);
            this.lblMonth.TabIndex = 409;
            this.lblMonth.Text = "Month:";
            this.lblMonth.Visible = false;
            // 
            // frmUNIReportManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(905, 694);
            this.Controls.Add(this.gbInformationControlls);
            this.KeyPreview = false;
            this.Name = "frmUNIReportManager";
            this.Load += new System.EventHandler(this.frmUNIReportManager_Load);
            this.Controls.SetChildIndex(this.gbInformationControlls, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.gbReportOption.ResumeLayout(false);
            this.tabSelection.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.grpEquip.ResumeLayout(false);
            this.grpEquip.PerformLayout();
            this.gbDateRange.ResumeLayout(false);
            this.gbDateRange.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbReportOption;
        private AtiqsControlLibrary.SmartComboBox cboDateType;
        private AtiqsControlLibrary.SmartLabel lvlDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private System.Windows.Forms.GroupBox gbInformationControlls;
        private System.Windows.Forms.DateTimePicker dtStartDay;
        private System.Windows.Forms.DateTimePicker dtEndDay;
        private AtiqsControlLibrary.SmartTab tabSelection;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox grpEquip;
        private System.Windows.Forms.Panel panel3;
        private AtiqsControlLibrary.SmartRadioButton rdoTrnfrIssue;
        private AtiqsControlLibrary.SmartTextBox txtTRRNo;
        private AtiqsControlLibrary.SmartLabel lblTrnsIsu;
        private AtiqsControlLibrary.SmartRadioButton rdoSubstoreWiseConsumtion;
        private AtiqsControlLibrary.SmartLabel lblSubstore;
        private AtiqsControlLibrary.SmartComboBox cboSubstore;
        private System.Windows.Forms.GroupBox gbDateRange;
        private AtiqsControlLibrary.SmartRadioButton rdoTrnfrIssueOld;
        private AtiqsControlLibrary.SmartRadioButton rdoSubstrWiseConsumNew;
        private AtiqsControlLibrary.SmartRadioButton rdoUniReREquested;
        private AtiqsControlLibrary.SmartLabel lblMonth;
        private AtiqsControlLibrary.SmartTextBox txtMonth;
        private AtiqsControlLibrary.SmartRadioButton rdoUniItemWiseEmp;
        private AtiqsControlLibrary.SmartRadioButton rdo_emp_wise_req_stock;
    }
}
