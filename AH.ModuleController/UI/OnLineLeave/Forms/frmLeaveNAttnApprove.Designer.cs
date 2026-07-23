namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    partial class frmLeaveNAttnApprove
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpLeaveApprove = new System.Windows.Forms.GroupBox();
            this.dgvLeaveList = new System.Windows.Forms.DataGridView();
            this.grpLeaveCancelInfo = new System.Windows.Forms.GroupBox();
            this.btnDontCancel = new System.Windows.Forms.Button();
            this.btnLeaveCancel = new System.Windows.Forms.Button();
            this.smartLabel43 = new AtiqsControlLibrary.SmartLabel();
            this.txtLvCnclRsn = new AtiqsControlLibrary.SmartTextBox();
            this.tabLvNAttn = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvAttnAppList = new System.Windows.Forms.DataGridView();
            this.grpAttnCancelInfo = new System.Windows.Forms.GroupBox();
            this.btnDoNotRejectAttn = new System.Windows.Forms.Button();
            this.btnCanclAttn = new System.Windows.Forms.Button();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.txtAttnCnclRsn = new AtiqsControlLibrary.SmartTextBox();
            this.lblType = new AtiqsControlLibrary.SmartLabel();
            this.btnShowReport = new System.Windows.Forms.Button();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.grpLeaveApprove.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaveList)).BeginInit();
            this.grpLeaveCancelInfo.SuspendLayout();
            this.tabLvNAttn.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttnAppList)).BeginInit();
            this.grpAttnCancelInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(519, 8);
            this.frmLabel.Size = new System.Drawing.Size(492, 33);
            this.frmLabel.Text = "Leave and Attendance Request Approval";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.MintCream;
            this.pnlMain.Controls.Add(this.tabLvNAttn);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(1519, 710);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblType);
            this.pnlTop.Controls.Add(this.btnShowReport);
            this.pnlTop.Controls.Add(this.dtpEndDate);
            this.pnlTop.Controls.Add(this.dtpStartDate);
            this.pnlTop.Controls.Add(this.smartLabel6);
            this.pnlTop.Controls.Add(this.lvlStartDate);
            this.pnlTop.Controls.Add(this.lvlEndDate);
            this.pnlTop.Size = new System.Drawing.Size(1519, 58);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.lvlEndDate, 0);
            this.pnlTop.Controls.SetChildIndex(this.lvlStartDate, 0);
            this.pnlTop.Controls.SetChildIndex(this.smartLabel6, 0);
            this.pnlTop.Controls.SetChildIndex(this.dtpStartDate, 0);
            this.pnlTop.Controls.SetChildIndex(this.dtpEndDate, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnShowReport, 0);
            this.pnlTop.Controls.SetChildIndex(this.lblType, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(942, 766);
            this.btnEdit.Size = new System.Drawing.Size(108, 3);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(829, 766);
            this.btnSave.Size = new System.Drawing.Size(108, 3);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(1055, 766);
            this.btnDelete.Size = new System.Drawing.Size(108, 3);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(716, 766);
            this.btnNew.Size = new System.Drawing.Size(108, 3);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1277, 766);
            this.btnClose.Size = new System.Drawing.Size(108, 3);
            this.btnClose.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(1166, 766);
            this.btnPrint.Size = new System.Drawing.Size(108, 3);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 770);
            this.groupBox1.Size = new System.Drawing.Size(1519, 25);
            // 
            // grpLeaveApprove
            // 
            this.grpLeaveApprove.Controls.Add(this.dgvLeaveList);
            this.grpLeaveApprove.Controls.Add(this.grpLeaveCancelInfo);
            this.grpLeaveApprove.Location = new System.Drawing.Point(3, 1);
            this.grpLeaveApprove.Name = "grpLeaveApprove";
            this.grpLeaveApprove.Size = new System.Drawing.Size(1504, 677);
            this.grpLeaveApprove.TabIndex = 250;
            this.grpLeaveApprove.TabStop = false;
            // 
            // dgvLeaveList
            // 
            this.dgvLeaveList.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeaveList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeaveList.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvLeaveList.Location = new System.Drawing.Point(1, 7);
            this.dgvLeaveList.Name = "dgvLeaveList";
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeaveList.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvLeaveList.Size = new System.Drawing.Size(1501, 668);
            this.dgvLeaveList.TabIndex = 248;
            this.dgvLeaveList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeaveList_CellClick);
            this.dgvLeaveList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeaveList_CellContentClick);
            // 
            // grpLeaveCancelInfo
            // 
            this.grpLeaveCancelInfo.BackColor = System.Drawing.Color.SeaShell;
            this.grpLeaveCancelInfo.Controls.Add(this.btnDontCancel);
            this.grpLeaveCancelInfo.Controls.Add(this.btnLeaveCancel);
            this.grpLeaveCancelInfo.Controls.Add(this.smartLabel43);
            this.grpLeaveCancelInfo.Controls.Add(this.txtLvCnclRsn);
            this.grpLeaveCancelInfo.Location = new System.Drawing.Point(1068, 13);
            this.grpLeaveCancelInfo.Name = "grpLeaveCancelInfo";
            this.grpLeaveCancelInfo.Size = new System.Drawing.Size(425, 168);
            this.grpLeaveCancelInfo.TabIndex = 249;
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
            this.tabLvNAttn.Location = new System.Drawing.Point(0, 0);
            this.tabLvNAttn.Name = "tabLvNAttn";
            this.tabLvNAttn.SelectedIndex = 0;
            this.tabLvNAttn.Size = new System.Drawing.Size(1518, 709);
            this.tabLvNAttn.TabIndex = 251;
            this.tabLvNAttn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabLvNAttn_MouseClick);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.MintCream;
            this.tabPage1.Controls.Add(this.grpLeaveApprove);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1510, 678);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "                                                        Leave Application List   " +
    "                                                     ";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Lavender;
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1510, 678);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "                                                         Attendance Application L" +
    "ist                                                        ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvAttnAppList);
            this.groupBox2.Controls.Add(this.grpAttnCancelInfo);
            this.groupBox2.Location = new System.Drawing.Point(3, 1);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1504, 677);
            this.groupBox2.TabIndex = 251;
            this.groupBox2.TabStop = false;
            // 
            // dgvAttnAppList
            // 
            this.dgvAttnAppList.BackgroundColor = System.Drawing.Color.White;
            this.dgvAttnAppList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAttnAppList.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgvAttnAppList.Location = new System.Drawing.Point(1, 7);
            this.dgvAttnAppList.Name = "dgvAttnAppList";
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAttnAppList.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvAttnAppList.Size = new System.Drawing.Size(1501, 668);
            this.dgvAttnAppList.TabIndex = 248;
            this.dgvAttnAppList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttnAppList_CellClick);
            this.dgvAttnAppList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttnAppList_CellContentClick);
            // 
            // grpAttnCancelInfo
            // 
            this.grpAttnCancelInfo.BackColor = System.Drawing.Color.SeaShell;
            this.grpAttnCancelInfo.Controls.Add(this.btnDoNotRejectAttn);
            this.grpAttnCancelInfo.Controls.Add(this.btnCanclAttn);
            this.grpAttnCancelInfo.Controls.Add(this.smartLabel1);
            this.grpAttnCancelInfo.Controls.Add(this.txtAttnCnclRsn);
            this.grpAttnCancelInfo.Location = new System.Drawing.Point(1068, 13);
            this.grpAttnCancelInfo.Name = "grpAttnCancelInfo";
            this.grpAttnCancelInfo.Size = new System.Drawing.Size(425, 168);
            this.grpAttnCancelInfo.TabIndex = 249;
            this.grpAttnCancelInfo.TabStop = false;
            // 
            // btnDoNotRejectAttn
            // 
            this.btnDoNotRejectAttn.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDoNotRejectAttn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoNotRejectAttn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoNotRejectAttn.ForeColor = System.Drawing.Color.White;
            this.btnDoNotRejectAttn.Location = new System.Drawing.Point(2, 133);
            this.btnDoNotRejectAttn.Name = "btnDoNotRejectAttn";
            this.btnDoNotRejectAttn.Size = new System.Drawing.Size(134, 29);
            this.btnDoNotRejectAttn.TabIndex = 225;
            this.btnDoNotRejectAttn.Text = "Do not Reject";
            this.btnDoNotRejectAttn.UseVisualStyleBackColor = false;
            this.btnDoNotRejectAttn.Click += new System.EventHandler(this.btnDoNotRejectAttn_Click);
            // 
            // btnCanclAttn
            // 
            this.btnCanclAttn.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCanclAttn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanclAttn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanclAttn.ForeColor = System.Drawing.Color.White;
            this.btnCanclAttn.Location = new System.Drawing.Point(340, 133);
            this.btnCanclAttn.Name = "btnCanclAttn";
            this.btnCanclAttn.Size = new System.Drawing.Size(80, 29);
            this.btnCanclAttn.TabIndex = 208;
            this.btnCanclAttn.Text = "Confirm";
            this.btnCanclAttn.UseVisualStyleBackColor = false;
            this.btnCanclAttn.Click += new System.EventHandler(this.btnCanclAttn_Click);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(5, 12);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(146, 15);
            this.smartLabel1.TabIndex = 202;
            this.smartLabel1.Text = "Leave Cancel Reason";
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
            this.lblType.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblType.Location = new System.Drawing.Point(129, 4);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(139, 16);
            this.lblType.TabIndex = 307;
            this.lblType.Text = "( Leave Application )";
            this.lblType.Visible = false;
            // 
            // btnShowReport
            // 
            this.btnShowReport.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnShowReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowReport.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnShowReport.Location = new System.Drawing.Point(1419, 12);
            this.btnShowReport.Name = "btnShowReport";
            this.btnShowReport.Size = new System.Drawing.Size(90, 29);
            this.btnShowReport.TabIndex = 306;
            this.btnShowReport.Text = "Print";
            this.btnShowReport.UseVisualStyleBackColor = false;
            this.btnShowReport.Click += new System.EventHandler(this.btnShowReport_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(185, 21);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(110, 26);
            this.dtpEndDate.TabIndex = 305;
            this.dtpEndDate.Visible = false;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(47, 21);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(110, 26);
            this.dtpStartDate.TabIndex = 304;
            this.dtpStartDate.Visible = false;
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.smartLabel6.Location = new System.Drawing.Point(3, 4);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(128, 16);
            this.smartLabel6.TabIndex = 303;
            this.smartLabel6.Text = "Report Date Range";
            this.smartLabel6.Visible = false;
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lvlStartDate.Location = new System.Drawing.Point(6, 26);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(36, 15);
            this.lvlStartDate.TabIndex = 301;
            this.lvlStartDate.Text = "From";
            this.lvlStartDate.Visible = false;
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lvlEndDate.Location = new System.Drawing.Point(162, 25);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(20, 15);
            this.lvlEndDate.TabIndex = 302;
            this.lvlEndDate.Text = "To";
            this.lvlEndDate.Visible = false;
            // 
            // frmLeaveNAttnApprove
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1519, 795);
            this.isEnterTabAllow = true;
            this.Name = "frmLeaveNAttnApprove";
            this.Load += new System.EventHandler(this.frmLeaveNAttnApprove_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpLeaveApprove.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaveList)).EndInit();
            this.grpLeaveCancelInfo.ResumeLayout(false);
            this.grpLeaveCancelInfo.PerformLayout();
            this.tabLvNAttn.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttnAppList)).EndInit();
            this.grpAttnCancelInfo.ResumeLayout(false);
            this.grpAttnCancelInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLeaveApprove;
        private System.Windows.Forms.DataGridView dgvLeaveList;
        private System.Windows.Forms.GroupBox grpLeaveCancelInfo;
        private System.Windows.Forms.Button btnDontCancel;
        private System.Windows.Forms.Button btnLeaveCancel;
        private AtiqsControlLibrary.SmartLabel smartLabel43;
        private AtiqsControlLibrary.SmartTextBox txtLvCnclRsn;
        private System.Windows.Forms.TabControl tabLvNAttn;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvAttnAppList;
        private System.Windows.Forms.GroupBox grpAttnCancelInfo;
        private System.Windows.Forms.Button btnDoNotRejectAttn;
        private System.Windows.Forms.Button btnCanclAttn;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartTextBox txtAttnCnclRsn;
        private AtiqsControlLibrary.SmartLabel lblType;
        private System.Windows.Forms.Button btnShowReport;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
    }
}