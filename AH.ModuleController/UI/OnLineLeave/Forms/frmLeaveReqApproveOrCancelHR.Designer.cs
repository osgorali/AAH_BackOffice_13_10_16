namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    partial class frmLeaveReqApproveOrCancelHR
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvLeaveList = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnShowReport = new System.Windows.Forms.Button();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartment = new AtiqsControlLibrary.SmartComboBox();
            this.cboUnit = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.txtSearchEmp = new AtiqsControlLibrary.SmartTextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cboDeptGrp = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboDeptType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.panel18 = new System.Windows.Forms.Panel();
            this.rdoByEmpID = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoByUnit = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoByDept = new AtiqsControlLibrary.SmartRadioButton();
            this.rdoAll = new AtiqsControlLibrary.SmartRadioButton();
            this.grpLeaveCancelInfo = new System.Windows.Forms.GroupBox();
            this.btnDontCancel = new System.Windows.Forms.Button();
            this.btnLeaveCancel = new System.Windows.Forms.Button();
            this.smartLabel43 = new AtiqsControlLibrary.SmartLabel();
            this.txtLvCnclRsn = new AtiqsControlLibrary.SmartTextBox();
            this.tabLvNAttn = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvAttnAppList = new System.Windows.Forms.DataGridView();
            this.grpAttnCancelInfo = new System.Windows.Forms.GroupBox();
            this.btnDoNotAccptAttn = new System.Windows.Forms.Button();
            this.btnAttnCancel = new System.Windows.Forms.Button();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.txtAttnCnclRsn = new AtiqsControlLibrary.SmartTextBox();
            this.lblType = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaveList)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.grpLeaveCancelInfo.SuspendLayout();
            this.tabLvNAttn.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttnAppList)).BeginInit();
            this.grpAttnCancelInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(602, 9);
            this.frmLabel.Size = new System.Drawing.Size(578, 33);
            this.frmLabel.Text = "Leave and Attendance Request Approve/ Reject";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.MintCream;
            this.pnlMain.Controls.Add(this.tabLvNAttn);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(1814, 785);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1814, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(28, 844);
            this.btnEdit.Size = new System.Drawing.Size(5, 5);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(14, 844);
            this.btnSave.Size = new System.Drawing.Size(5, 5);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(40, 844);
            this.btnDelete.Size = new System.Drawing.Size(5, 5);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(3, 844);
            this.btnNew.Size = new System.Drawing.Size(5, 5);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(70, 844);
            this.btnClose.Size = new System.Drawing.Size(5, 5);
            this.btnClose.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(55, 844);
            this.btnPrint.Size = new System.Drawing.Size(5, 5);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 850);
            this.groupBox1.Size = new System.Drawing.Size(1814, 25);
            // 
            // dgvLeaveList
            // 
            this.dgvLeaveList.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeaveList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeaveList.DefaultCellStyle = dataGridViewCellStyle17;
            this.dgvLeaveList.Location = new System.Drawing.Point(1, 1);
            this.dgvLeaveList.Name = "dgvLeaveList";
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeaveList.RowsDefaultCellStyle = dataGridViewCellStyle18;
            this.dgvLeaveList.Size = new System.Drawing.Size(1803, 675);
            this.dgvLeaveList.TabIndex = 249;
            this.dgvLeaveList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeaveList_CellClick);
            this.dgvLeaveList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeaveList_CellContentClick);
            this.dgvLeaveList.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvLeaveList_CellValidating);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblType);
            this.groupBox2.Controls.Add(this.btnShowReport);
            this.groupBox2.Controls.Add(this.dtpEndDate);
            this.groupBox2.Controls.Add(this.dtpStartDate);
            this.groupBox2.Controls.Add(this.smartLabel6);
            this.groupBox2.Controls.Add(this.lvlStartDate);
            this.groupBox2.Controls.Add(this.panel3);
            this.groupBox2.Controls.Add(this.lvlEndDate);
            this.groupBox2.Controls.Add(this.smartLabel5);
            this.groupBox2.Controls.Add(this.cboDepartment);
            this.groupBox2.Controls.Add(this.cboUnit);
            this.groupBox2.Controls.Add(this.smartLabel2);
            this.groupBox2.Controls.Add(this.smartLabel3);
            this.groupBox2.Controls.Add(this.txtSearchEmp);
            this.groupBox2.Controls.Add(this.panel2);
            this.groupBox2.Controls.Add(this.cboDeptGrp);
            this.groupBox2.Controls.Add(this.smartLabel1);
            this.groupBox2.Controls.Add(this.cboDeptType);
            this.groupBox2.Controls.Add(this.smartLabel4);
            this.groupBox2.Controls.Add(this.panel18);
            this.groupBox2.Controls.Add(this.rdoByEmpID);
            this.groupBox2.Controls.Add(this.rdoByUnit);
            this.groupBox2.Controls.Add(this.rdoByDept);
            this.groupBox2.Controls.Add(this.rdoAll);
            this.groupBox2.Location = new System.Drawing.Point(3, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1807, 75);
            this.groupBox2.TabIndex = 250;
            this.groupBox2.TabStop = false;
            // 
            // btnShowReport
            // 
            this.btnShowReport.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnShowReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowReport.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnShowReport.Location = new System.Drawing.Point(1713, 29);
            this.btnShowReport.Name = "btnShowReport";
            this.btnShowReport.Size = new System.Drawing.Size(75, 29);
            this.btnShowReport.TabIndex = 299;
            this.btnShowReport.Text = "Show";
            this.btnShowReport.UseVisualStyleBackColor = false;
            this.btnShowReport.Click += new System.EventHandler(this.btnShowReport_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(1586, 32);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(110, 26);
            this.dtpEndDate.TabIndex = 298;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(1445, 32);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(110, 26);
            this.dtpStartDate.TabIndex = 297;
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.ForeColor = System.Drawing.Color.Firebrick;
            this.smartLabel6.Location = new System.Drawing.Point(1404, 11);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(128, 16);
            this.smartLabel6.TabIndex = 284;
            this.smartLabel6.Text = "Report Date Range";
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(1402, 37);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(36, 15);
            this.lvlStartDate.TabIndex = 2;
            this.lvlStartDate.Text = "From";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel3.Location = new System.Drawing.Point(1395, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(3, 68);
            this.panel3.TabIndex = 283;
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(1563, 36);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(20, 15);
            this.lvlEndDate.TabIndex = 3;
            this.lvlEndDate.Text = "To";
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(1259, 17);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(96, 16);
            this.smartLabel5.TabIndex = 282;
            this.smartLabel5.Text = "Employee ID :";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.DropDownWidth = 185;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(701, 37);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(181, 26);
            this.cboDepartment.TabIndex = 278;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.DropDownWidth = 186;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.ForeColor = System.Drawing.Color.Blue;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(892, 37);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(242, 26);
            this.cboUnit.TabIndex = 279;
            this.cboUnit.SelectedIndexChanged += new System.EventHandler(this.cboUnit_SelectedIndexChanged);
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(707, 17);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(90, 16);
            this.smartLabel2.TabIndex = 280;
            this.smartLabel2.Text = "Department :";
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(895, 17);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(45, 16);
            this.smartLabel3.TabIndex = 281;
            this.smartLabel3.Text = "Unit  :";
            // 
            // txtSearchEmp
            // 
            this.txtSearchEmp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchEmp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchEmp.Location = new System.Drawing.Point(1256, 39);
            this.txtSearchEmp.Name = "txtSearchEmp";
            this.txtSearchEmp.Size = new System.Drawing.Size(131, 24);
            this.txtSearchEmp.TabIndex = 277;
            this.txtSearchEmp.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearchEmp_KeyUp);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel2.Location = new System.Drawing.Point(1147, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(3, 68);
            this.panel2.TabIndex = 276;
            // 
            // cboDeptGrp
            // 
            this.cboDeptGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptGrp.DropDownWidth = 184;
            this.cboDeptGrp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptGrp.ForeColor = System.Drawing.Color.Blue;
            this.cboDeptGrp.FormattingEnabled = true;
            this.cboDeptGrp.Location = new System.Drawing.Point(483, 37);
            this.cboDeptGrp.Name = "cboDeptGrp";
            this.cboDeptGrp.Size = new System.Drawing.Size(208, 26);
            this.cboDeptGrp.TabIndex = 273;
            this.cboDeptGrp.SelectedIndexChanged += new System.EventHandler(this.cboDeptGrp_SelectedIndexChanged);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(490, 17);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(133, 16);
            this.smartLabel1.TabIndex = 275;
            this.smartLabel1.Text = "Department Group :";
            // 
            // cboDeptType
            // 
            this.cboDeptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptType.ForeColor = System.Drawing.Color.Blue;
            this.cboDeptType.FormattingEnabled = true;
            this.cboDeptType.Location = new System.Drawing.Point(289, 37);
            this.cboDeptType.Name = "cboDeptType";
            this.cboDeptType.Size = new System.Drawing.Size(183, 26);
            this.cboDeptType.TabIndex = 272;
            this.cboDeptType.SelectedIndexChanged += new System.EventHandler(this.cboDeptType_SelectedIndexChanged);
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(292, 17);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(124, 16);
            this.smartLabel4.TabIndex = 274;
            this.smartLabel4.Text = "Department Type :";
            // 
            // panel18
            // 
            this.panel18.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel18.Location = new System.Drawing.Point(69, 5);
            this.panel18.Name = "panel18";
            this.panel18.Size = new System.Drawing.Size(3, 68);
            this.panel18.TabIndex = 271;
            // 
            // rdoByEmpID
            // 
            this.rdoByEmpID.AutoSize = true;
            this.rdoByEmpID.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoByEmpID.ForeColor = System.Drawing.Color.Gray;
            this.rdoByEmpID.Location = new System.Drawing.Point(1160, 29);
            this.rdoByEmpID.Name = "rdoByEmpID";
            this.rdoByEmpID.Size = new System.Drawing.Size(95, 22);
            this.rdoByEmpID.TabIndex = 3;
            this.rdoByEmpID.TabStop = true;
            this.rdoByEmpID.Text = "Individual";
            this.rdoByEmpID.UseVisualStyleBackColor = true;
            this.rdoByEmpID.CheckedChanged += new System.EventHandler(this.rdoByEmpID_CheckedChanged);
            // 
            // rdoByUnit
            // 
            this.rdoByUnit.AutoSize = true;
            this.rdoByUnit.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoByUnit.ForeColor = System.Drawing.Color.Gray;
            this.rdoByUnit.Location = new System.Drawing.Point(205, 29);
            this.rdoByUnit.Name = "rdoByUnit";
            this.rdoByUnit.Size = new System.Drawing.Size(56, 22);
            this.rdoByUnit.TabIndex = 2;
            this.rdoByUnit.TabStop = true;
            this.rdoByUnit.Text = "Unit";
            this.rdoByUnit.UseVisualStyleBackColor = true;
            this.rdoByUnit.CheckedChanged += new System.EventHandler(this.rdoByUnit_CheckedChanged);
            // 
            // rdoByDept
            // 
            this.rdoByDept.AutoSize = true;
            this.rdoByDept.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoByDept.ForeColor = System.Drawing.Color.Gray;
            this.rdoByDept.Location = new System.Drawing.Point(77, 29);
            this.rdoByDept.Name = "rdoByDept";
            this.rdoByDept.Size = new System.Drawing.Size(110, 22);
            this.rdoByDept.TabIndex = 1;
            this.rdoByDept.TabStop = true;
            this.rdoByDept.Text = "Department ";
            this.rdoByDept.UseVisualStyleBackColor = true;
            this.rdoByDept.CheckedChanged += new System.EventHandler(this.rdoByDept_CheckedChanged);
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Font = new System.Drawing.Font("Georgia", 11F);
            this.rdoAll.ForeColor = System.Drawing.Color.Gray;
            this.rdoAll.Location = new System.Drawing.Point(7, 29);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(44, 22);
            this.rdoAll.TabIndex = 0;
            this.rdoAll.TabStop = true;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            this.rdoAll.CheckedChanged += new System.EventHandler(this.rdoAll_CheckedChanged);
            // 
            // grpLeaveCancelInfo
            // 
            this.grpLeaveCancelInfo.BackColor = System.Drawing.Color.SeaShell;
            this.grpLeaveCancelInfo.Controls.Add(this.btnDontCancel);
            this.grpLeaveCancelInfo.Controls.Add(this.btnLeaveCancel);
            this.grpLeaveCancelInfo.Controls.Add(this.smartLabel43);
            this.grpLeaveCancelInfo.Controls.Add(this.txtLvCnclRsn);
            this.grpLeaveCancelInfo.Location = new System.Drawing.Point(1348, 6);
            this.grpLeaveCancelInfo.Name = "grpLeaveCancelInfo";
            this.grpLeaveCancelInfo.Size = new System.Drawing.Size(425, 168);
            this.grpLeaveCancelInfo.TabIndex = 251;
            this.grpLeaveCancelInfo.TabStop = false;
            // 
            // btnDontCancel
            // 
            this.btnDontCancel.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDontCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDontCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDontCancel.ForeColor = System.Drawing.Color.White;
            this.btnDontCancel.Location = new System.Drawing.Point(2, 133);
            this.btnDontCancel.Name = "btnDontCancel";
            this.btnDontCancel.Size = new System.Drawing.Size(134, 29);
            this.btnDontCancel.TabIndex = 225;
            this.btnDontCancel.Text = "Do not Reject";
            this.btnDontCancel.UseVisualStyleBackColor = false;
            this.btnDontCancel.Click += new System.EventHandler(this.btnDontCancel_Click);
            // 
            // btnLeaveCancel
            // 
            this.btnLeaveCancel.BackColor = System.Drawing.Color.SeaGreen;
            this.btnLeaveCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeaveCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeaveCancel.ForeColor = System.Drawing.Color.White;
            this.btnLeaveCancel.Location = new System.Drawing.Point(340, 133);
            this.btnLeaveCancel.Name = "btnLeaveCancel";
            this.btnLeaveCancel.Size = new System.Drawing.Size(80, 29);
            this.btnLeaveCancel.TabIndex = 208;
            this.btnLeaveCancel.Text = "Confirm";
            this.btnLeaveCancel.UseVisualStyleBackColor = false;
            this.btnLeaveCancel.Click += new System.EventHandler(this.btnLeaveCancel_Click);
            // 
            // smartLabel43
            // 
            this.smartLabel43.AutoSize = true;
            this.smartLabel43.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel43.Location = new System.Drawing.Point(5, 12);
            this.smartLabel43.Name = "smartLabel43";
            this.smartLabel43.Size = new System.Drawing.Size(146, 15);
            this.smartLabel43.TabIndex = 202;
            this.smartLabel43.Text = "Leave Cancel Reason";
            // 
            // txtLvCnclRsn
            // 
            this.txtLvCnclRsn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLvCnclRsn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLvCnclRsn.Location = new System.Drawing.Point(3, 32);
            this.txtLvCnclRsn.MaxLength = 500;
            this.txtLvCnclRsn.Multiline = true;
            this.txtLvCnclRsn.Name = "txtLvCnclRsn";
            this.txtLvCnclRsn.Size = new System.Drawing.Size(416, 95);
            this.txtLvCnclRsn.TabIndex = 183;
            // 
            // tabLvNAttn
            // 
            this.tabLvNAttn.Controls.Add(this.tabPage1);
            this.tabLvNAttn.Controls.Add(this.tabPage2);
            this.tabLvNAttn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabLvNAttn.Location = new System.Drawing.Point(0, 76);
            this.tabLvNAttn.Name = "tabLvNAttn";
            this.tabLvNAttn.SelectedIndex = 0;
            this.tabLvNAttn.Size = new System.Drawing.Size(1813, 708);
            this.tabLvNAttn.TabIndex = 252;
            this.tabLvNAttn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabLvNAttn_MouseClick);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.MintCream;
            this.tabPage1.Controls.Add(this.dgvLeaveList);
            this.tabPage1.Controls.Add(this.grpLeaveCancelInfo);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1805, 677);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "                                                                      Leave Appli" +
    "cation List                                                                     " +
    "";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Lavender;
            this.tabPage2.Controls.Add(this.dgvAttnAppList);
            this.tabPage2.Controls.Add(this.grpAttnCancelInfo);
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1805, 677);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "                                                                       Attendance" +
    " Application List                                                               " +
    "      ";
            // 
            // dgvAttnAppList
            // 
            this.dgvAttnAppList.BackgroundColor = System.Drawing.Color.White;
            this.dgvAttnAppList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAttnAppList.DefaultCellStyle = dataGridViewCellStyle19;
            this.dgvAttnAppList.Location = new System.Drawing.Point(1, 1);
            this.dgvAttnAppList.Name = "dgvAttnAppList";
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAttnAppList.RowsDefaultCellStyle = dataGridViewCellStyle20;
            this.dgvAttnAppList.Size = new System.Drawing.Size(1803, 675);
            this.dgvAttnAppList.TabIndex = 248;
            this.dgvAttnAppList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttnAppList_CellClick);
            this.dgvAttnAppList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttnAppList_CellContentClick);
            // 
            // grpAttnCancelInfo
            // 
            this.grpAttnCancelInfo.BackColor = System.Drawing.Color.SeaShell;
            this.grpAttnCancelInfo.Controls.Add(this.btnDoNotAccptAttn);
            this.grpAttnCancelInfo.Controls.Add(this.btnAttnCancel);
            this.grpAttnCancelInfo.Controls.Add(this.smartLabel7);
            this.grpAttnCancelInfo.Controls.Add(this.txtAttnCnclRsn);
            this.grpAttnCancelInfo.Location = new System.Drawing.Point(1348, 6);
            this.grpAttnCancelInfo.Name = "grpAttnCancelInfo";
            this.grpAttnCancelInfo.Size = new System.Drawing.Size(425, 168);
            this.grpAttnCancelInfo.TabIndex = 249;
            this.grpAttnCancelInfo.TabStop = false;
            // 
            // btnDoNotAccptAttn
            // 
            this.btnDoNotAccptAttn.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDoNotAccptAttn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoNotAccptAttn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoNotAccptAttn.ForeColor = System.Drawing.Color.White;
            this.btnDoNotAccptAttn.Location = new System.Drawing.Point(2, 133);
            this.btnDoNotAccptAttn.Name = "btnDoNotAccptAttn";
            this.btnDoNotAccptAttn.Size = new System.Drawing.Size(134, 29);
            this.btnDoNotAccptAttn.TabIndex = 225;
            this.btnDoNotAccptAttn.Text = "Do not Reject";
            this.btnDoNotAccptAttn.UseVisualStyleBackColor = false;
            this.btnDoNotAccptAttn.Click += new System.EventHandler(this.btnDoNotAccptAttn_Click);
            // 
            // btnAttnCancel
            // 
            this.btnAttnCancel.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAttnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttnCancel.ForeColor = System.Drawing.Color.White;
            this.btnAttnCancel.Location = new System.Drawing.Point(340, 133);
            this.btnAttnCancel.Name = "btnAttnCancel";
            this.btnAttnCancel.Size = new System.Drawing.Size(80, 29);
            this.btnAttnCancel.TabIndex = 208;
            this.btnAttnCancel.Text = "Confirm";
            this.btnAttnCancel.UseVisualStyleBackColor = false;
            this.btnAttnCancel.Click += new System.EventHandler(this.btnAttnCancel_Click);
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(5, 12);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(206, 15);
            this.smartLabel7.TabIndex = 202;
            this.smartLabel7.Text = "Attendance Application Reason";
            // 
            // txtAttnCnclRsn
            // 
            this.txtAttnCnclRsn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAttnCnclRsn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAttnCnclRsn.Location = new System.Drawing.Point(3, 32);
            this.txtAttnCnclRsn.MaxLength = 500;
            this.txtAttnCnclRsn.Multiline = true;
            this.txtAttnCnclRsn.Name = "txtAttnCnclRsn";
            this.txtAttnCnclRsn.Size = new System.Drawing.Size(416, 95);
            this.txtAttnCnclRsn.TabIndex = 183;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.Firebrick;
            this.lblType.Location = new System.Drawing.Point(1530, 11);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(139, 16);
            this.lblType.TabIndex = 300;
            this.lblType.Text = "( Leave Application )";
            // 
            // frmLeaveReqApproveOrCancelHR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1814, 875);
            this.isEnterTabAllow = true;
            this.Name = "frmLeaveReqApproveOrCancelHR";
            this.Load += new System.EventHandler(this.frmLeaveReqApproveOrCancelHR_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaveList)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpLeaveCancelInfo.ResumeLayout(false);
            this.grpLeaveCancelInfo.PerformLayout();
            this.tabLvNAttn.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttnAppList)).EndInit();
            this.grpAttnCancelInfo.ResumeLayout(false);
            this.grpAttnCancelInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLeaveList;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartRadioButton rdoByUnit;
        private AtiqsControlLibrary.SmartRadioButton rdoByDept;
        private AtiqsControlLibrary.SmartRadioButton rdoAll;
        private AtiqsControlLibrary.SmartRadioButton rdoByEmpID;
        private System.Windows.Forms.Panel panel18;
        private System.Windows.Forms.Panel panel2;
        private AtiqsControlLibrary.SmartComboBox cboDeptGrp;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboDeptType;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartTextBox txtSearchEmp;
        private AtiqsControlLibrary.SmartComboBox cboDepartment;
        private AtiqsControlLibrary.SmartComboBox cboUnit;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private System.Windows.Forms.GroupBox grpLeaveCancelInfo;
        private System.Windows.Forms.Button btnDontCancel;
        private System.Windows.Forms.Button btnLeaveCancel;
        private AtiqsControlLibrary.SmartLabel smartLabel43;
        private AtiqsControlLibrary.SmartTextBox txtLvCnclRsn;
        private System.Windows.Forms.TabControl tabLvNAttn;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvAttnAppList;
        private System.Windows.Forms.GroupBox grpAttnCancelInfo;
        private System.Windows.Forms.Button btnDoNotAccptAttn;
        private System.Windows.Forms.Button btnAttnCancel;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private AtiqsControlLibrary.SmartTextBox txtAttnCnclRsn;
        private System.Windows.Forms.Panel panel3;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private System.Windows.Forms.Button btnShowReport;
        private AtiqsControlLibrary.SmartLabel lblType;
    }
}