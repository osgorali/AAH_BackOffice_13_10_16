namespace AH.ModuleController.UI.DMS.Reports.ParameterForms
{
    partial class frmDMSReportManager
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
            this.components = new System.ComponentModel.Container();
            this.gbInformationControlls = new System.Windows.Forms.GroupBox();
            this.lblParam3 = new AtiqsControlLibrary.SmartLabel();
            this.cboParam2 = new AtiqsControlLibrary.SmartComboBox();
            this.pnlTestDeatils = new System.Windows.Forms.Panel();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.cboTestMain = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.cboGroup = new AtiqsControlLibrary.SmartComboBox();
            this.cboDepartment = new AtiqsControlLibrary.SmartComboBox();
            this.pnlResultHead = new System.Windows.Forms.Panel();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboRptGrp = new AtiqsControlLibrary.SmartComboBox();
            this.cboRptSec = new AtiqsControlLibrary.SmartComboBox();
            this.cboParam1 = new AtiqsControlLibrary.SmartComboBox();
            this.lblParam2 = new AtiqsControlLibrary.SmartLabel();
            this.gbReportOption = new System.Windows.Forms.GroupBox();
            this.rdoResHead = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoPanelTest = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoAllTestDet = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoResultHead = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoTestDet = new AtiqsControlLibrary.SmartRadioButton();
            this.tabDiagnosticReport = new AtiqsControlLibrary.SmartTab();
            this.tabSetup = new System.Windows.Forms.TabPage();
            this.tabCollection = new System.Windows.Forms.TabPage();
            this.lblTicketType = new AtiqsControlLibrary.SmartLabel();
            this.cboTicketType = new AtiqsControlLibrary.SmartComboBox();
            this.gbDateRange = new System.Windows.Forms.GroupBox();
            this.cboDateType = new AtiqsControlLibrary.SmartComboBox();
            this.lvlDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.dtEndDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.dtStartDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.lblUserID = new AtiqsControlLibrary.SmartLabel();
            this.txtUserID = new AtiqsControlLibrary.SmartTextBox();
            this.rdoUserWise = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoAll = new AtiqsControlLibrary.SmartRadioButton();
            this.lblEmpID = new AtiqsControlLibrary.SmartLabel();
            this.txtEmpID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtParam1 = new AtiqsControlLibrary.SmartTextBox();
            this.lblParam1 = new AtiqsControlLibrary.SmartLabel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdoDoctorWiseCollSum = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoDoctorWiseCollDet = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoTestCancelMRReport = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoRefundMRReport = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoRefundMR = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoVoucher = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoUserWiseCollection = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoTotalColl = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoDueList = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoDuePayment = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoMoneyReceipt = new AtiqsControlLibrary.SmartRadioButton();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.gbInformationControlls.SuspendLayout();
            this.pnlTestDeatils.SuspendLayout();
            this.pnlResultHead.SuspendLayout();
            this.gbReportOption.SuspendLayout();
            this.tabDiagnosticReport.SuspendLayout();
            this.tabSetup.SuspendLayout();
            this.tabCollection.SuspendLayout();
            this.gbDateRange.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(631, 611);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(517, 611);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(146, 9);
            this.frmLabel.Size = new System.Drawing.Size(400, 32);
            this.frmLabel.Text = "Diagnostic Management Report";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tabDiagnosticReport);
            this.pnlMain.Location = new System.Drawing.Point(0, 55);
            this.pnlMain.Size = new System.Drawing.Size(743, 548);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(743, 57);
            // 
            // gbInformationControlls
            // 
            this.gbInformationControlls.Controls.Add(this.lblParam3);
            this.gbInformationControlls.Controls.Add(this.cboParam2);
            this.gbInformationControlls.Controls.Add(this.pnlTestDeatils);
            this.gbInformationControlls.Controls.Add(this.pnlResultHead);
            this.gbInformationControlls.Location = new System.Drawing.Point(296, 6);
            this.gbInformationControlls.Name = "gbInformationControlls";
            this.gbInformationControlls.Size = new System.Drawing.Size(433, 341);
            this.gbInformationControlls.TabIndex = 9;
            this.gbInformationControlls.TabStop = false;
            this.gbInformationControlls.Text = "Information";
            // 
            // lblParam3
            // 
            this.lblParam3.AutoSize = true;
            this.lblParam3.BackColor = System.Drawing.Color.Transparent;
            this.lblParam3.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblParam3.Location = new System.Drawing.Point(26, 210);
            this.lblParam3.Name = "lblParam3";
            this.lblParam3.Size = new System.Drawing.Size(87, 18);
            this.lblParam3.TabIndex = 25;
            this.lblParam3.Text = "Department :";
            // 
            // cboParam2
            // 
            this.cboParam2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParam2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboParam2.ForeColor = System.Drawing.Color.Blue;
            this.cboParam2.FormattingEnabled = true;
            this.cboParam2.Location = new System.Drawing.Point(119, 206);
            this.cboParam2.Name = "cboParam2";
            this.cboParam2.Size = new System.Drawing.Size(304, 26);
            this.cboParam2.TabIndex = 26;
            // 
            // pnlTestDeatils
            // 
            this.pnlTestDeatils.Controls.Add(this.smartLabel5);
            this.pnlTestDeatils.Controls.Add(this.cboTestMain);
            this.pnlTestDeatils.Controls.Add(this.smartLabel3);
            this.pnlTestDeatils.Controls.Add(this.smartLabel4);
            this.pnlTestDeatils.Controls.Add(this.cboGroup);
            this.pnlTestDeatils.Controls.Add(this.cboDepartment);
            this.pnlTestDeatils.Location = new System.Drawing.Point(7, 16);
            this.pnlTestDeatils.Name = "pnlTestDeatils";
            this.pnlTestDeatils.Size = new System.Drawing.Size(420, 129);
            this.pnlTestDeatils.TabIndex = 13;
            this.pnlTestDeatils.Visible = false;
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(24, 92);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(71, 13);
            this.smartLabel5.TabIndex = 5;
            this.smartLabel5.Text = "Test Main :";
            // 
            // cboTestMain
            // 
            this.cboTestMain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTestMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTestMain.ForeColor = System.Drawing.Color.Blue;
            this.cboTestMain.FormattingEnabled = true;
            this.cboTestMain.Location = new System.Drawing.Point(103, 85);
            this.cboTestMain.Name = "cboTestMain";
            this.cboTestMain.Size = new System.Drawing.Size(304, 26);
            this.cboTestMain.TabIndex = 4;
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(46, 56);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(49, 13);
            this.smartLabel3.TabIndex = 3;
            this.smartLabel3.Text = "Group :";
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(15, 21);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(80, 13);
            this.smartLabel4.TabIndex = 2;
            this.smartLabel4.Text = "Department :";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(101, 47);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(304, 26);
            this.cboGroup.TabIndex = 1;
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(101, 14);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(304, 26);
            this.cboDepartment.TabIndex = 0;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            // 
            // pnlResultHead
            // 
            this.pnlResultHead.Controls.Add(this.smartLabel2);
            this.pnlResultHead.Controls.Add(this.smartLabel1);
            this.pnlResultHead.Controls.Add(this.cboRptGrp);
            this.pnlResultHead.Controls.Add(this.cboRptSec);
            this.pnlResultHead.Location = new System.Drawing.Point(6, 76);
            this.pnlResultHead.Name = "pnlResultHead";
            this.pnlResultHead.Size = new System.Drawing.Size(426, 103);
            this.pnlResultHead.TabIndex = 12;
            this.pnlResultHead.Visible = false;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(20, 56);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(91, 13);
            this.smartLabel2.TabIndex = 3;
            this.smartLabel2.Text = "Report Group :";
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(11, 18);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(100, 13);
            this.smartLabel1.TabIndex = 2;
            this.smartLabel1.Text = "Report Section :";
            // 
            // cboRptGrp
            // 
            this.cboRptGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRptGrp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRptGrp.ForeColor = System.Drawing.Color.Blue;
            this.cboRptGrp.FormattingEnabled = true;
            this.cboRptGrp.Location = new System.Drawing.Point(119, 49);
            this.cboRptGrp.Name = "cboRptGrp";
            this.cboRptGrp.Size = new System.Drawing.Size(304, 26);
            this.cboRptGrp.TabIndex = 1;
            // 
            // cboRptSec
            // 
            this.cboRptSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRptSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRptSec.ForeColor = System.Drawing.Color.Blue;
            this.cboRptSec.FormattingEnabled = true;
            this.cboRptSec.Location = new System.Drawing.Point(119, 14);
            this.cboRptSec.Name = "cboRptSec";
            this.cboRptSec.Size = new System.Drawing.Size(304, 26);
            this.cboRptSec.TabIndex = 0;
            this.cboRptSec.SelectedIndexChanged += new System.EventHandler(this.cboRptSec_SelectedIndexChanged);
            // 
            // cboParam1
            // 
            this.cboParam1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParam1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboParam1.ForeColor = System.Drawing.Color.Blue;
            this.cboParam1.FormattingEnabled = true;
            this.cboParam1.Location = new System.Drawing.Point(235, 620);
            this.cboParam1.Name = "cboParam1";
            this.cboParam1.Size = new System.Drawing.Size(123, 26);
            this.cboParam1.TabIndex = 8;
            this.cboParam1.Visible = false;
            // 
            // lblParam2
            // 
            this.lblParam2.AutoSize = true;
            this.lblParam2.BackColor = System.Drawing.Color.Transparent;
            this.lblParam2.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblParam2.Location = new System.Drawing.Point(186, 622);
            this.lblParam2.Name = "lblParam2";
            this.lblParam2.Size = new System.Drawing.Size(47, 18);
            this.lblParam2.TabIndex = 4;
            this.lblParam2.Text = "Group";
            this.lblParam2.Visible = false;
            // 
            // gbReportOption
            // 
            this.gbReportOption.Controls.Add(this.rdoResHead);
            this.gbReportOption.Controls.Add(this.rdoPanelTest);
            this.gbReportOption.Controls.Add(this.rdoAllTestDet);
            this.gbReportOption.Controls.Add(this.rdoResultHead);
            this.gbReportOption.Controls.Add(this.rdoTestDet);
            this.gbReportOption.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbReportOption.Location = new System.Drawing.Point(3, 3);
            this.gbReportOption.Name = "gbReportOption";
            this.gbReportOption.Size = new System.Drawing.Size(287, 500);
            this.gbReportOption.TabIndex = 7;
            this.gbReportOption.TabStop = false;
            this.gbReportOption.Enter += new System.EventHandler(this.gbReportOption_Enter);
            // 
            // rdoResHead
            // 
            this.rdoResHead.AutoSize = true;
            this.rdoResHead.BackColor = System.Drawing.Color.Transparent;
            this.rdoResHead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoResHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoResHead.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoResHead.ForeColor = System.Drawing.Color.Gray;
            this.rdoResHead.Location = new System.Drawing.Point(8, 115);
            this.rdoResHead.Name = "rdoResHead";
            this.rdoResHead.Size = new System.Drawing.Size(106, 22);
            this.rdoResHead.TabIndex = 25;
            this.rdoResHead.Text = "Result Head";
            this.rdoResHead.UseVisualStyleBackColor = false;
            this.rdoResHead.CheckedChanged += new System.EventHandler(this.rdoResHead_CheckedChanged);
            // 
            // rdoPanelTest
            // 
            this.rdoPanelTest.AutoSize = true;
            this.rdoPanelTest.BackColor = System.Drawing.Color.Transparent;
            this.rdoPanelTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPanelTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoPanelTest.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoPanelTest.ForeColor = System.Drawing.Color.Gray;
            this.rdoPanelTest.Location = new System.Drawing.Point(8, 147);
            this.rdoPanelTest.Name = "rdoPanelTest";
            this.rdoPanelTest.Size = new System.Drawing.Size(139, 22);
            this.rdoPanelTest.TabIndex = 24;
            this.rdoPanelTest.Text = "Test Under Panel";
            this.rdoPanelTest.UseVisualStyleBackColor = false;
            this.rdoPanelTest.CheckedChanged += new System.EventHandler(this.rdoPanelTest_CheckedChanged);
            // 
            // rdoAllTestDet
            // 
            this.rdoAllTestDet.AutoSize = true;
            this.rdoAllTestDet.BackColor = System.Drawing.Color.Transparent;
            this.rdoAllTestDet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoAllTestDet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoAllTestDet.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoAllTestDet.ForeColor = System.Drawing.Color.Gray;
            this.rdoAllTestDet.Location = new System.Drawing.Point(8, 19);
            this.rdoAllTestDet.Name = "rdoAllTestDet";
            this.rdoAllTestDet.Size = new System.Drawing.Size(123, 22);
            this.rdoAllTestDet.TabIndex = 20;
            this.rdoAllTestDet.Text = "All Test Details";
            this.rdoAllTestDet.UseVisualStyleBackColor = false;
            this.rdoAllTestDet.CheckedChanged += new System.EventHandler(this.rdoAllTestDet_CheckedChanged);
            // 
            // rdoResultHead
            // 
            this.rdoResultHead.AutoSize = true;
            this.rdoResultHead.BackColor = System.Drawing.Color.Transparent;
            this.rdoResultHead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoResultHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoResultHead.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoResultHead.ForeColor = System.Drawing.Color.Gray;
            this.rdoResultHead.Location = new System.Drawing.Point(8, 83);
            this.rdoResultHead.Name = "rdoResultHead";
            this.rdoResultHead.Size = new System.Drawing.Size(217, 22);
            this.rdoResultHead.TabIndex = 19;
            this.rdoResultHead.Text = "Result Head With Reff Value";
            this.rdoResultHead.UseVisualStyleBackColor = false;
            this.rdoResultHead.CheckedChanged += new System.EventHandler(this.rdoResultHead_CheckedChanged);
            // 
            // rdoTestDet
            // 
            this.rdoTestDet.AutoSize = true;
            this.rdoTestDet.BackColor = System.Drawing.Color.Transparent;
            this.rdoTestDet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTestDet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoTestDet.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoTestDet.ForeColor = System.Drawing.Color.Gray;
            this.rdoTestDet.Location = new System.Drawing.Point(8, 51);
            this.rdoTestDet.Name = "rdoTestDet";
            this.rdoTestDet.Size = new System.Drawing.Size(165, 22);
            this.rdoTestDet.TabIndex = 14;
            this.rdoTestDet.Text = "Test Details With Fee";
            this.rdoTestDet.UseVisualStyleBackColor = false;
            this.rdoTestDet.CheckedChanged += new System.EventHandler(this.rdoTestDet_CheckedChanged);
            // 
            // tabDiagnosticReport
            // 
            this.tabDiagnosticReport.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabDiagnosticReport.Controls.Add(this.tabSetup);
            this.tabDiagnosticReport.Controls.Add(this.tabCollection);
            this.tabDiagnosticReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabDiagnosticReport.Font = new System.Drawing.Font("Maiandra GD", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabDiagnosticReport.Location = new System.Drawing.Point(-1, 3);
            this.tabDiagnosticReport.Name = "tabDiagnosticReport";
            this.tabDiagnosticReport.SelectedIndex = 0;
            this.tabDiagnosticReport.Size = new System.Drawing.Size(743, 540);
            this.tabDiagnosticReport.TabIndex = 10;
            this.tabDiagnosticReport.SelectedIndexChanged += new System.EventHandler(this.tabDiagnosticReport_SelectedIndexChanged);
            // 
            // tabSetup
            // 
            this.tabSetup.BackColor = System.Drawing.Color.White;
            this.tabSetup.Controls.Add(this.gbReportOption);
            this.tabSetup.Controls.Add(this.gbInformationControlls);
            this.tabSetup.Location = new System.Drawing.Point(4, 31);
            this.tabSetup.Name = "tabSetup";
            this.tabSetup.Padding = new System.Windows.Forms.Padding(3);
            this.tabSetup.Size = new System.Drawing.Size(735, 505);
            this.tabSetup.TabIndex = 0;
            this.tabSetup.Text = "                Setup Related Report            ";
            // 
            // tabCollection
            // 
            this.tabCollection.BackColor = System.Drawing.Color.White;
            this.tabCollection.Controls.Add(this.lblTicketType);
            this.tabCollection.Controls.Add(this.cboTicketType);
            this.tabCollection.Controls.Add(this.gbDateRange);
            this.tabCollection.Controls.Add(this.lblUserID);
            this.tabCollection.Controls.Add(this.txtUserID);
            this.tabCollection.Controls.Add(this.rdoUserWise);
            this.tabCollection.Controls.Add(this.rdoAll);
            this.tabCollection.Controls.Add(this.lblEmpID);
            this.tabCollection.Controls.Add(this.txtEmpID);
            this.tabCollection.Controls.Add(this.txtParam1);
            this.tabCollection.Controls.Add(this.lblParam1);
            this.tabCollection.Controls.Add(this.groupBox2);
            this.tabCollection.Location = new System.Drawing.Point(4, 31);
            this.tabCollection.Name = "tabCollection";
            this.tabCollection.Padding = new System.Windows.Forms.Padding(3);
            this.tabCollection.Size = new System.Drawing.Size(735, 505);
            this.tabCollection.TabIndex = 1;
            this.tabCollection.Text = "               Collection Related Report         ";
            // 
            // lblTicketType
            // 
            this.lblTicketType.AutoSize = true;
            this.lblTicketType.BackColor = System.Drawing.Color.Transparent;
            this.lblTicketType.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTicketType.Location = new System.Drawing.Point(289, 86);
            this.lblTicketType.Name = "lblTicketType";
            this.lblTicketType.Size = new System.Drawing.Size(120, 18);
            this.lblTicketType.TabIndex = 39;
            this.lblTicketType.Text = "Prescription Type :";
            // 
            // cboTicketType
            // 
            this.cboTicketType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboTicketType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTicketType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTicketType.ForeColor = System.Drawing.Color.Blue;
            this.cboTicketType.FormattingEnabled = true;
            this.cboTicketType.Location = new System.Drawing.Point(413, 86);
            this.cboTicketType.Name = "cboTicketType";
            this.cboTicketType.Size = new System.Drawing.Size(274, 26);
            this.cboTicketType.TabIndex = 38;
            // 
            // gbDateRange
            // 
            this.gbDateRange.Controls.Add(this.cboDateType);
            this.gbDateRange.Controls.Add(this.lvlDate);
            this.gbDateRange.Controls.Add(this.lvlStartDate);
            this.gbDateRange.Controls.Add(this.lvlEndDate);
            this.gbDateRange.Controls.Add(this.dtEndDate);
            this.gbDateRange.Controls.Add(this.dtStartDate);
            this.gbDateRange.Location = new System.Drawing.Point(289, 358);
            this.gbDateRange.Name = "gbDateRange";
            this.gbDateRange.Size = new System.Drawing.Size(442, 141);
            this.gbDateRange.TabIndex = 31;
            this.gbDateRange.TabStop = false;
            this.gbDateRange.Text = "DateRange";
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
            "Last One Year"});
            this.cboDateType.Location = new System.Drawing.Point(114, 29);
            this.cboDateType.Name = "cboDateType";
            this.cboDateType.Size = new System.Drawing.Size(300, 26);
            this.cboDateType.TabIndex = 5;
            this.cboDateType.SelectedIndexChanged += new System.EventHandler(this.cboDateType_SelectedIndexChanged);
            // 
            // lvlDate
            // 
            this.lvlDate.AutoSize = true;
            this.lvlDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlDate.Location = new System.Drawing.Point(16, 33);
            this.lvlDate.Name = "lvlDate";
            this.lvlDate.Size = new System.Drawing.Size(78, 18);
            this.lvlDate.TabIndex = 4;
            this.lvlDate.Text = "Date Range";
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(31, 73);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(68, 18);
            this.lvlStartDate.TabIndex = 2;
            this.lvlStartDate.Text = "Start Date";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(232, 73);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(64, 18);
            this.lvlEndDate.TabIndex = 3;
            this.lvlEndDate.Text = "End Date";
            // 
            // dtEndDate
            // 
            this.dtEndDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtEndDate.Location = new System.Drawing.Point(302, 73);
            this.dtEndDate.Mask = "00/00/0000";
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(112, 24);
            this.dtEndDate.TabIndex = 1;
            this.dtEndDate.ValidatingType = typeof(System.DateTime);
            // 
            // dtStartDate
            // 
            this.dtStartDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtStartDate.Location = new System.Drawing.Point(113, 73);
            this.dtStartDate.Mask = "00/00/0000";
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(112, 24);
            this.dtStartDate.TabIndex = 0;
            this.dtStartDate.ValidatingType = typeof(System.DateTime);
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblUserID.Location = new System.Drawing.Point(582, 307);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(54, 13);
            this.lblUserID.TabIndex = 30;
            this.lblUserID.Text = "User ID:";
            // 
            // txtUserID
            // 
            this.txtUserID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserID.Location = new System.Drawing.Point(583, 326);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(120, 24);
            this.txtUserID.TabIndex = 29;
            // 
            // rdoUserWise
            // 
            this.rdoUserWise.AutoSize = true;
            this.rdoUserWise.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoUserWise.ForeColor = System.Drawing.Color.Gray;
            this.rdoUserWise.Location = new System.Drawing.Point(480, 326);
            this.rdoUserWise.Name = "rdoUserWise";
            this.rdoUserWise.Size = new System.Drawing.Size(93, 22);
            this.rdoUserWise.TabIndex = 28;
            this.rdoUserWise.TabStop = true;
            this.rdoUserWise.Text = "User Wise";
            this.rdoUserWise.UseVisualStyleBackColor = true;
            this.rdoUserWise.Visible = false;
            this.rdoUserWise.CheckedChanged += new System.EventHandler(this.rdoUserWise_CheckedChanged);
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoAll.ForeColor = System.Drawing.Color.Gray;
            this.rdoAll.Location = new System.Drawing.Point(402, 326);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(44, 22);
            this.rdoAll.TabIndex = 27;
            this.rdoAll.TabStop = true;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            this.rdoAll.Visible = false;
            this.rdoAll.CheckedChanged += new System.EventHandler(this.rdoAll_CheckedChanged);
            // 
            // lblEmpID
            // 
            this.lblEmpID.AutoSize = true;
            this.lblEmpID.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpID.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmpID.Location = new System.Drawing.Point(324, 53);
            this.lblEmpID.Name = "lblEmpID";
            this.lblEmpID.Size = new System.Drawing.Size(61, 18);
            this.lblEmpID.TabIndex = 26;
            this.lblEmpID.Text = "Emp ID :";
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(184)))), ((int)(((byte)(133)))));
            this.txtEmpID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtEmpID.Location = new System.Drawing.Point(391, 52);
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.ReadOnly = true;
            this.txtEmpID.Size = new System.Drawing.Size(157, 24);
            this.txtEmpID.TabIndex = 25;
            this.txtEmpID.TabStop = false;
            // 
            // txtParam1
            // 
            this.txtParam1.BackColor = System.Drawing.Color.LightYellow;
            this.txtParam1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtParam1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold);
            this.txtParam1.Location = new System.Drawing.Point(391, 15);
            this.txtParam1.Name = "txtParam1";
            this.txtParam1.Size = new System.Drawing.Size(274, 24);
            this.txtParam1.TabIndex = 23;
            // 
            // lblParam1
            // 
            this.lblParam1.AutoSize = true;
            this.lblParam1.BackColor = System.Drawing.Color.Transparent;
            this.lblParam1.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblParam1.Location = new System.Drawing.Point(286, 15);
            this.lblParam1.Name = "lblParam1";
            this.lblParam1.Size = new System.Drawing.Size(104, 18);
            this.lblParam1.TabIndex = 21;
            this.lblParam1.Text = "Money Receipt :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdoDoctorWiseCollSum);
            this.groupBox2.Controls.Add(this.rdoDoctorWiseCollDet);
            this.groupBox2.Controls.Add(this.rdoTestCancelMRReport);
            this.groupBox2.Controls.Add(this.rdoRefundMRReport);
            this.groupBox2.Controls.Add(this.rdoRefundMR);
            this.groupBox2.Controls.Add(this.rdoVoucher);
            this.groupBox2.Controls.Add(this.rdoUserWiseCollection);
            this.groupBox2.Controls.Add(this.rdoTotalColl);
            this.groupBox2.Controls.Add(this.rdoDueList);
            this.groupBox2.Controls.Add(this.rdoDuePayment);
            this.groupBox2.Controls.Add(this.rdoMoneyReceipt);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(-2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(285, 500);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            // 
            // rdoDoctorWiseCollSum
            // 
            this.rdoDoctorWiseCollSum.AutoSize = true;
            this.rdoDoctorWiseCollSum.BackColor = System.Drawing.Color.Transparent;
            this.rdoDoctorWiseCollSum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDoctorWiseCollSum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoDoctorWiseCollSum.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoDoctorWiseCollSum.ForeColor = System.Drawing.Color.Gray;
            this.rdoDoctorWiseCollSum.Location = new System.Drawing.Point(8, 120);
            this.rdoDoctorWiseCollSum.Name = "rdoDoctorWiseCollSum";
            this.rdoDoctorWiseCollSum.Size = new System.Drawing.Size(247, 22);
            this.rdoDoctorWiseCollSum.TabIndex = 34;
            this.rdoDoctorWiseCollSum.Text = "Doctor Wise Collection Summary";
            this.rdoDoctorWiseCollSum.UseVisualStyleBackColor = false;
            this.rdoDoctorWiseCollSum.CheckedChanged += new System.EventHandler(this.rdoDoctorWiseCollSum_CheckedChanged);
            // 
            // rdoDoctorWiseCollDet
            // 
            this.rdoDoctorWiseCollDet.AutoSize = true;
            this.rdoDoctorWiseCollDet.BackColor = System.Drawing.Color.Transparent;
            this.rdoDoctorWiseCollDet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDoctorWiseCollDet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoDoctorWiseCollDet.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoDoctorWiseCollDet.ForeColor = System.Drawing.Color.Gray;
            this.rdoDoctorWiseCollDet.Location = new System.Drawing.Point(8, 86);
            this.rdoDoctorWiseCollDet.Name = "rdoDoctorWiseCollDet";
            this.rdoDoctorWiseCollDet.Size = new System.Drawing.Size(225, 22);
            this.rdoDoctorWiseCollDet.TabIndex = 33;
            this.rdoDoctorWiseCollDet.Text = "Doctor Wise Collection Details";
            this.rdoDoctorWiseCollDet.UseVisualStyleBackColor = false;
            this.rdoDoctorWiseCollDet.CheckedChanged += new System.EventHandler(this.rdoDoctorWiseCollDet_CheckedChanged);
            // 
            // rdoTestCancelMRReport
            // 
            this.rdoTestCancelMRReport.AutoSize = true;
            this.rdoTestCancelMRReport.BackColor = System.Drawing.Color.Transparent;
            this.rdoTestCancelMRReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTestCancelMRReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoTestCancelMRReport.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoTestCancelMRReport.ForeColor = System.Drawing.Color.Gray;
            this.rdoTestCancelMRReport.Location = new System.Drawing.Point(8, 256);
            this.rdoTestCancelMRReport.Name = "rdoTestCancelMRReport";
            this.rdoTestCancelMRReport.Size = new System.Drawing.Size(226, 22);
            this.rdoTestCancelMRReport.TabIndex = 32;
            this.rdoTestCancelMRReport.Text = "All Test Cancel Money Receipt";
            this.rdoTestCancelMRReport.UseVisualStyleBackColor = false;
            this.rdoTestCancelMRReport.CheckedChanged += new System.EventHandler(this.rdoTestCancelMRReport_CheckedChanged);
            this.rdoTestCancelMRReport.Click += new System.EventHandler(this.rdoTestCancelMRReport_Click);
            // 
            // rdoRefundMRReport
            // 
            this.rdoRefundMRReport.AutoSize = true;
            this.rdoRefundMRReport.BackColor = System.Drawing.Color.Transparent;
            this.rdoRefundMRReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoRefundMRReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoRefundMRReport.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoRefundMRReport.ForeColor = System.Drawing.Color.Gray;
            this.rdoRefundMRReport.Location = new System.Drawing.Point(8, 222);
            this.rdoRefundMRReport.Name = "rdoRefundMRReport";
            this.rdoRefundMRReport.Size = new System.Drawing.Size(199, 22);
            this.rdoRefundMRReport.TabIndex = 31;
            this.rdoRefundMRReport.Text = "All Refund Money Receipt";
            this.rdoRefundMRReport.UseVisualStyleBackColor = false;
            this.rdoRefundMRReport.CheckedChanged += new System.EventHandler(this.rdoRefundMRReport_CheckedChanged);
            this.rdoRefundMRReport.Click += new System.EventHandler(this.rdoRefundMRReport_Click);
            // 
            // rdoRefundMR
            // 
            this.rdoRefundMR.AutoSize = true;
            this.rdoRefundMR.BackColor = System.Drawing.Color.Transparent;
            this.rdoRefundMR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoRefundMR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoRefundMR.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoRefundMR.ForeColor = System.Drawing.Color.Gray;
            this.rdoRefundMR.Location = new System.Drawing.Point(8, 358);
            this.rdoRefundMR.Name = "rdoRefundMR";
            this.rdoRefundMR.Size = new System.Drawing.Size(157, 22);
            this.rdoRefundMR.TabIndex = 30;
            this.rdoRefundMR.Text = "Refund MR Reprint";
            this.rdoRefundMR.UseVisualStyleBackColor = false;
            this.rdoRefundMR.CheckedChanged += new System.EventHandler(this.rdoRefundMR_CheckedChanged);
            // 
            // rdoVoucher
            // 
            this.rdoVoucher.AutoSize = true;
            this.rdoVoucher.BackColor = System.Drawing.Color.Transparent;
            this.rdoVoucher.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoVoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoVoucher.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoVoucher.ForeColor = System.Drawing.Color.Gray;
            this.rdoVoucher.Location = new System.Drawing.Point(8, 188);
            this.rdoVoucher.Name = "rdoVoucher";
            this.rdoVoucher.Size = new System.Drawing.Size(203, 22);
            this.rdoVoucher.TabIndex = 29;
            this.rdoVoucher.Text = "Integreted Voucher Report";
            this.rdoVoucher.UseVisualStyleBackColor = false;
            this.rdoVoucher.CheckedChanged += new System.EventHandler(this.rdoVoucher_CheckedChanged);
            this.rdoVoucher.Click += new System.EventHandler(this.rdoVoucher_Click);
            // 
            // rdoUserWiseCollection
            // 
            this.rdoUserWiseCollection.AutoSize = true;
            this.rdoUserWiseCollection.BackColor = System.Drawing.Color.Transparent;
            this.rdoUserWiseCollection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoUserWiseCollection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoUserWiseCollection.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoUserWiseCollection.ForeColor = System.Drawing.Color.Gray;
            this.rdoUserWiseCollection.Location = new System.Drawing.Point(8, 52);
            this.rdoUserWiseCollection.Name = "rdoUserWiseCollection";
            this.rdoUserWiseCollection.Size = new System.Drawing.Size(162, 22);
            this.rdoUserWiseCollection.TabIndex = 28;
            this.rdoUserWiseCollection.Text = "User Wise Collection";
            this.rdoUserWiseCollection.UseVisualStyleBackColor = false;
            this.rdoUserWiseCollection.CheckedChanged += new System.EventHandler(this.rdoUserWiseCollection_CheckedChanged);
            this.rdoUserWiseCollection.Click += new System.EventHandler(this.rdoUserWiseCollection_Click);
            // 
            // rdoTotalColl
            // 
            this.rdoTotalColl.AutoSize = true;
            this.rdoTotalColl.BackColor = System.Drawing.Color.Transparent;
            this.rdoTotalColl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTotalColl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoTotalColl.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoTotalColl.ForeColor = System.Drawing.Color.Gray;
            this.rdoTotalColl.Location = new System.Drawing.Point(8, 18);
            this.rdoTotalColl.Name = "rdoTotalColl";
            this.rdoTotalColl.Size = new System.Drawing.Size(129, 22);
            this.rdoTotalColl.TabIndex = 27;
            this.rdoTotalColl.Text = "Total Collection";
            this.rdoTotalColl.UseVisualStyleBackColor = false;
            this.rdoTotalColl.CheckedChanged += new System.EventHandler(this.rdoTotalColl_CheckedChanged);
            // 
            // rdoDueList
            // 
            this.rdoDueList.AutoSize = true;
            this.rdoDueList.BackColor = System.Drawing.Color.Transparent;
            this.rdoDueList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDueList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoDueList.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoDueList.ForeColor = System.Drawing.Color.Gray;
            this.rdoDueList.Location = new System.Drawing.Point(8, 154);
            this.rdoDueList.Name = "rdoDueList";
            this.rdoDueList.Size = new System.Drawing.Size(80, 22);
            this.rdoDueList.TabIndex = 26;
            this.rdoDueList.Text = "Due List";
            this.rdoDueList.UseVisualStyleBackColor = false;
            this.rdoDueList.CheckedChanged += new System.EventHandler(this.rdoDueList_CheckedChanged);
            // 
            // rdoDuePayment
            // 
            this.rdoDuePayment.AutoSize = true;
            this.rdoDuePayment.BackColor = System.Drawing.Color.Transparent;
            this.rdoDuePayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDuePayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoDuePayment.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoDuePayment.ForeColor = System.Drawing.Color.Gray;
            this.rdoDuePayment.Location = new System.Drawing.Point(8, 324);
            this.rdoDuePayment.Name = "rdoDuePayment";
            this.rdoDuePayment.Size = new System.Drawing.Size(199, 22);
            this.rdoDuePayment.TabIndex = 25;
            this.rdoDuePayment.Text = "Due Payment MR Reprint";
            this.rdoDuePayment.UseVisualStyleBackColor = false;
            this.rdoDuePayment.CheckedChanged += new System.EventHandler(this.rdoDuePayment_CheckedChanged);
            // 
            // rdoMoneyReceipt
            // 
            this.rdoMoneyReceipt.AutoSize = true;
            this.rdoMoneyReceipt.BackColor = System.Drawing.Color.Transparent;
            this.rdoMoneyReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoMoneyReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoMoneyReceipt.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoMoneyReceipt.ForeColor = System.Drawing.Color.Gray;
            this.rdoMoneyReceipt.Location = new System.Drawing.Point(8, 290);
            this.rdoMoneyReceipt.Name = "rdoMoneyReceipt";
            this.rdoMoneyReceipt.Size = new System.Drawing.Size(178, 22);
            this.rdoMoneyReceipt.TabIndex = 24;
            this.rdoMoneyReceipt.Text = "Money Receipt Reprint";
            this.rdoMoneyReceipt.UseVisualStyleBackColor = false;
            this.rdoMoneyReceipt.CheckedChanged += new System.EventHandler(this.rdoMoneyReceipt_CheckedChanged);
            // 
            // frmDMSReportManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(743, 676);
            this.Controls.Add(this.cboParam1);
            this.Controls.Add(this.lblParam2);
            this.Name = "frmDMSReportManager";
            this.Load += new System.EventHandler(this.frmDMSReportManager_Load);
            this.Controls.SetChildIndex(this.lblParam2, 0);
            this.Controls.SetChildIndex(this.cboParam1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.gbInformationControlls.ResumeLayout(false);
            this.gbInformationControlls.PerformLayout();
            this.pnlTestDeatils.ResumeLayout(false);
            this.pnlTestDeatils.PerformLayout();
            this.pnlResultHead.ResumeLayout(false);
            this.pnlResultHead.PerformLayout();
            this.gbReportOption.ResumeLayout(false);
            this.gbReportOption.PerformLayout();
            this.tabDiagnosticReport.ResumeLayout(false);
            this.tabSetup.ResumeLayout(false);
            this.tabCollection.ResumeLayout(false);
            this.tabCollection.PerformLayout();
            this.gbDateRange.ResumeLayout(false);
            this.gbDateRange.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbInformationControlls;
        private AtiqsControlLibrary.SmartLabel lblParam2;
        private System.Windows.Forms.GroupBox gbReportOption;
        private AtiqsControlLibrary.SmartRadioButton rdoTestDetails;
        private AtiqsControlLibrary.SmartRadioButton rdoTestDet;
        private AtiqsControlLibrary.SmartComboBox cboParam1;
        private AtiqsControlLibrary.SmartRadioButton rdoResultHead;
        private System.Windows.Forms.Panel pnlResultHead;
        private AtiqsControlLibrary.SmartComboBox cboRptSec;
        private AtiqsControlLibrary.SmartComboBox cboRptGrp;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartRadioButton rdoAllTestDet;
        private System.Windows.Forms.Panel pnlTestDeatils;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartComboBox cboGroup;
        private AtiqsControlLibrary.SmartComboBox cboDepartment;
        private AtiqsControlLibrary.SmartComboBox cboTestMain;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartRadioButton rdoPanelTest;
        private AtiqsControlLibrary.SmartRadioButton rdoResHead;
        private AtiqsControlLibrary.SmartTab tabDiagnosticReport;
        private System.Windows.Forms.TabPage tabSetup;
        private System.Windows.Forms.TabPage tabCollection;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartLabel lblEmpID;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtEmpID;
        private AtiqsControlLibrary.SmartTextBox txtParam1;
        private AtiqsControlLibrary.SmartLabel lblParam1;
        private AtiqsControlLibrary.SmartRadioButton rdoRefundMR;
        private AtiqsControlLibrary.SmartRadioButton rdoVoucher;
        private AtiqsControlLibrary.SmartRadioButton rdoUserWiseCollection;
        private AtiqsControlLibrary.SmartRadioButton rdoTotalColl;
        private AtiqsControlLibrary.SmartRadioButton rdoDueList;
        private AtiqsControlLibrary.SmartRadioButton rdoDuePayment;
        private AtiqsControlLibrary.SmartRadioButton rdoMoneyReceipt;
        private AtiqsControlLibrary.SmartComboBox cboParam2;
        private AtiqsControlLibrary.SmartLabel lblParam3;
        private AtiqsControlLibrary.SmartTextBox txtUserID;
        private AtiqsControlLibrary.SmartRadioButton rdoUserWise;
        private AtiqsControlLibrary.SmartRadioButton rdoAll;
        private AtiqsControlLibrary.SmartLabel lblUserID;
        private System.Windows.Forms.GroupBox gbDateRange;
        private AtiqsControlLibrary.SmartComboBox cboDateType;
        private AtiqsControlLibrary.SmartLabel lvlDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtStartDate;
        private AtiqsControlLibrary.SmartRadioButton rdoTestCancelMRReport;
        private AtiqsControlLibrary.SmartRadioButton rdoRefundMRReport;
        private AtiqsControlLibrary.SmartRadioButton rdoDoctorWiseCollDet;
        private AtiqsControlLibrary.SmartRadioButton rdoDoctorWiseCollSum;
        private AtiqsControlLibrary.SmartLabel lblTicketType;
        private AtiqsControlLibrary.SmartComboBox cboTicketType;
    }
}
