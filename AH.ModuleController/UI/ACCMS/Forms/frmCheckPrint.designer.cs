namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmCheckPrint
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.lblFileName = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dg = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnShow = new System.Windows.Forms.Button();
            this.Chk_not_Printed = new System.Windows.Forms.CheckBox();
            this.chk_Printed = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ckh_all = new System.Windows.Forms.CheckBox();
            this.CHK = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.SL = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Payee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChDate = new AH.ModuleController.UI.INVMS.myCalendarColumn();
            this.Cheque_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cheque_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Taka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bank_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Payment_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Print_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Print = new System.Windows.Forms.DataGridViewLinkColumn();
            this.delete = new System.Windows.Forms.DataGridViewLinkColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.btnLoad);
            this.groupBox1.Controls.Add(this.btnBrowse);
            this.groupBox1.Controls.Add(this.txtFileName);
            this.groupBox1.Controls.Add(this.lblFileName);
            this.groupBox1.Location = new System.Drawing.Point(3, -4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(957, 47);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(435, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(354, 17);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 10;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(272, 17);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 9;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(72, 17);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(193, 20);
            this.txtFileName.TabIndex = 8;
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(11, 16);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(54, 13);
            this.lblFileName.TabIndex = 0;
            this.lblFileName.Text = "File Name";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dg);
            this.groupBox2.Location = new System.Drawing.Point(3, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1270, 586);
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CHK,
            this.SL,
            this.Payee,
            this.ChDate,
            this.Cheque_Amount,
            this.Cheque_No,
            this.Taka,
            this.Bank_Name,
            this.Payment_Type,
            this.Print_Status,
            this.Print,
            this.delete});
            this.dg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(3, 16);
            this.dg.MultiSelect = false;
            this.dg.Name = "dg";
            this.dg.RowHeadersVisible = false;
            this.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dg.Size = new System.Drawing.Size(1264, 567);
            this.dg.TabIndex = 0;
            this.dg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellContentClick);
            this.dg.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dg_DataError);
            this.dg.SelectionChanged += new System.EventHandler(this.dg_SelectionChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnShow);
            this.panel1.Controls.Add(this.Chk_not_Printed);
            this.panel1.Controls.Add(this.chk_Printed);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ckh_all);
            this.panel1.Location = new System.Drawing.Point(6, 41);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(954, 36);
            this.panel1.TabIndex = 2;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(449, 6);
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
            this.Chk_not_Printed.Location = new System.Drawing.Point(364, 11);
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
            this.chk_Printed.Location = new System.Drawing.Point(298, 12);
            this.chk_Printed.Name = "chk_Printed";
            this.chk_Printed.Size = new System.Drawing.Size(59, 17);
            this.chk_Printed.TabIndex = 3;
            this.chk_Printed.Text = "Printed";
            this.chk_Printed.UseVisualStyleBackColor = true;
            this.chk_Printed.CheckedChanged += new System.EventHandler(this.chk_Printed_CheckedChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(163, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(110, 20);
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
            // CHK
            // 
            this.CHK.HeaderText = "CHK";
            this.CHK.Name = "CHK";
            this.CHK.Width = 50;
            // 
            // SL
            // 
            this.SL.HeaderText = "SL";
            this.SL.Name = "SL";
            // 
            // Payee
            // 
            this.Payee.HeaderText = "Payee";
            this.Payee.MinimumWidth = 200;
            this.Payee.Name = "Payee";
            this.Payee.ReadOnly = true;
            this.Payee.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Payee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Payee.Width = 200;
            // 
            // ChDate
            // 
            this.ChDate.HeaderText = "ChDate";
            this.ChDate.Name = "ChDate";
            // 
            // Cheque_Amount
            // 
            this.Cheque_Amount.HeaderText = "Cheque_Amount";
            this.Cheque_Amount.Name = "Cheque_Amount";
            this.Cheque_Amount.ReadOnly = true;
            this.Cheque_Amount.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Cheque_Amount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Cheque_Amount.Width = 120;
            // 
            // Cheque_No
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Cheque_No.DefaultCellStyle = dataGridViewCellStyle2;
            this.Cheque_No.HeaderText = "Cheque_No";
            this.Cheque_No.Name = "Cheque_No";
            this.Cheque_No.ReadOnly = true;
            this.Cheque_No.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Cheque_No.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Taka
            // 
            this.Taka.HeaderText = "Taka";
            this.Taka.Name = "Taka";
            this.Taka.ReadOnly = true;
            this.Taka.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Taka.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Bank_Name
            // 
            this.Bank_Name.HeaderText = "Bank_Name";
            this.Bank_Name.Name = "Bank_Name";
            this.Bank_Name.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Bank_Name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Bank_Name.Width = 200;
            // 
            // Payment_Type
            // 
            this.Payment_Type.HeaderText = "Payment_Type";
            this.Payment_Type.Name = "Payment_Type";
            // 
            // Print_Status
            // 
            this.Print_Status.HeaderText = "Print_Status";
            this.Print_Status.Name = "Print_Status";
            // 
            // Print
            // 
            this.Print.HeaderText = "Print";
            this.Print.Name = "Print";
            // 
            // delete
            // 
            this.delete.HeaderText = "Delete";
            this.delete.Name = "delete";
            // 
            // frmCheckPrint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1273, 651);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCheckPrint";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cheque Print Bashboard:";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dg;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ckh_all;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chk_Printed;
        private System.Windows.Forms.CheckBox Chk_not_Printed;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CHK;
        private System.Windows.Forms.DataGridViewLinkColumn SL;
        private System.Windows.Forms.DataGridViewTextBoxColumn Payee;
        private INVMS.myCalendarColumn ChDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cheque_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cheque_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Taka;
        private System.Windows.Forms.DataGridViewTextBoxColumn Bank_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Payment_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Print_Status;
        private System.Windows.Forms.DataGridViewLinkColumn Print;
        private System.Windows.Forms.DataGridViewLinkColumn delete;
    }
}