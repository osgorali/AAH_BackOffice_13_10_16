namespace AH.ModuleController.UI.INVMS.Forms
{
    partial class frmAgeingSearch_Latest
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dg = new System.Windows.Forms.DataGridView();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.lb = new System.Windows.Forms.Label();
            this.p = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.cboVoucherMode = new AtiqsControlLibrary.SmartComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tdt = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.fdt = new System.Windows.Forms.DateTimePicker();
            this.btnGrnWise = new System.Windows.Forms.Button();
            this.btn_find = new System.Windows.Forms.Button();
            this.txtLCode = new System.Windows.Forms.TextBox();
            this.m = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.changeBrandToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DGLedger = new AtiqsControlLibrary.SmartDataGridView();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtCodeAllocation = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtGRNNo = new System.Windows.Forms.TextBox();
            this.btnBillOrGrn = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cboStoreType = new AtiqsControlLibrary.SmartComboBox();
            this.btn_store_wise = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.p.SuspendLayout();
            this.m.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGLedger)).BeginInit();
            this.SuspendLayout();
            // 
            // dg
            // 
            this.dg.AllowUserToAddRows = false;
            this.dg.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dg.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dg.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.DefaultCellStyle = dataGridViewCellStyle3;
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(0, 120);
            this.dg.MultiSelect = false;
            this.dg.Name = "dg";
            this.dg.ReadOnly = true;
            this.dg.RowHeadersVisible = false;
            this.dg.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dg.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dg.Size = new System.Drawing.Size(995, 404);
            this.dg.TabIndex = 4;
            this.dg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellClick);
            this.dg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellContentClick);
            this.dg.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellDoubleClick);
            this.dg.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dg_CellMouseClick);
            this.dg.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dg_MouseClick);
            // 
            // txt_search
            // 
            this.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(968, 31);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(27, 21);
            this.txt_search.TabIndex = 356;
            this.txt_search.Visible = false;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Location = new System.Drawing.Point(39, 7);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(59, 13);
            this.lb.TabIndex = 355;
            this.lb.Text = "Search By ";
            // 
            // p
            // 
            this.p.Controls.Add(this.label6);
            this.p.Controls.Add(this.cboVoucherMode);
            this.p.Controls.Add(this.label2);
            this.p.Controls.Add(this.tdt);
            this.p.Controls.Add(this.label1);
            this.p.Controls.Add(this.fdt);
            this.p.Location = new System.Drawing.Point(468, 2);
            this.p.Name = "p";
            this.p.Size = new System.Drawing.Size(527, 29);
            this.p.TabIndex = 357;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(237, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 371;
            this.label6.Text = "Bill Status:";
            // 
            // cboVoucherMode
            // 
            this.cboVoucherMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVoucherMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboVoucherMode.ForeColor = System.Drawing.Color.Blue;
            this.cboVoucherMode.FormattingEnabled = true;
            this.cboVoucherMode.Items.AddRange(new object[] {
            "--Select--",
            "Bill Not Received",
            "Bill Received",
            "Head Office",
            "Paid",
            "Unpaid",
            "Bill Return",
            "Bill Cancel",
            "Primary Bill Not Received "});
            this.cboVoucherMode.Location = new System.Drawing.Point(298, 1);
            this.cboVoucherMode.Name = "cboVoucherMode";
            this.cboVoucherMode.Size = new System.Drawing.Size(175, 26);
            this.cboVoucherMode.TabIndex = 370;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(127, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "To";
            // 
            // tdt
            // 
            this.tdt.CustomFormat = "dd/MM/yyyy";
            this.tdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tdt.Location = new System.Drawing.Point(151, 2);
            this.tdt.Name = "tdt";
            this.tdt.Size = new System.Drawing.Size(79, 20);
            this.tdt.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "From";
            // 
            // fdt
            // 
            this.fdt.CustomFormat = "dd/MM/yyyy";
            this.fdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fdt.Location = new System.Drawing.Point(44, 2);
            this.fdt.Name = "fdt";
            this.fdt.Size = new System.Drawing.Size(79, 20);
            this.fdt.TabIndex = 9;
            // 
            // btnGrnWise
            // 
            this.btnGrnWise.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGrnWise.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnGrnWise.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrnWise.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrnWise.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrnWise.ForeColor = System.Drawing.Color.White;
            this.btnGrnWise.Location = new System.Drawing.Point(737, 90);
            this.btnGrnWise.Name = "btnGrnWise";
            this.btnGrnWise.Size = new System.Drawing.Size(115, 25);
            this.btnGrnWise.TabIndex = 329;
            this.btnGrnWise.Text = "GRN Date Wise Show ";
            this.btnGrnWise.UseVisualStyleBackColor = false;
            this.btnGrnWise.Click += new System.EventHandler(this.btnGrnWise_Click);
            // 
            // btn_find
            // 
            this.btn_find.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_find.BackColor = System.Drawing.Color.Purple;
            this.btn_find.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_find.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_find.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_find.ForeColor = System.Drawing.Color.White;
            this.btn_find.Location = new System.Drawing.Point(617, 91);
            this.btn_find.Name = "btn_find";
            this.btn_find.Size = new System.Drawing.Size(114, 25);
            this.btn_find.TabIndex = 329;
            this.btn_find.Text = "Bill Date Wise Show ";
            this.btn_find.UseVisualStyleBackColor = false;
            this.btn_find.Click += new System.EventHandler(this.btn_find_Click);
            // 
            // txtLCode
            // 
            this.txtLCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLCode.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLCode.Location = new System.Drawing.Point(947, 31);
            this.txtLCode.Name = "txtLCode";
            this.txtLCode.Size = new System.Drawing.Size(24, 27);
            this.txtLCode.TabIndex = 363;
            this.txtLCode.Visible = false;
            // 
            // m
            // 
            this.m.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changeBrandToolStripMenuItem});
            this.m.Name = "m";
            this.m.Size = new System.Drawing.Size(178, 26);
            // 
            // changeBrandToolStripMenuItem
            // 
            this.changeBrandToolStripMenuItem.Name = "changeBrandToolStripMenuItem";
            this.changeBrandToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.changeBrandToolStripMenuItem.Text = "Print Indent Invoice";
            this.changeBrandToolStripMenuItem.Click += new System.EventHandler(this.changeBrandToolStripMenuItem_Click);
            // 
            // DGLedger
            // 
            this.DGLedger.AllowUserToAddRows = false;
            this.DGLedger.AllowUserToDeleteRows = false;
            this.DGLedger.AllowUserToOrderColumns = true;
            this.DGLedger.AllowUserToResizeColumns = false;
            this.DGLedger.AllowUserToResizeRows = false;
            this.DGLedger.BackgroundColor = System.Drawing.Color.White;
            this.DGLedger.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.DGLedger.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DGLedger.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGLedger.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column11,
            this.Column12,
            this.Column1});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGLedger.DefaultCellStyle = dataGridViewCellStyle6;
            this.DGLedger.Location = new System.Drawing.Point(26, 34);
            this.DGLedger.MultiSelect = false;
            this.DGLedger.Name = "DGLedger";
            this.DGLedger.RowHeadersVisible = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.DGLedger.RowsDefaultCellStyle = dataGridViewCellStyle7;
            this.DGLedger.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGLedger.Size = new System.Drawing.Size(437, 137);
            this.DGLedger.TabIndex = 360;
            this.DGLedger.Visible = false;
            this.DGLedger.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGLedger_CellDoubleClick);
            this.DGLedger.DoubleClick += new System.EventHandler(this.DGLedger_DoubleClick);
            this.DGLedger.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DGLedger_KeyPress);
            // 
            // Column11
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            this.Column11.DefaultCellStyle = dataGridViewCellStyle5;
            this.Column11.HeaderText = "Vendor ID";
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 120;
            // 
            // Column12
            // 
            this.Column12.HeaderText = "ID";
            this.Column12.Name = "Column12";
            this.Column12.ReadOnly = true;
            this.Column12.Visible = false;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Vendor Name";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 300;
            // 
            // txtLName
            // 
            this.txtLName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLName.Enabled = false;
            this.txtLName.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLName.ForeColor = System.Drawing.SystemColors.Window;
            this.txtLName.Location = new System.Drawing.Point(120, 40);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(343, 27);
            this.txtLName.TabIndex = 361;
            // 
            // txtCodeAllocation
            // 
            this.txtCodeAllocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodeAllocation.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodeAllocation.Location = new System.Drawing.Point(120, 4);
            this.txtCodeAllocation.Name = "txtCodeAllocation";
            this.txtCodeAllocation.Size = new System.Drawing.Size(343, 27);
            this.txtCodeAllocation.TabIndex = 359;
            this.txtCodeAllocation.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCodeAllocation_KeyDown);
            this.txtCodeAllocation.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodeAllocation_KeyPress);
            this.txtCodeAllocation.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCodeAllocation_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 364;
            this.label3.Text = "Vendor Name";
            this.label3.Visible = false;
            // 
            // txtBillNo
            // 
            this.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillNo.Location = new System.Drawing.Point(522, 32);
            this.txtBillNo.Name = "txtBillNo";
            this.txtBillNo.Size = new System.Drawing.Size(176, 27);
            this.txtBillNo.TabIndex = 365;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(475, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 366;
            this.label4.Text = "Bill No:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(465, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 13);
            this.label5.TabIndex = 368;
            this.label5.Text = "GRN No:";
            // 
            // txtGRNNo
            // 
            this.txtGRNNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGRNNo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGRNNo.Location = new System.Drawing.Point(522, 62);
            this.txtGRNNo.Name = "txtGRNNo";
            this.txtGRNNo.Size = new System.Drawing.Size(176, 27);
            this.txtGRNNo.TabIndex = 367;
            // 
            // btnBillOrGrn
            // 
            this.btnBillOrGrn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBillOrGrn.BackColor = System.Drawing.Color.SlateBlue;
            this.btnBillOrGrn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBillOrGrn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBillOrGrn.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBillOrGrn.ForeColor = System.Drawing.Color.White;
            this.btnBillOrGrn.Location = new System.Drawing.Point(476, 91);
            this.btnBillOrGrn.Name = "btnBillOrGrn";
            this.btnBillOrGrn.Size = new System.Drawing.Size(135, 25);
            this.btnBillOrGrn.TabIndex = 369;
            this.btnBillOrGrn.Text = "Bill/GRN Wise Show ";
            this.btnBillOrGrn.UseVisualStyleBackColor = false;
            this.btnBillOrGrn.Click += new System.EventHandler(this.btnBillOrGrn_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(727, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 13);
            this.label7.TabIndex = 373;
            this.label7.Text = "Store:";
            // 
            // cboStoreType
            // 
            this.cboStoreType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStoreType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStoreType.ForeColor = System.Drawing.Color.Blue;
            this.cboStoreType.FormattingEnabled = true;
            this.cboStoreType.Items.AddRange(new object[] {
            "--Select--",
            "Bill Not Received",
            "Bill Received",
            "Head Office",
            "Paid",
            "Unpaid",
            "Bill Return",
            "Bill Cancel"});
            this.cboStoreType.Location = new System.Drawing.Point(766, 35);
            this.cboStoreType.Name = "cboStoreType";
            this.cboStoreType.Size = new System.Drawing.Size(175, 26);
            this.cboStoreType.TabIndex = 372;
            // 
            // btn_store_wise
            // 
            this.btn_store_wise.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_store_wise.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_store_wise.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_store_wise.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_store_wise.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_store_wise.ForeColor = System.Drawing.Color.White;
            this.btn_store_wise.Location = new System.Drawing.Point(858, 90);
            this.btn_store_wise.Name = "btn_store_wise";
            this.btn_store_wise.Size = new System.Drawing.Size(115, 25);
            this.btn_store_wise.TabIndex = 374;
            this.btn_store_wise.Text = "Store Wise Show ";
            this.btn_store_wise.UseVisualStyleBackColor = false;
            this.btn_store_wise.Click += new System.EventHandler(this.btn_store_wise_Click);
            // 
            // frmAgeingSearch_Latest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(994, 524);
            this.Controls.Add(this.btn_store_wise);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cboStoreType);
            this.Controls.Add(this.txtLCode);
            this.Controls.Add(this.btnGrnWise);
            this.Controls.Add(this.btnBillOrGrn);
            this.Controls.Add(this.btn_find);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtGRNNo);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtBillNo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DGLedger);
            this.Controls.Add(this.txtLName);
            this.Controls.Add(this.txtCodeAllocation);
            this.Controls.Add(this.p);
            this.Controls.Add(this.lb);
            this.Controls.Add(this.dg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAgeingSearch_Latest";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient Search::";
            this.Load += new System.EventHandler(this.frmParientSearch_Latest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.p.ResumeLayout(false);
            this.p.PerformLayout();
            this.m.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGLedger)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dg;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Panel p;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker tdt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker fdt;
        private System.Windows.Forms.Button btn_find;
        private System.Windows.Forms.ContextMenuStrip m;
        private System.Windows.Forms.ToolStripMenuItem changeBrandToolStripMenuItem;
        private AtiqsControlLibrary.SmartDataGridView DGLedger;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtCodeAllocation;
        private System.Windows.Forms.TextBox txtLCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnGrnWise;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGRNNo;
        private System.Windows.Forms.Button btnBillOrGrn;
        private System.Windows.Forms.Label label6;
        private AtiqsControlLibrary.SmartComboBox cboVoucherMode;
        private System.Windows.Forms.Label label7;
        private AtiqsControlLibrary.SmartComboBox cboStoreType;
        private System.Windows.Forms.Button btn_store_wise;
    }
}