namespace AH.ModuleController.UI.INVMS.Forms
{
    partial class frmSubstoreStock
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel8 = new AtiqsControlLibrary.SmartLabel();
            this.cboSubstore = new AtiqsControlLibrary.SmartComboBox();
            this.dgvSubstoreStock = new AtiqsControlLibrary.SmartDataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtItem = new AtiqsControlLibrary.SmartTextBox();
            this.gbNextDateRange = new System.Windows.Forms.GroupBox();
            this.cboDateTypefrom = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.dtEndDay = new AtiqsControlLibrary.SmartDateTextBox();
            this.dtStartDay = new AtiqsControlLibrary.SmartDateTextBox();
            this.chkExpReport = new System.Windows.Forms.CheckBox();
            this.gbDateRange = new System.Windows.Forms.GroupBox();
            this.cboDateType = new AtiqsControlLibrary.SmartComboBox();
            this.lvlDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.dtEndDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.dtStartDate = new AtiqsControlLibrary.SmartDateTextBox();
            this.cboGroup = new AtiqsControlLibrary.SmartComboBox();
            this.cboStoreType = new AtiqsControlLibrary.SmartComboBox();
            this.cboMajorGroup = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel9 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel10 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel11 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel12 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel13 = new AtiqsControlLibrary.SmartLabel();
            this.chkConsGrp = new System.Windows.Forms.CheckBox();
            this.grpConsumption = new System.Windows.Forms.GroupBox();
            this.btnDateWiseCons = new System.Windows.Forms.Button();
            this.chkConsForAll = new System.Windows.Forms.CheckBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstoreStock)).BeginInit();
            this.gbNextDateRange.SuspendLayout();
            this.gbDateRange.SuspendLayout();
            this.grpConsumption.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(367, 9);
            this.frmLabel.Size = new System.Drawing.Size(192, 33);
            this.frmLabel.Text = "Substore Stock";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.chkConsForAll);
            this.pnlMain.Controls.Add(this.grpConsumption);
            this.pnlMain.Controls.Add(this.chkConsGrp);
            this.pnlMain.Controls.Add(this.gbDateRange);
            this.pnlMain.Controls.Add(this.chkExpReport);
            this.pnlMain.Controls.Add(this.gbNextDateRange);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.txtItem);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.dgvSubstoreStock);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.smartLabel8);
            this.pnlMain.Controls.Add(this.cboSubstore);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(927, 672);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(927, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(412, 731);
            this.btnEdit.Size = new System.Drawing.Size(229, 39);
            this.btnEdit.Text = "Stock Expire Report";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(41, 731);
            this.btnSave.Size = new System.Drawing.Size(27, 39);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(9, 731);
            this.btnDelete.Size = new System.Drawing.Size(34, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(62, 731);
            this.btnNew.Size = new System.Drawing.Size(36, 39);
            this.btnNew.Text = "Datewise Consumption";
            this.btnNew.Visible = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(814, 731);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(645, 731);
            this.btnPrint.Size = new System.Drawing.Size(165, 39);
            this.btnPrint.Text = "Stock Report";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 770);
            this.groupBox1.Size = new System.Drawing.Size(927, 25);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(75, 8);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(11, 13);
            this.smartLabel6.TabIndex = 319;
            this.smartLabel6.Text = ":";
            // 
            // smartLabel8
            // 
            this.smartLabel8.AutoSize = true;
            this.smartLabel8.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel8.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel8.Location = new System.Drawing.Point(14, 7);
            this.smartLabel8.Name = "smartLabel8";
            this.smartLabel8.Size = new System.Drawing.Size(56, 15);
            this.smartLabel8.TabIndex = 318;
            this.smartLabel8.Text = "Substore";
            // 
            // cboSubstore
            // 
            this.cboSubstore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubstore.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSubstore.ForeColor = System.Drawing.Color.Blue;
            this.cboSubstore.FormattingEnabled = true;
            this.cboSubstore.Location = new System.Drawing.Point(8, 26);
            this.cboSubstore.Name = "cboSubstore";
            this.cboSubstore.Size = new System.Drawing.Size(260, 26);
            this.cboSubstore.TabIndex = 317;
            this.cboSubstore.SelectedIndexChanged += new System.EventHandler(this.cboSubstore_SelectedIndexChanged);
            // 
            // dgvSubstoreStock
            // 
            this.dgvSubstoreStock.AllowUserToAddRows = false;
            this.dgvSubstoreStock.AllowUserToDeleteRows = false;
            this.dgvSubstoreStock.AllowUserToOrderColumns = true;
            this.dgvSubstoreStock.AllowUserToResizeColumns = false;
            this.dgvSubstoreStock.AllowUserToResizeRows = false;
            this.dgvSubstoreStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvSubstoreStock.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvSubstoreStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSubstoreStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSubstoreStock.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvSubstoreStock.Location = new System.Drawing.Point(0, 143);
            this.dgvSubstoreStock.MultiSelect = false;
            this.dgvSubstoreStock.Name = "dgvSubstoreStock";
            this.dgvSubstoreStock.RowHeadersVisible = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            this.dgvSubstoreStock.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvSubstoreStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubstoreStock.Size = new System.Drawing.Size(926, 420);
            this.dgvSubstoreStock.TabIndex = 320;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Georgia", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(852, 77);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(48, 25);
            this.btnSearch.TabIndex = 321;
            this.btnSearch.Text = "Show";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Visible = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(284, 8);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(112, 13);
            this.smartLabel2.TabIndex = 327;
            this.smartLabel2.Text = "Quick Item Search";
            // 
            // txtItem
            // 
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItem.Location = new System.Drawing.Point(282, 27);
            this.txtItem.Name = "txtItem";
            this.txtItem.Size = new System.Drawing.Size(365, 24);
            this.txtItem.TabIndex = 326;
            this.txtItem.Leave += new System.EventHandler(this.txtItem_Leave);
            // 
            // gbNextDateRange
            // 
            this.gbNextDateRange.Controls.Add(this.cboDateTypefrom);
            this.gbNextDateRange.Controls.Add(this.smartLabel3);
            this.gbNextDateRange.Controls.Add(this.smartLabel4);
            this.gbNextDateRange.Controls.Add(this.smartLabel5);
            this.gbNextDateRange.Controls.Add(this.dtEndDay);
            this.gbNextDateRange.Controls.Add(this.dtStartDay);
            this.gbNextDateRange.Location = new System.Drawing.Point(486, 572);
            this.gbNextDateRange.Name = "gbNextDateRange";
            this.gbNextDateRange.Size = new System.Drawing.Size(423, 91);
            this.gbNextDateRange.TabIndex = 329;
            this.gbNextDateRange.TabStop = false;
            this.gbNextDateRange.Text = "DateRange";
            // 
            // cboDateTypefrom
            // 
            this.cboDateTypefrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDateTypefrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDateTypefrom.ForeColor = System.Drawing.Color.Blue;
            this.cboDateTypefrom.FormattingEnabled = true;
            this.cboDateTypefrom.Items.AddRange(new object[] {
            "Select Date",
            "Next Six Month",
            "Next One Year",
            "Next Two Year",
            "Next Three Year"});
            this.cboDateTypefrom.Location = new System.Drawing.Point(114, 16);
            this.cboDateTypefrom.Name = "cboDateTypefrom";
            this.cboDateTypefrom.Size = new System.Drawing.Size(300, 26);
            this.cboDateTypefrom.TabIndex = 5;
            this.cboDateTypefrom.SelectedIndexChanged += new System.EventHandler(this.cboDateTypefrom_SelectedIndexChanged);
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(16, 20);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(70, 15);
            this.smartLabel3.TabIndex = 4;
            this.smartLabel3.Text = "Date Range";
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(31, 60);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(63, 15);
            this.smartLabel4.TabIndex = 2;
            this.smartLabel4.Text = "Start Date";
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel5.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(232, 60);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(55, 15);
            this.smartLabel5.TabIndex = 3;
            this.smartLabel5.Text = "End Date";
            // 
            // dtEndDay
            // 
            this.dtEndDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtEndDay.Culture = new System.Globalization.CultureInfo("en-GB");
            this.dtEndDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtEndDay.Location = new System.Drawing.Point(302, 60);
            this.dtEndDay.Mask = "00/00/0000";
            this.dtEndDay.Name = "dtEndDay";
            this.dtEndDay.Size = new System.Drawing.Size(112, 24);
            this.dtEndDay.TabIndex = 1;
            this.dtEndDay.ValidatingType = typeof(System.DateTime);
            // 
            // dtStartDay
            // 
            this.dtStartDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtStartDay.Culture = new System.Globalization.CultureInfo("en-GB");
            this.dtStartDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtStartDay.Location = new System.Drawing.Point(113, 60);
            this.dtStartDay.Mask = "00/00/0000";
            this.dtStartDay.Name = "dtStartDay";
            this.dtStartDay.Size = new System.Drawing.Size(112, 24);
            this.dtStartDay.TabIndex = 0;
            this.dtStartDay.ValidatingType = typeof(System.DateTime);
            // 
            // chkExpReport
            // 
            this.chkExpReport.AutoSize = true;
            this.chkExpReport.Location = new System.Drawing.Point(730, 4);
            this.chkExpReport.Name = "chkExpReport";
            this.chkExpReport.Size = new System.Drawing.Size(90, 17);
            this.chkExpReport.TabIndex = 330;
            this.chkExpReport.Text = "Exipre Report";
            this.chkExpReport.UseVisualStyleBackColor = true;
            this.chkExpReport.CheckedChanged += new System.EventHandler(this.chkExpReport_CheckedChanged);
            // 
            // gbDateRange
            // 
            this.gbDateRange.Controls.Add(this.cboDateType);
            this.gbDateRange.Controls.Add(this.lvlDate);
            this.gbDateRange.Controls.Add(this.lvlStartDate);
            this.gbDateRange.Controls.Add(this.lvlEndDate);
            this.gbDateRange.Controls.Add(this.dtEndDate);
            this.gbDateRange.Controls.Add(this.dtStartDate);
            this.gbDateRange.Location = new System.Drawing.Point(8, 569);
            this.gbDateRange.Name = "gbDateRange";
            this.gbDateRange.Size = new System.Drawing.Size(433, 93);
            this.gbDateRange.TabIndex = 331;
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
            "Select Date",
            "Last One Month",
            "Last Three Month",
            "Last Six Month",
            "Last One Year"});
            this.cboDateType.Location = new System.Drawing.Point(112, 17);
            this.cboDateType.Name = "cboDateType";
            this.cboDateType.Size = new System.Drawing.Size(300, 26);
            this.cboDateType.TabIndex = 5;
            this.cboDateType.SelectedIndexChanged += new System.EventHandler(this.cboDateType_SelectedIndexChanged);
            // 
            // lvlDate
            // 
            this.lvlDate.AutoSize = true;
            this.lvlDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlDate.Location = new System.Drawing.Point(14, 21);
            this.lvlDate.Name = "lvlDate";
            this.lvlDate.Size = new System.Drawing.Size(70, 15);
            this.lvlDate.TabIndex = 4;
            this.lvlDate.Text = "Date Range";
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(29, 61);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(63, 15);
            this.lvlStartDate.TabIndex = 2;
            this.lvlStartDate.Text = "Start Date";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(230, 61);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(55, 15);
            this.lvlEndDate.TabIndex = 3;
            this.lvlEndDate.Text = "End Date";
            // 
            // dtEndDate
            // 
            this.dtEndDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtEndDate.Culture = new System.Globalization.CultureInfo("en-GB");
            this.dtEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtEndDate.Location = new System.Drawing.Point(300, 61);
            this.dtEndDate.Mask = "00/00/0000";
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(112, 24);
            this.dtEndDate.TabIndex = 1;
            this.dtEndDate.ValidatingType = typeof(System.DateTime);
            // 
            // dtStartDate
            // 
            this.dtStartDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtStartDate.Culture = new System.Globalization.CultureInfo("en-GB");
            this.dtStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.dtStartDate.Location = new System.Drawing.Point(111, 61);
            this.dtStartDate.Mask = "00/00/0000";
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(112, 24);
            this.dtStartDate.TabIndex = 0;
            this.dtStartDate.ValidatingType = typeof(System.DateTime);
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(539, 33);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(260, 26);
            this.cboGroup.TabIndex = 332;
            // 
            // cboStoreType
            // 
            this.cboStoreType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStoreType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStoreType.ForeColor = System.Drawing.Color.Blue;
            this.cboStoreType.FormattingEnabled = true;
            this.cboStoreType.Location = new System.Drawing.Point(7, 33);
            this.cboStoreType.Name = "cboStoreType";
            this.cboStoreType.Size = new System.Drawing.Size(260, 26);
            this.cboStoreType.TabIndex = 333;
            // 
            // cboMajorGroup
            // 
            this.cboMajorGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMajorGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMajorGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboMajorGroup.FormattingEnabled = true;
            this.cboMajorGroup.Location = new System.Drawing.Point(273, 33);
            this.cboMajorGroup.Name = "cboMajorGroup";
            this.cboMajorGroup.Size = new System.Drawing.Size(260, 26);
            this.cboMajorGroup.TabIndex = 334;
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(78, 16);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(11, 13);
            this.smartLabel7.TabIndex = 336;
            this.smartLabel7.Text = ":";
            // 
            // smartLabel9
            // 
            this.smartLabel9.AutoSize = true;
            this.smartLabel9.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel9.Location = new System.Drawing.Point(10, 15);
            this.smartLabel9.Name = "smartLabel9";
            this.smartLabel9.Size = new System.Drawing.Size(65, 15);
            this.smartLabel9.TabIndex = 335;
            this.smartLabel9.Text = "Store Type";
            // 
            // smartLabel10
            // 
            this.smartLabel10.AutoSize = true;
            this.smartLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel10.Location = new System.Drawing.Point(357, 16);
            this.smartLabel10.Name = "smartLabel10";
            this.smartLabel10.Size = new System.Drawing.Size(11, 13);
            this.smartLabel10.TabIndex = 338;
            this.smartLabel10.Text = ":";
            // 
            // smartLabel11
            // 
            this.smartLabel11.AutoSize = true;
            this.smartLabel11.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel11.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel11.Location = new System.Drawing.Point(275, 15);
            this.smartLabel11.Name = "smartLabel11";
            this.smartLabel11.Size = new System.Drawing.Size(77, 15);
            this.smartLabel11.TabIndex = 337;
            this.smartLabel11.Text = "Major Group";
            // 
            // smartLabel12
            // 
            this.smartLabel12.AutoSize = true;
            this.smartLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel12.Location = new System.Drawing.Point(622, 16);
            this.smartLabel12.Name = "smartLabel12";
            this.smartLabel12.Size = new System.Drawing.Size(11, 13);
            this.smartLabel12.TabIndex = 340;
            this.smartLabel12.Text = ":";
            // 
            // smartLabel13
            // 
            this.smartLabel13.AutoSize = true;
            this.smartLabel13.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel13.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel13.Location = new System.Drawing.Point(543, 15);
            this.smartLabel13.Name = "smartLabel13";
            this.smartLabel13.Size = new System.Drawing.Size(78, 15);
            this.smartLabel13.TabIndex = 339;
            this.smartLabel13.Text = "Minor Group";
            // 
            // chkConsGrp
            // 
            this.chkConsGrp.AutoSize = true;
            this.chkConsGrp.Location = new System.Drawing.Point(730, 29);
            this.chkConsGrp.Name = "chkConsGrp";
            this.chkConsGrp.Size = new System.Drawing.Size(123, 17);
            this.chkConsGrp.TabIndex = 341;
            this.chkConsGrp.Text = "Consmp.(Groupwise)";
            this.chkConsGrp.UseVisualStyleBackColor = true;
            this.chkConsGrp.CheckedChanged += new System.EventHandler(this.chkConsGrp_CheckedChanged);
            // 
            // grpConsumption
            // 
            this.grpConsumption.Controls.Add(this.cboGroup);
            this.grpConsumption.Controls.Add(this.cboStoreType);
            this.grpConsumption.Controls.Add(this.smartLabel12);
            this.grpConsumption.Controls.Add(this.cboMajorGroup);
            this.grpConsumption.Controls.Add(this.smartLabel13);
            this.grpConsumption.Controls.Add(this.smartLabel9);
            this.grpConsumption.Controls.Add(this.smartLabel10);
            this.grpConsumption.Controls.Add(this.smartLabel7);
            this.grpConsumption.Controls.Add(this.smartLabel11);
            this.grpConsumption.Location = new System.Drawing.Point(8, 67);
            this.grpConsumption.Name = "grpConsumption";
            this.grpConsumption.Size = new System.Drawing.Size(808, 70);
            this.grpConsumption.TabIndex = 342;
            this.grpConsumption.TabStop = false;
            // 
            // btnDateWiseCons
            // 
            this.btnDateWiseCons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnDateWiseCons.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDateWiseCons.ForeColor = System.Drawing.Color.Navy;
            this.btnDateWiseCons.Location = new System.Drawing.Point(258, 733);
            this.btnDateWiseCons.Name = "btnDateWiseCons";
            this.btnDateWiseCons.Size = new System.Drawing.Size(153, 37);
            this.btnDateWiseCons.TabIndex = 15;
            this.btnDateWiseCons.Text = "Datewise Consumption(Groupwise)";
            this.btnDateWiseCons.UseVisualStyleBackColor = false;
            this.btnDateWiseCons.Click += new System.EventHandler(this.btnDateWiseCons_Click);
            // 
            // chkConsForAll
            // 
            this.chkConsForAll.AutoSize = true;
            this.chkConsForAll.Location = new System.Drawing.Point(730, 54);
            this.chkConsForAll.Name = "chkConsForAll";
            this.chkConsForAll.Size = new System.Drawing.Size(84, 17);
            this.chkConsForAll.TabIndex = 343;
            this.chkConsForAll.Text = "Consmp.(All)";
            this.chkConsForAll.UseVisualStyleBackColor = true;
            this.chkConsForAll.CheckedChanged += new System.EventHandler(this.chkConsForAll_CheckedChanged);
            // 
            // frmSubstoreStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(927, 795);
            this.Controls.Add(this.btnDateWiseCons);
            this.isEnterTabAllow = true;
            this.Name = "frmSubstoreStock";
            this.Load += new System.EventHandler(this.frmSubstoreStock_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.btnDateWiseCons, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstoreStock)).EndInit();
            this.gbNextDateRange.ResumeLayout(false);
            this.gbNextDateRange.PerformLayout();
            this.gbDateRange.ResumeLayout(false);
            this.gbDateRange.PerformLayout();
            this.grpConsumption.ResumeLayout(false);
            this.grpConsumption.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private AtiqsControlLibrary.SmartLabel smartLabel8;
        private AtiqsControlLibrary.SmartComboBox cboSubstore;
        private AtiqsControlLibrary.SmartDataGridView dgvSubstoreStock;
        private System.Windows.Forms.Button btnSearch;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartTextBox txtItem;
        private System.Windows.Forms.GroupBox gbNextDateRange;
        private AtiqsControlLibrary.SmartComboBox cboDateTypefrom;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartDateTextBox dtEndDay;
        private AtiqsControlLibrary.SmartDateTextBox dtStartDay;
        private System.Windows.Forms.CheckBox chkExpReport;
        private AtiqsControlLibrary.SmartComboBox cboMajorGroup;
        private AtiqsControlLibrary.SmartComboBox cboStoreType;
        private AtiqsControlLibrary.SmartComboBox cboGroup;
        private System.Windows.Forms.GroupBox gbDateRange;
        private AtiqsControlLibrary.SmartComboBox cboDateType;
        private AtiqsControlLibrary.SmartLabel lvlDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtEndDate;
        private AtiqsControlLibrary.SmartDateTextBox dtStartDate;
        private AtiqsControlLibrary.SmartLabel smartLabel12;
        private AtiqsControlLibrary.SmartLabel smartLabel13;
        private AtiqsControlLibrary.SmartLabel smartLabel10;
        private AtiqsControlLibrary.SmartLabel smartLabel11;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private AtiqsControlLibrary.SmartLabel smartLabel9;
        private System.Windows.Forms.CheckBox chkConsGrp;
        private System.Windows.Forms.GroupBox grpConsumption;
        private System.Windows.Forms.Button btnDateWiseCons;
        private System.Windows.Forms.CheckBox chkConsForAll;
    }
}
