namespace AH.ModuleController.UI.PHRMS.Forms
{
    partial class frmModifyDrugIssue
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtIssueID = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.grpIssueDetails = new System.Windows.Forms.GroupBox();
            this.dgvIssueDetails = new AtiqsControlLibrary.SmartDataGridView();
            this.dgvIssueReturn = new AtiqsControlLibrary.SmartDataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtRetDate = new System.Windows.Forms.DateTimePicker();
            this.txtReturnType = new AtiqsControlLibrary.SmartTextBox();
            this.txtReturnFrom = new AtiqsControlLibrary.SmartTextBox();
            this.txtReturnCause = new AtiqsControlLibrary.SmartTextBox();
            this.txtRemarks = new AtiqsControlLibrary.SmartTextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtReturnID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtBatchID = new AtiqsControlLibrary.SmartTextBox();
            this.txtPharmacyID = new AtiqsControlLibrary.SmartLabel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtIssueDate = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.txtIssueTypeName = new AtiqsControlLibrary.SmartLabel();
            this.txtIssueType = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalItem = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel9 = new AtiqsControlLibrary.SmartLabel();
            this.lblNetTotal = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel8 = new AtiqsControlLibrary.SmartLabel();
            this.txtPharmacyName = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.grpIssueDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueReturn)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(539, 9);
            this.frmLabel.Size = new System.Drawing.Size(231, 33);
            this.frmLabel.Text = "Drug Issue Modify";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.panel2);
            this.pnlMain.Controls.Add(this.groupBox3);
            this.pnlMain.Controls.Add(this.txtIssueTypeName);
            this.pnlMain.Controls.Add(this.txtBatchID);
            this.pnlMain.Controls.Add(this.txtIssueType);
            this.pnlMain.Controls.Add(this.txtReturnID);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.txtReturnCause);
            this.pnlMain.Controls.Add(this.txtReturnFrom);
            this.pnlMain.Controls.Add(this.txtReturnType);
            this.pnlMain.Controls.Add(this.txtRetDate);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.grpIssueDetails);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.txtIssueID);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(1257, 683);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1257, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(281, 753);
            this.btnEdit.Size = new System.Drawing.Size(37, 28);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1031, 744);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(324, 753);
            this.btnDelete.Size = new System.Drawing.Size(40, 28);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(918, 744);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1144, 744);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(370, 753);
            this.btnPrint.Size = new System.Drawing.Size(49, 28);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 783);
            this.groupBox1.Size = new System.Drawing.Size(1257, 25);
            // 
            // txtIssueID
            // 
            this.txtIssueID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIssueID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIssueID.Location = new System.Drawing.Point(107, 7);
            this.txtIssueID.Name = "txtIssueID";
            this.txtIssueID.Size = new System.Drawing.Size(160, 24);
            this.txtIssueID.TabIndex = 0;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(15, 13);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(61, 13);
            this.smartLabel1.TabIndex = 1;
            this.smartLabel1.Text = "Issue No.";
            // 
            // grpIssueDetails
            // 
            this.grpIssueDetails.Controls.Add(this.dgvIssueDetails);
            this.grpIssueDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpIssueDetails.ForeColor = System.Drawing.Color.DodgerBlue;
            this.grpIssueDetails.Location = new System.Drawing.Point(8, 94);
            this.grpIssueDetails.Name = "grpIssueDetails";
            this.grpIssueDetails.Size = new System.Drawing.Size(1237, 249);
            this.grpIssueDetails.TabIndex = 220;
            this.grpIssueDetails.TabStop = false;
            this.grpIssueDetails.Text = "Issue Details";
            // 
            // dgvIssueDetails
            // 
            this.dgvIssueDetails.AllowUserToAddRows = false;
            this.dgvIssueDetails.AllowUserToDeleteRows = false;
            this.dgvIssueDetails.AllowUserToOrderColumns = true;
            this.dgvIssueDetails.AllowUserToResizeColumns = false;
            this.dgvIssueDetails.AllowUserToResizeRows = false;
            this.dgvIssueDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvIssueDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvIssueDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvIssueDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvIssueDetails.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgvIssueDetails.Location = new System.Drawing.Point(6, 21);
            this.dgvIssueDetails.MultiSelect = false;
            this.dgvIssueDetails.Name = "dgvIssueDetails";
            this.dgvIssueDetails.RowHeadersVisible = false;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            this.dgvIssueDetails.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvIssueDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIssueDetails.Size = new System.Drawing.Size(1222, 219);
            this.dgvIssueDetails.TabIndex = 0;
            // 
            // dgvIssueReturn
            // 
            this.dgvIssueReturn.AllowUserToAddRows = false;
            this.dgvIssueReturn.AllowUserToDeleteRows = false;
            this.dgvIssueReturn.AllowUserToOrderColumns = true;
            this.dgvIssueReturn.AllowUserToResizeColumns = false;
            this.dgvIssueReturn.AllowUserToResizeRows = false;
            this.dgvIssueReturn.BackgroundColor = System.Drawing.Color.White;
            this.dgvIssueReturn.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvIssueReturn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvIssueReturn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvIssueReturn.DefaultCellStyle = dataGridViewCellStyle17;
            this.dgvIssueReturn.Location = new System.Drawing.Point(6, 19);
            this.dgvIssueReturn.MultiSelect = false;
            this.dgvIssueReturn.Name = "dgvIssueReturn";
            this.dgvIssueReturn.RowHeadersVisible = false;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            this.dgvIssueReturn.RowsDefaultCellStyle = dataGridViewCellStyle18;
            this.dgvIssueReturn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIssueReturn.Size = new System.Drawing.Size(1223, 243);
            this.dgvIssueReturn.TabIndex = 169;
            this.dgvIssueReturn.TabStop = false;
            this.dgvIssueReturn.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIssueReturn_CellClick);
            this.dgvIssueReturn.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIssueReturn_CellContentClick);
            this.dgvIssueReturn.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvIssueReturn_CellValidating);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvIssueReturn);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBox2.Location = new System.Drawing.Point(9, 372);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1238, 268);
            this.groupBox2.TabIndex = 221;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Issue Modify";
            // 
            // txtRetDate
            // 
            this.txtRetDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtRetDate.Location = new System.Drawing.Point(978, 43);
            this.txtRetDate.Name = "txtRetDate";
            this.txtRetDate.Size = new System.Drawing.Size(98, 20);
            this.txtRetDate.TabIndex = 223;
            this.txtRetDate.Visible = false;
            // 
            // txtReturnType
            // 
            this.txtReturnType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReturnType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnType.Location = new System.Drawing.Point(831, 39);
            this.txtReturnType.Name = "txtReturnType";
            this.txtReturnType.Size = new System.Drawing.Size(45, 24);
            this.txtReturnType.TabIndex = 225;
            this.txtReturnType.Text = "01";
            this.txtReturnType.Visible = false;
            // 
            // txtReturnFrom
            // 
            this.txtReturnFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReturnFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnFrom.Location = new System.Drawing.Point(744, 38);
            this.txtReturnFrom.Name = "txtReturnFrom";
            this.txtReturnFrom.Size = new System.Drawing.Size(34, 24);
            this.txtReturnFrom.TabIndex = 227;
            this.txtReturnFrom.Text = "01";
            this.txtReturnFrom.Visible = false;
            this.txtReturnFrom.TextChanged += new System.EventHandler(this.txtReturnFrom_TextChanged);
            // 
            // txtReturnCause
            // 
            this.txtReturnCause.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReturnCause.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnCause.Location = new System.Drawing.Point(784, 29);
            this.txtReturnCause.Name = "txtReturnCause";
            this.txtReturnCause.Size = new System.Drawing.Size(38, 24);
            this.txtReturnCause.TabIndex = 229;
            this.txtReturnCause.Text = "01";
            this.txtReturnCause.Visible = false;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(1119, 29);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(48, 26);
            this.txtRemarks.TabIndex = 230;
            this.txtRemarks.Visible = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(267, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(53, 30);
            this.btnSearch.TabIndex = 232;
            this.btnSearch.Text = "Find";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(1179, 348);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(65, 25);
            this.btnAdd.TabIndex = 233;
            this.btnAdd.Text = ">>>>";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtReturnID
            // 
            this.txtReturnID.BackColor = System.Drawing.Color.Linen;
            this.txtReturnID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReturnID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtReturnID.Location = new System.Drawing.Point(672, 48);
            this.txtReturnID.Name = "txtReturnID";
            this.txtReturnID.ReadOnly = true;
            this.txtReturnID.Size = new System.Drawing.Size(48, 24);
            this.txtReturnID.TabIndex = 234;
            this.txtReturnID.TabStop = false;
            this.txtReturnID.Visible = false;
            // 
            // txtBatchID
            // 
            this.txtBatchID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBatchID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBatchID.Location = new System.Drawing.Point(895, 39);
            this.txtBatchID.Name = "txtBatchID";
            this.txtBatchID.Size = new System.Drawing.Size(38, 24);
            this.txtBatchID.TabIndex = 236;
            this.txtBatchID.Text = "01";
            this.txtBatchID.Visible = false;
            // 
            // txtPharmacyID
            // 
            this.txtPharmacyID.AutoSize = true;
            this.txtPharmacyID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtPharmacyID.Location = new System.Drawing.Point(63, 33);
            this.txtPharmacyID.Name = "txtPharmacyID";
            this.txtPharmacyID.Size = new System.Drawing.Size(75, 13);
            this.txtPharmacyID.TabIndex = 237;
            this.txtPharmacyID.Text = "PharmacyID";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtIssueDate);
            this.groupBox3.Controls.Add(this.smartLabel7);
            this.groupBox3.Controls.Add(this.smartLabel5);
            this.groupBox3.Controls.Add(this.txtPharmacyID);
            this.groupBox3.Controls.Add(this.smartLabel4);
            this.groupBox3.Controls.Add(this.txtPharmacyName);
            this.groupBox3.Location = new System.Drawing.Point(12, 38);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(308, 51);
            this.groupBox3.TabIndex = 241;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Pharmacy";
            // 
            // txtIssueDate
            // 
            this.txtIssueDate.AutoSize = true;
            this.txtIssueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtIssueDate.Location = new System.Drawing.Point(229, 33);
            this.txtIssueDate.Name = "txtIssueDate";
            this.txtIssueDate.Size = new System.Drawing.Size(64, 13);
            this.txtIssueDate.TabIndex = 242;
            this.txtIssueDate.Text = "IssueDate";
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(159, 33);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(42, 13);
            this.smartLabel7.TabIndex = 242;
            this.smartLabel7.Text = "Date :";
            // 
            // txtIssueTypeName
            // 
            this.txtIssueTypeName.AutoSize = true;
            this.txtIssueTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtIssueTypeName.Location = new System.Drawing.Point(490, 42);
            this.txtIssueTypeName.Name = "txtIssueTypeName";
            this.txtIssueTypeName.Size = new System.Drawing.Size(67, 13);
            this.txtIssueTypeName.TabIndex = 242;
            this.txtIssueTypeName.Text = "TypeName";
            this.txtIssueTypeName.Visible = false;
            // 
            // txtIssueType
            // 
            this.txtIssueType.AutoSize = true;
            this.txtIssueType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtIssueType.Location = new System.Drawing.Point(505, 18);
            this.txtIssueType.Name = "txtIssueType";
            this.txtIssueType.Size = new System.Drawing.Size(77, 13);
            this.txtIssueType.TabIndex = 242;
            this.txtIssueType.Text = "Issue Type :";
            this.txtIssueType.Visible = false;
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(11, 16);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(47, 13);
            this.smartLabel5.TabIndex = 243;
            this.smartLabel5.Text = "Name :";
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(11, 33);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(28, 13);
            this.smartLabel4.TabIndex = 242;
            this.smartLabel4.Text = "ID :";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblTotalItem);
            this.panel2.Controls.Add(this.smartLabel9);
            this.panel2.Controls.Add(this.lblNetTotal);
            this.panel2.Controls.Add(this.smartLabel8);
            this.panel2.Location = new System.Drawing.Point(939, 646);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(308, 32);
            this.panel2.TabIndex = 304;
            // 
            // lblTotalItem
            // 
            this.lblTotalItem.AutoSize = true;
            this.lblTotalItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTotalItem.Location = new System.Drawing.Point(103, 11);
            this.lblTotalItem.Name = "lblTotalItem";
            this.lblTotalItem.Size = new System.Drawing.Size(14, 13);
            this.lblTotalItem.TabIndex = 3;
            this.lblTotalItem.Text = "0";
            // 
            // smartLabel9
            // 
            this.smartLabel9.AutoSize = true;
            this.smartLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel9.Location = new System.Drawing.Point(16, 11);
            this.smartLabel9.Name = "smartLabel9";
            this.smartLabel9.Size = new System.Drawing.Size(72, 13);
            this.smartLabel9.TabIndex = 2;
            this.smartLabel9.Text = "Total Item :";
            // 
            // lblNetTotal
            // 
            this.lblNetTotal.AutoSize = true;
            this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblNetTotal.Location = new System.Drawing.Point(248, 11);
            this.lblNetTotal.Name = "lblNetTotal";
            this.lblNetTotal.Size = new System.Drawing.Size(14, 13);
            this.lblNetTotal.TabIndex = 1;
            this.lblNetTotal.Text = "0";
            // 
            // smartLabel8
            // 
            this.smartLabel8.AutoSize = true;
            this.smartLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel8.Location = new System.Drawing.Point(138, 11);
            this.smartLabel8.Name = "smartLabel8";
            this.smartLabel8.Size = new System.Drawing.Size(90, 13);
            this.smartLabel8.TabIndex = 0;
            this.smartLabel8.Text = "Total Amount :";
            // 
            // txtPharmacyName
            // 
            this.txtPharmacyName.AutoSize = true;
            this.txtPharmacyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtPharmacyName.Location = new System.Drawing.Point(63, 16);
            this.txtPharmacyName.Name = "txtPharmacyName";
            this.txtPharmacyName.Size = new System.Drawing.Size(94, 13);
            this.txtPharmacyName.TabIndex = 238;
            this.txtPharmacyName.Text = "PharmacyName";
            // 
            // frmModifyDrugIssue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1257, 808);
            this.isEnterTabAllow = true;
            this.KeyPreview = false;
            this.Name = "frmModifyDrugIssue";
            this.Load += new System.EventHandler(this.frmIssueReturn_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpIssueDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueReturn)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartTextBox txtIssueID;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartDataGridView dgvIssueReturn;
        private System.Windows.Forms.GroupBox grpIssueDetails;
        private AtiqsControlLibrary.SmartTextBox txtReturnFrom;
        private AtiqsControlLibrary.SmartTextBox txtReturnType;
        private System.Windows.Forms.DateTimePicker txtRetDate;
        private AtiqsControlLibrary.SmartTextBox txtReturnCause;
        private AtiqsControlLibrary.SmartTextBox txtRemarks;
        private System.Windows.Forms.Button btnSearch;
        private AtiqsControlLibrary.SmartDataGridView dgvIssueDetails;
        private System.Windows.Forms.Button btnAdd;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtReturnID;
        private AtiqsControlLibrary.SmartTextBox txtBatchID;
        private System.Windows.Forms.GroupBox groupBox3;
        private AtiqsControlLibrary.SmartLabel txtPharmacyID;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartLabel txtIssueTypeName;
        private AtiqsControlLibrary.SmartLabel txtIssueType;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private AtiqsControlLibrary.SmartLabel txtIssueDate;
        private System.Windows.Forms.Panel panel2;
        private AtiqsControlLibrary.SmartLabel lblTotalItem;
        private AtiqsControlLibrary.SmartLabel smartLabel9;
        private AtiqsControlLibrary.SmartLabel lblNetTotal;
        private AtiqsControlLibrary.SmartLabel smartLabel8;
        private AtiqsControlLibrary.SmartLabel txtPharmacyName;
    }
}
