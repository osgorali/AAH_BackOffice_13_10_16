namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmCheckGenerator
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnProcess = new System.Windows.Forms.Button();
            this.txtToCheq = new System.Windows.Forms.TextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtFromCheq = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cboBank_Name = new System.Windows.Forms.ComboBox();
            this.lblBank = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dg = new System.Windows.Forms.DataGridView();
            this.CHK = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.BANK_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BANK_NAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACC_NO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CHQ_NO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACTIVE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EntryBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.STATUS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACTIVATEDBY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TRNSNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.entrydate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.delete = new System.Windows.Forms.DataGridViewLinkColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.Chk_not_Printed = new System.Windows.Forms.CheckBox();
            this.chk_Printed = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ckh_all = new System.Windows.Forms.CheckBox();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPreFix = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Ivory;
            this.groupBox1.Controls.Add(this.txtPreFix);
            this.groupBox1.Controls.Add(this.btnProcess);
            this.groupBox1.Controls.Add(this.txtToCheq);
            this.groupBox1.Controls.Add(this.lblTo);
            this.groupBox1.Controls.Add(this.txtFromCheq);
            this.groupBox1.Controls.Add(this.lblFrom);
            this.groupBox1.Controls.Add(this.cboBank_Name);
            this.groupBox1.Controls.Add(this.lblBank);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBox1.Location = new System.Drawing.Point(3, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1134, 40);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnProcess
            // 
            this.btnProcess.Location = new System.Drawing.Point(920, 11);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(75, 23);
            this.btnProcess.TabIndex = 19;
            this.btnProcess.Text = "Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // txtToCheq
            // 
            this.txtToCheq.Location = new System.Drawing.Point(689, 17);
            this.txtToCheq.Name = "txtToCheq";
            this.txtToCheq.Size = new System.Drawing.Size(164, 20);
            this.txtToCheq.TabIndex = 18;
            this.txtToCheq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtToCheq_KeyPress);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(658, 17);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(25, 16);
            this.lblTo.TabIndex = 17;
            this.lblTo.Text = "To";
            // 
            // txtFromCheq
            // 
            this.txtFromCheq.Location = new System.Drawing.Point(493, 15);
            this.txtFromCheq.Name = "txtFromCheq";
            this.txtFromCheq.Size = new System.Drawing.Size(159, 20);
            this.txtFromCheq.TabIndex = 16;
            this.txtFromCheq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFromCheq_KeyPress);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(353, 16);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(46, 16);
            this.lblFrom.TabIndex = 15;
            this.lblFrom.Text = "From";
            // 
            // cboBank_Name
            // 
            this.cboBank_Name.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBank_Name.FormattingEnabled = true;
            this.cboBank_Name.Location = new System.Drawing.Point(53, 11);
            this.cboBank_Name.Name = "cboBank_Name";
            this.cboBank_Name.Size = new System.Drawing.Size(296, 24);
            this.cboBank_Name.TabIndex = 14;
            // 
            // lblBank
            // 
            this.lblBank.AutoSize = true;
            this.lblBank.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBank.Location = new System.Drawing.Point(3, 13);
            this.lblBank.Name = "lblBank";
            this.lblBank.Size = new System.Drawing.Size(53, 16);
            this.lblBank.TabIndex = 13;
            this.lblBank.Text = "Bank :";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Honeydew;
            this.groupBox2.Controls.Add(this.dg);
            this.groupBox2.Location = new System.Drawing.Point(3, 106);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1270, 577);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // dg
            // 
            this.dg.AllowUserToAddRows = false;
            this.dg.AllowUserToDeleteRows = false;
            this.dg.AllowUserToResizeRows = false;
            this.dg.BackgroundColor = System.Drawing.Color.White;
            this.dg.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CHK,
            this.BANK_ID,
            this.BANK_NAME,
            this.ACC_NO,
            this.CHQ_NO,
            this.ACTIVE,
            this.EntryBy,
            this.STATUS,
            this.ACTIVATEDBY,
            this.TRNSNO,
            this.entrydate,
            this.delete});
            this.dg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(3, 16);
            this.dg.MultiSelect = false;
            this.dg.Name = "dg";
            this.dg.RowHeadersVisible = false;
            this.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dg.Size = new System.Drawing.Size(1264, 558);
            this.dg.TabIndex = 0;
            this.dg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellContentClick);
            this.dg.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dg_DataError);
            this.dg.SelectionChanged += new System.EventHandler(this.dg_SelectionChanged);
            // 
            // CHK
            // 
            this.CHK.HeaderText = "CHK";
            this.CHK.Name = "CHK";
            this.CHK.Width = 50;
            // 
            // BANK_ID
            // 
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.BANK_ID.DefaultCellStyle = dataGridViewCellStyle17;
            this.BANK_ID.HeaderText = "BANK_ID";
            this.BANK_ID.Name = "BANK_ID";
            this.BANK_ID.ReadOnly = true;
            this.BANK_ID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.BANK_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BANK_ID.Width = 50;
            // 
            // BANK_NAME
            // 
            this.BANK_NAME.HeaderText = "BANK_NAME";
            this.BANK_NAME.Name = "BANK_NAME";
            // 
            // ACC_NO
            // 
            this.ACC_NO.HeaderText = "ACC_NO";
            this.ACC_NO.Name = "ACC_NO";
            // 
            // CHQ_NO
            // 
            this.CHQ_NO.HeaderText = "CHQ_NO";
            this.CHQ_NO.Name = "CHQ_NO";
            // 
            // ACTIVE
            // 
            this.ACTIVE.HeaderText = "ACTIVE";
            this.ACTIVE.Name = "ACTIVE";
            // 
            // EntryBy
            // 
            this.EntryBy.HeaderText = "EntryBy";
            this.EntryBy.Name = "EntryBy";
            // 
            // STATUS
            // 
            this.STATUS.HeaderText = "STATUS";
            this.STATUS.Name = "STATUS";
            // 
            // ACTIVATEDBY
            // 
            this.ACTIVATEDBY.HeaderText = "ACTIVATEDBY";
            this.ACTIVATEDBY.Name = "ACTIVATEDBY";
            // 
            // TRNSNO
            // 
            this.TRNSNO.HeaderText = "TRNSNO";
            this.TRNSNO.Name = "TRNSNO";
            // 
            // entrydate
            // 
            this.entrydate.HeaderText = "Entrydate";
            this.entrydate.Name = "entrydate";
            // 
            // delete
            // 
            this.delete.HeaderText = "Delete";
            this.delete.Name = "delete";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Snow;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnRefresh);
            this.panel1.Controls.Add(this.btnShow);
            this.panel1.Controls.Add(this.Chk_not_Printed);
            this.panel1.Controls.Add(this.chk_Printed);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ckh_all);
            this.panel1.Location = new System.Drawing.Point(6, 81);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1131, 36);
            this.panel1.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Orange;
            this.btnClose.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnClose.Location = new System.Drawing.Point(998, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(917, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(532, 8);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(75, 23);
            this.btnShow.TabIndex = 5;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // Chk_not_Printed
            // 
            this.Chk_not_Printed.AutoSize = true;
            this.Chk_not_Printed.Location = new System.Drawing.Point(447, 13);
            this.Chk_not_Printed.Name = "Chk_not_Printed";
            this.Chk_not_Printed.Size = new System.Drawing.Size(79, 17);
            this.Chk_not_Printed.TabIndex = 4;
            this.Chk_not_Printed.Text = "Not Printed";
            this.Chk_not_Printed.UseVisualStyleBackColor = true;
            this.Chk_not_Printed.CheckedChanged += new System.EventHandler(this.Chk_not_Printed_CheckedChanged);
            // 
            // chk_Printed
            // 
            this.chk_Printed.AutoSize = true;
            this.chk_Printed.Location = new System.Drawing.Point(381, 14);
            this.chk_Printed.Name = "chk_Printed";
            this.chk_Printed.Size = new System.Drawing.Size(59, 17);
            this.chk_Printed.TabIndex = 3;
            this.chk_Printed.Text = "Printed";
            this.chk_Printed.UseVisualStyleBackColor = true;
            this.chk_Printed.CheckedChanged += new System.EventHandler(this.chk_Printed_CheckedChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            this.txtSearch.Location = new System.Drawing.Point(157, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(218, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(89, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Cheque No :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ckh_all
            // 
            this.ckh_all.AutoSize = true;
            this.ckh_all.Location = new System.Drawing.Point(11, 9);
            this.ckh_all.Name = "ckh_all";
            this.ckh_all.Size = new System.Drawing.Size(71, 17);
            this.ckh_all.TabIndex = 0;
            this.ckh_all.Text = "Chcek All";
            this.ckh_all.UseVisualStyleBackColor = true;
            this.ckh_all.CheckedChanged += new System.EventHandler(this.ckh_all_CheckedChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridViewTextBoxColumn1.HeaderText = "BANK_ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 50;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "BANK_NAME";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "ACC_NO";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "CHQ_NO";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "ACTIVE";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "EntryBy";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "STATUS";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "ACTIVATEDBY";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "TRNSNO";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "entrydate";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlTop.Controls.Add(this.label2);
            this.pnlTop.Location = new System.Drawing.Point(225, 1);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(696, 43);
            this.pnlTop.TabIndex = 169;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 20.25F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(241, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 33);
            this.label2.TabIndex = 0;
            this.label2.Text = "Cheque Create";
            // 
            // txtPreFix
            // 
            this.txtPreFix.Location = new System.Drawing.Point(405, 15);
            this.txtPreFix.Name = "txtPreFix";
            this.txtPreFix.Size = new System.Drawing.Size(82, 20);
            this.txtPreFix.TabIndex = 20;
            this.txtPreFix.Enter += new System.EventHandler(this.txtPreFix_Enter);
            this.txtPreFix.Leave += new System.EventHandler(this.txtPreFix_Leave);
            // 
            // frmCheckGenerator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1137, 651);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCheckGenerator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmCheckGenerator_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dg;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ckh_all;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chk_Printed;
        private System.Windows.Forms.CheckBox Chk_not_Printed;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.TextBox txtToCheq;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtFromCheq;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cboBank_Name;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CHK;
        private System.Windows.Forms.DataGridViewTextBoxColumn BANK_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn BANK_NAME;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACC_NO;
        private System.Windows.Forms.DataGridViewTextBoxColumn CHQ_NO;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACTIVE;
        private System.Windows.Forms.DataGridViewTextBoxColumn EntryBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn STATUS;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACTIVATEDBY;
        private System.Windows.Forms.DataGridViewTextBoxColumn TRNSNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn entrydate;
        private System.Windows.Forms.DataGridViewLinkColumn delete;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPreFix;
    }
}