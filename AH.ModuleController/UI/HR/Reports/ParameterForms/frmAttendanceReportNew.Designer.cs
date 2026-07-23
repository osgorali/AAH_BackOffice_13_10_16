namespace AH.ModuleController.UI.HR.Reports.ParameterForms
{
    partial class frmAttendanceReportNew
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
            this.rdoDepartment = new System.Windows.Forms.GroupBox();
            this.radQreport = new AtiqsControlLibrary.SmartRadioButton();
            this.raoDropListed = new AtiqsControlLibrary.SmartRadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rdoLate = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoLateDetail = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoLeave = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoAbsentDetail = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoAbsent = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoLeaveDetail = new AtiqsControlLibrary.SmartRadioButton();
            this.smartRadioButton4 = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoPunchReport = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoMonthlyAttendanceSheet = new AtiqsControlLibrary.SmartRadioButton();
            this.gbDept = new System.Windows.Forms.GroupBox();
            this.txtNumber = new AtiqsControlLibrary.SmartNumericTextBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtEmpID = new AtiqsControlLibrary.SmartNumericTextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel21 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartmentType = new AtiqsControlLibrary.SmartComboBox();
            this.cboDepartmentGroup = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.cboUnit = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel22 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartment = new AtiqsControlLibrary.SmartComboBox();
            this.gbDateRange = new System.Windows.Forms.GroupBox();
            this.cboDateType = new AtiqsControlLibrary.SmartComboBox();
            this.lvlDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.dtEndDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.dtStartDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.rdoDepartment.SuspendLayout();
            this.gbDept.SuspendLayout();
            this.gbDateRange.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1095, 684);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(981, 684);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(504, 9);
            this.frmLabel.Size = new System.Drawing.Size(244, 32);
            this.frmLabel.Text = "Attendance Report";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.gbDept);
            this.pnlMain.Controls.Add(this.gbDateRange);
            this.pnlMain.Controls.Add(this.rdoDepartment);
            this.pnlMain.Size = new System.Drawing.Size(1246, 625);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1216, 57);
            // 
            // rdoDepartment
            // 
            this.rdoDepartment.Controls.Add(this.radQreport);
            this.rdoDepartment.Controls.Add(this.raoDropListed);
            this.rdoDepartment.Controls.Add(this.label3);
            this.rdoDepartment.Controls.Add(this.label1);
            this.rdoDepartment.Controls.Add(this.rdoLate);
            this.rdoDepartment.Controls.Add(this.rdoLateDetail);
            this.rdoDepartment.Controls.Add(this.rdoLeave);
            this.rdoDepartment.Controls.Add(this.rdoAbsentDetail);
            this.rdoDepartment.Controls.Add(this.rdoAbsent);
            this.rdoDepartment.Controls.Add(this.rdoLeaveDetail);
            this.rdoDepartment.Controls.Add(this.smartRadioButton4);
            this.rdoDepartment.Controls.Add(this.rdoPunchReport);
            this.rdoDepartment.Controls.Add(this.rdoMonthlyAttendanceSheet);
            this.rdoDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDepartment.Location = new System.Drawing.Point(41, 9);
            this.rdoDepartment.Name = "rdoDepartment";
            this.rdoDepartment.Size = new System.Drawing.Size(302, 611);
            this.rdoDepartment.TabIndex = 22;
            this.rdoDepartment.TabStop = false;
            this.rdoDepartment.Text = "Report Option";
            // 
            // radQreport
            // 
            this.radQreport.AutoSize = true;
            this.radQreport.BackColor = System.Drawing.Color.Transparent;
            this.radQreport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radQreport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radQreport.Font = new System.Drawing.Font("Georgia", 11F);
            this.radQreport.ForeColor = System.Drawing.Color.Gray;
            this.radQreport.Location = new System.Drawing.Point(17, 115);
            this.radQreport.Name = "radQreport";
            this.radQreport.Size = new System.Drawing.Size(86, 22);
            this.radQreport.TabIndex = 24;
            this.radQreport.Text = "Q Report";
            this.radQreport.UseVisualStyleBackColor = false;
            this.radQreport.CheckedChanged += new System.EventHandler(this.radQreport_CheckedChanged);
            // 
            // raoDropListed
            // 
            this.raoDropListed.AutoSize = true;
            this.raoDropListed.BackColor = System.Drawing.Color.Transparent;
            this.raoDropListed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.raoDropListed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.raoDropListed.Font = new System.Drawing.Font("Georgia", 11F);
            this.raoDropListed.ForeColor = System.Drawing.Color.Gray;
            this.raoDropListed.Location = new System.Drawing.Point(16, 85);
            this.raoDropListed.Name = "raoDropListed";
            this.raoDropListed.Size = new System.Drawing.Size(220, 22);
            this.raoDropListed.TabIndex = 23;
            this.raoDropListed.Text = "Drop Listed Attendance Sheet";
            this.raoDropListed.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 22;
            this.label3.Text = "Summary";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 21;
            this.label1.Text = "Detail";
            // 
            // rdoLate
            // 
            this.rdoLate.AutoSize = true;
            this.rdoLate.BackColor = System.Drawing.Color.Transparent;
            this.rdoLate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoLate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoLate.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoLate.ForeColor = System.Drawing.Color.Gray;
            this.rdoLate.Location = new System.Drawing.Point(15, 235);
            this.rdoLate.Name = "rdoLate";
            this.rdoLate.Size = new System.Drawing.Size(54, 22);
            this.rdoLate.TabIndex = 17;
            this.rdoLate.Text = "Late";
            this.rdoLate.UseVisualStyleBackColor = false;
            // 
            // rdoLateDetail
            // 
            this.rdoLateDetail.AutoSize = true;
            this.rdoLateDetail.BackColor = System.Drawing.Color.Transparent;
            this.rdoLateDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoLateDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoLateDetail.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoLateDetail.ForeColor = System.Drawing.Color.Gray;
            this.rdoLateDetail.Location = new System.Drawing.Point(15, 337);
            this.rdoLateDetail.Name = "rdoLateDetail";
            this.rdoLateDetail.Size = new System.Drawing.Size(54, 22);
            this.rdoLateDetail.TabIndex = 20;
            this.rdoLateDetail.Text = "Late";
            this.rdoLateDetail.UseVisualStyleBackColor = false;
            // 
            // rdoLeave
            // 
            this.rdoLeave.AutoSize = true;
            this.rdoLeave.BackColor = System.Drawing.Color.Transparent;
            this.rdoLeave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoLeave.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoLeave.ForeColor = System.Drawing.Color.Gray;
            this.rdoLeave.Location = new System.Drawing.Point(15, 207);
            this.rdoLeave.Name = "rdoLeave";
            this.rdoLeave.Size = new System.Drawing.Size(64, 22);
            this.rdoLeave.TabIndex = 16;
            this.rdoLeave.Text = "Leave";
            this.rdoLeave.UseVisualStyleBackColor = false;
            // 
            // rdoAbsentDetail
            // 
            this.rdoAbsentDetail.AutoSize = true;
            this.rdoAbsentDetail.BackColor = System.Drawing.Color.Transparent;
            this.rdoAbsentDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoAbsentDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoAbsentDetail.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoAbsentDetail.ForeColor = System.Drawing.Color.Gray;
            this.rdoAbsentDetail.Location = new System.Drawing.Point(15, 282);
            this.rdoAbsentDetail.Name = "rdoAbsentDetail";
            this.rdoAbsentDetail.Size = new System.Drawing.Size(70, 22);
            this.rdoAbsentDetail.TabIndex = 18;
            this.rdoAbsentDetail.Text = "Absent";
            this.rdoAbsentDetail.UseVisualStyleBackColor = false;
            // 
            // rdoAbsent
            // 
            this.rdoAbsent.AutoSize = true;
            this.rdoAbsent.BackColor = System.Drawing.Color.Transparent;
            this.rdoAbsent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoAbsent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoAbsent.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoAbsent.ForeColor = System.Drawing.Color.Gray;
            this.rdoAbsent.Location = new System.Drawing.Point(15, 180);
            this.rdoAbsent.Name = "rdoAbsent";
            this.rdoAbsent.Size = new System.Drawing.Size(70, 22);
            this.rdoAbsent.TabIndex = 15;
            this.rdoAbsent.Text = "Absent";
            this.rdoAbsent.UseVisualStyleBackColor = false;
            // 
            // rdoLeaveDetail
            // 
            this.rdoLeaveDetail.AutoSize = true;
            this.rdoLeaveDetail.BackColor = System.Drawing.Color.Transparent;
            this.rdoLeaveDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoLeaveDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoLeaveDetail.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoLeaveDetail.ForeColor = System.Drawing.Color.Gray;
            this.rdoLeaveDetail.Location = new System.Drawing.Point(15, 309);
            this.rdoLeaveDetail.Name = "rdoLeaveDetail";
            this.rdoLeaveDetail.Size = new System.Drawing.Size(64, 22);
            this.rdoLeaveDetail.TabIndex = 19;
            this.rdoLeaveDetail.Text = "Leave";
            this.rdoLeaveDetail.UseVisualStyleBackColor = false;
            // 
            // smartRadioButton4
            // 
            this.smartRadioButton4.AutoSize = true;
            this.smartRadioButton4.BackColor = System.Drawing.Color.Transparent;
            this.smartRadioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.smartRadioButton4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.smartRadioButton4.Font = new System.Drawing.Font("Georgia", 11F);
            this.smartRadioButton4.ForeColor = System.Drawing.Color.Gray;
            this.smartRadioButton4.Location = new System.Drawing.Point(15, 365);
            this.smartRadioButton4.Name = "smartRadioButton4";
            this.smartRadioButton4.Size = new System.Drawing.Size(144, 22);
            this.smartRadioButton4.TabIndex = 15;
            this.smartRadioButton4.Text = "Out Time Missing";
            this.smartRadioButton4.UseVisualStyleBackColor = false;
            this.smartRadioButton4.Visible = false;
            this.smartRadioButton4.Click += new System.EventHandler(this.smartRadioButton4_Click);
            // 
            // rdoPunchReport
            // 
            this.rdoPunchReport.AutoSize = true;
            this.rdoPunchReport.BackColor = System.Drawing.Color.Transparent;
            this.rdoPunchReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPunchReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoPunchReport.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoPunchReport.ForeColor = System.Drawing.Color.Gray;
            this.rdoPunchReport.Location = new System.Drawing.Point(15, 26);
            this.rdoPunchReport.Name = "rdoPunchReport";
            this.rdoPunchReport.Size = new System.Drawing.Size(117, 22);
            this.rdoPunchReport.TabIndex = 11;
            this.rdoPunchReport.Text = "Punch Report";
            this.rdoPunchReport.UseVisualStyleBackColor = false;
            this.rdoPunchReport.CheckedChanged += new System.EventHandler(this.rdoPunchReport_CheckedChanged);
            // 
            // rdoMonthlyAttendanceSheet
            // 
            this.rdoMonthlyAttendanceSheet.AutoSize = true;
            this.rdoMonthlyAttendanceSheet.BackColor = System.Drawing.Color.Transparent;
            this.rdoMonthlyAttendanceSheet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoMonthlyAttendanceSheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoMonthlyAttendanceSheet.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoMonthlyAttendanceSheet.ForeColor = System.Drawing.Color.Gray;
            this.rdoMonthlyAttendanceSheet.Location = new System.Drawing.Point(15, 57);
            this.rdoMonthlyAttendanceSheet.Name = "rdoMonthlyAttendanceSheet";
            this.rdoMonthlyAttendanceSheet.Size = new System.Drawing.Size(201, 22);
            this.rdoMonthlyAttendanceSheet.TabIndex = 10;
            this.rdoMonthlyAttendanceSheet.Text = "Monthly Attendance Sheet";
            this.rdoMonthlyAttendanceSheet.UseVisualStyleBackColor = false;
            // 
            // gbDept
            // 
            this.gbDept.Controls.Add(this.txtNumber);
            this.gbDept.Controls.Add(this.smartLabel2);
            this.gbDept.Controls.Add(this.txtEmpID);
            this.gbDept.Controls.Add(this.smartLabel1);
            this.gbDept.Controls.Add(this.smartLabel21);
            this.gbDept.Controls.Add(this.cboDepartmentType);
            this.gbDept.Controls.Add(this.cboDepartmentGroup);
            this.gbDept.Controls.Add(this.smartLabel5);
            this.gbDept.Controls.Add(this.cboUnit);
            this.gbDept.Controls.Add(this.smartLabel7);
            this.gbDept.Controls.Add(this.smartLabel22);
            this.gbDept.Controls.Add(this.cboDepartment);
            this.gbDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.gbDept.Location = new System.Drawing.Point(349, 32);
            this.gbDept.Name = "gbDept";
            this.gbDept.Size = new System.Drawing.Size(870, 144);
            this.gbDept.TabIndex = 226;
            this.gbDept.TabStop = false;
            this.gbDept.Enter += new System.EventHandler(this.gbDept_Enter);
            // 
            // txtNumber
            // 
            this.txtNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumber.Location = new System.Drawing.Point(711, 85);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(76, 24);
            this.txtNumber.TabIndex = 229;
            this.txtNumber.Text = "0";
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(714, 66);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(58, 15);
            this.smartLabel2.TabIndex = 228;
            this.smartLabel2.Text = "Number :";
            // 
            // txtEmpID
            // 
            this.txtEmpID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.Location = new System.Drawing.Point(546, 85);
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(146, 24);
            this.txtEmpID.TabIndex = 0;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(550, 66);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(81, 15);
            this.smartLabel1.TabIndex = 6;
            this.smartLabel1.Text = "Employee ID :";
            // 
            // smartLabel21
            // 
            this.smartLabel21.AutoSize = true;
            this.smartLabel21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel21.Location = new System.Drawing.Point(14, 13);
            this.smartLabel21.Name = "smartLabel21";
            this.smartLabel21.Size = new System.Drawing.Size(112, 13);
            this.smartLabel21.TabIndex = 226;
            this.smartLabel21.Text = "Department Type :";
            // 
            // cboDepartmentType
            // 
            this.cboDepartmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartmentType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartmentType.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartmentType.FormattingEnabled = true;
            this.cboDepartmentType.Location = new System.Drawing.Point(12, 30);
            this.cboDepartmentType.Name = "cboDepartmentType";
            this.cboDepartmentType.Size = new System.Drawing.Size(231, 26);
            this.cboDepartmentType.TabIndex = 225;
            this.cboDepartmentType.SelectedIndexChanged += new System.EventHandler(this.cboDepartmentType_SelectedIndexChanged);
            // 
            // cboDepartmentGroup
            // 
            this.cboDepartmentGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartmentGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartmentGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartmentGroup.FormattingEnabled = true;
            this.cboDepartmentGroup.Location = new System.Drawing.Point(264, 30);
            this.cboDepartmentGroup.Name = "cboDepartmentGroup";
            this.cboDepartmentGroup.Size = new System.Drawing.Size(428, 26);
            this.cboDepartmentGroup.TabIndex = 218;
            this.cboDepartmentGroup.SelectedIndexChanged += new System.EventHandler(this.cboDepartmentGroup_SelectedIndexChanged);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(267, 68);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(38, 13);
            this.smartLabel5.TabIndex = 224;
            this.smartLabel5.Text = "Unit :";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.ForeColor = System.Drawing.Color.Blue;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(264, 85);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(268, 26);
            this.cboUnit.TabIndex = 222;
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(15, 68);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(80, 13);
            this.smartLabel7.TabIndex = 223;
            this.smartLabel7.Text = "Department :";
            // 
            // smartLabel22
            // 
            this.smartLabel22.AutoSize = true;
            this.smartLabel22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel22.Location = new System.Drawing.Point(266, 13);
            this.smartLabel22.Name = "smartLabel22";
            this.smartLabel22.Size = new System.Drawing.Size(118, 13);
            this.smartLabel22.TabIndex = 220;
            this.smartLabel22.Text = "Department Group :";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(12, 85);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(231, 26);
            this.cboDepartment.TabIndex = 221;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            // 
            // gbDateRange
            // 
            this.gbDateRange.Controls.Add(this.cboDateType);
            this.gbDateRange.Controls.Add(this.lvlDate);
            this.gbDateRange.Controls.Add(this.lvlStartDate);
            this.gbDateRange.Controls.Add(this.lvlEndDate);
            this.gbDateRange.Controls.Add(this.dtEndDate);
            this.gbDateRange.Controls.Add(this.dtStartDate);
            this.gbDateRange.Location = new System.Drawing.Point(349, 232);
            this.gbDateRange.Name = "gbDateRange";
            this.gbDateRange.Size = new System.Drawing.Size(364, 69);
            this.gbDateRange.TabIndex = 228;
            this.gbDateRange.TabStop = false;
            // 
            // cboDateType
            // 
            this.cboDateType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDateType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDateType.ForeColor = System.Drawing.Color.Blue;
            this.cboDateType.FormattingEnabled = true;
            this.cboDateType.Items.AddRange(new object[] {
            "Today",
            "Last One Week",
            "Last One Month",
            "Last Three Month",
            "Last Six Month",
            "Last One Year",
            "Date Range"});
            this.cboDateType.Location = new System.Drawing.Point(3, 31);
            this.cboDateType.Name = "cboDateType";
            this.cboDateType.Size = new System.Drawing.Size(149, 26);
            this.cboDateType.TabIndex = 5;
            this.cboDateType.SelectedIndexChanged += new System.EventHandler(this.cboDateType_SelectedIndexChanged);
            // 
            // lvlDate
            // 
            this.lvlDate.AutoSize = true;
            this.lvlDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlDate.Location = new System.Drawing.Point(1, 12);
            this.lvlDate.Name = "lvlDate";
            this.lvlDate.Size = new System.Drawing.Size(77, 15);
            this.lvlDate.TabIndex = 4;
            this.lvlDate.Text = "Date Range :";
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(162, 12);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(70, 15);
            this.lvlStartDate.TabIndex = 2;
            this.lvlStartDate.Text = "Start Date :";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(261, 12);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(62, 15);
            this.lvlEndDate.TabIndex = 3;
            this.lvlEndDate.Text = "End Date :";
            // 
            // dtEndDate
            // 
            this.dtEndDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtEndDate.Location = new System.Drawing.Point(264, 31);
            this.dtEndDate.Mask = "00/00/0000";
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(95, 24);
            this.dtEndDate.TabIndex = 1;
            this.dtEndDate.ValidatingType = typeof(System.DateTime);
            // 
            // dtStartDate
            // 
            this.dtStartDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtStartDate.Location = new System.Drawing.Point(165, 31);
            this.dtStartDate.Mask = "00/00/0000";
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(93, 24);
            this.dtStartDate.TabIndex = 0;
            this.dtStartDate.ValidatingType = typeof(System.DateTime);
            // 
            // frmAttendanceReportNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1216, 754);
            this.Name = "frmAttendanceReportNew";
            this.Load += new System.EventHandler(this.frmAttendanceReportNew_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.rdoDepartment.ResumeLayout(false);
            this.rdoDepartment.PerformLayout();
            this.gbDept.ResumeLayout(false);
            this.gbDept.PerformLayout();
            this.gbDateRange.ResumeLayout(false);
            this.gbDateRange.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox rdoDepartment;
        private AtiqsControlLibrary.SmartRadioButton rdoMonthlyAttendanceSheet;
        private System.Windows.Forms.GroupBox gbDept;
        private AtiqsControlLibrary.SmartComboBox cboDepartmentGroup;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartComboBox cboUnit;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private AtiqsControlLibrary.SmartLabel smartLabel22;
        private AtiqsControlLibrary.SmartComboBox cboDepartment;
        private AtiqsControlLibrary.SmartLabel smartLabel21;
        private AtiqsControlLibrary.SmartComboBox cboDepartmentType;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartNumericTextBox txtEmpID;
        private System.Windows.Forms.GroupBox gbDateRange;
        private AtiqsControlLibrary.SmartComboBox cboDateType;
        private AtiqsControlLibrary.SmartLabel lvlDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtStartDate;
        private AtiqsControlLibrary.SmartRadioButton rdoPunchReport;
        private AtiqsControlLibrary.SmartRadioButton smartRadioButton4;
        private AtiqsControlLibrary.SmartNumericTextBox txtNumber;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartRadioButton rdoLate;
        private AtiqsControlLibrary.SmartRadioButton rdoLeave;
        private AtiqsControlLibrary.SmartRadioButton rdoAbsent;
        private AtiqsControlLibrary.SmartRadioButton rdoLateDetail;
        private AtiqsControlLibrary.SmartRadioButton rdoAbsentDetail;
        private AtiqsControlLibrary.SmartRadioButton rdoLeaveDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private AtiqsControlLibrary.SmartRadioButton radQreport;
        private AtiqsControlLibrary.SmartRadioButton raoDropListed;

    }
}