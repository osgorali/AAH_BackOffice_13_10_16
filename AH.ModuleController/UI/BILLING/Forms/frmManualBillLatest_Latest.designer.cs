namespace AH.ModuleController.UI.INVMS.Forms
{
    partial class frmManualBillLatest_Latest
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dg = new System.Windows.Forms.DataGridView();
            this.lb = new System.Windows.Forms.Label();
            this.p = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.fdt = new System.Windows.Forms.DateTimePicker();
            this.btnGrnWise = new System.Windows.Forms.Button();
            this.m = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.changeBrandToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DGLedger = new AtiqsControlLibrary.SmartDataGridView();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtCodeAllocation = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.txtLCode = new System.Windows.Forms.TextBox();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBillAmt = new AtiqsControlLibrary.SmartNumericTextBox();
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
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dg.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dg.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.DefaultCellStyle = dataGridViewCellStyle11;
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(0, 132);
            this.dg.MultiSelect = false;
            this.dg.Name = "dg";
            this.dg.ReadOnly = true;
            this.dg.RowHeadersVisible = false;
            this.dg.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dg.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dg.Size = new System.Drawing.Size(995, 392);
            this.dg.TabIndex = 4;
            this.dg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellClick);
            this.dg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellContentClick);
            this.dg.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellDoubleClick);
            this.dg.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dg_CellMouseClick);
            this.dg.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dg_MouseClick);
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
            this.p.Controls.Add(this.txtBillAmt);
            this.p.Controls.Add(this.label1);
            this.p.Controls.Add(this.fdt);
            this.p.Controls.Add(this.btnGrnWise);
            this.p.Location = new System.Drawing.Point(468, 2);
            this.p.Name = "p";
            this.p.Size = new System.Drawing.Size(527, 124);
            this.p.TabIndex = 357;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "From";
            // 
            // fdt
            // 
            this.fdt.CustomFormat = "dd/MM/yyyy";
            this.fdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fdt.Location = new System.Drawing.Point(72, 5);
            this.fdt.Name = "fdt";
            this.fdt.Size = new System.Drawing.Size(174, 20);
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
            this.btnGrnWise.Location = new System.Drawing.Point(161, 91);
            this.btnGrnWise.Name = "btnGrnWise";
            this.btnGrnWise.Size = new System.Drawing.Size(86, 25);
            this.btnGrnWise.TabIndex = 329;
            this.btnGrnWise.Text = "Save";
            this.btnGrnWise.UseVisualStyleBackColor = false;
            this.btnGrnWise.Click += new System.EventHandler(this.btnGrnWise_Click);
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
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.DGLedger.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.DGLedger.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGLedger.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column11,
            this.Column12,
            this.Column1});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGLedger.DefaultCellStyle = dataGridViewCellStyle14;
            this.DGLedger.Location = new System.Drawing.Point(26, 34);
            this.DGLedger.MultiSelect = false;
            this.DGLedger.Name = "DGLedger";
            this.DGLedger.RowHeadersVisible = false;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            this.DGLedger.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.DGLedger.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGLedger.Size = new System.Drawing.Size(437, 137);
            this.DGLedger.TabIndex = 360;
            this.DGLedger.Visible = false;
            this.DGLedger.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGLedger_CellDoubleClick);
            this.DGLedger.DoubleClick += new System.EventHandler(this.DGLedger_DoubleClick);
            this.DGLedger.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DGLedger_KeyPress);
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
            this.txtBillNo.Location = new System.Drawing.Point(539, 32);
            this.txtBillNo.Name = "txtBillNo";
            this.txtBillNo.Size = new System.Drawing.Size(176, 27);
            this.txtBillNo.TabIndex = 365;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(496, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 366;
            this.label4.Text = "Bill No:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(474, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 368;
            this.label5.Text = "Bill Amount:";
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
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle16;
            this.dataGridViewTextBoxColumn1.HeaderText = "Vendor ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 120;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "ID";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Vendor Name";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 300;
            // 
            // Column11
            // 
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            this.Column11.DefaultCellStyle = dataGridViewCellStyle13;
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
            // txtBillAmt
            // 
            this.txtBillAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillAmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillAmt.Location = new System.Drawing.Point(71, 63);
            this.txtBillAmt.Name = "txtBillAmt";
            this.txtBillAmt.Size = new System.Drawing.Size(175, 24);
            this.txtBillAmt.TabIndex = 330;
            this.txtBillAmt.Text = "0";
            // 
            // frmManualBillLatest_Latest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(994, 524);
            this.Controls.Add(this.txtLCode);
            this.Controls.Add(this.label5);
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
            this.Name = "frmManualBillLatest_Latest";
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
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Panel p;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker fdt;
        private System.Windows.Forms.ContextMenuStrip m;
        private System.Windows.Forms.ToolStripMenuItem changeBrandToolStripMenuItem;
        private AtiqsControlLibrary.SmartDataGridView DGLedger;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtCodeAllocation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnGrnWise;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.TextBox txtLCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private AtiqsControlLibrary.SmartNumericTextBox txtBillAmt;
    }
}