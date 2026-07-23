namespace AH.ModuleController.UI.ACMS.Forms
{
    partial class frmSupplierDueList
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
            this.smartLabel12 = new AtiqsControlLibrary.SmartLabel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grdAllUser = new AtiqsControlLibrary.SmartDataGridView();
            this.btnLoad = new System.Windows.Forms.Button();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.tdt = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.fdt = new System.Windows.Forms.DateTimePicker();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdAllUser)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(308, 9);
            this.frmLabel.Size = new System.Drawing.Size(214, 33);
            this.frmLabel.Text = "Supplier Due List";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.tdt);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.fdt);
            this.pnlMain.Controls.Add(this.smartLabel3);
            this.pnlMain.Controls.Add(this.btnLoad);
            this.pnlMain.Controls.Add(this.grdAllUser);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.smartLabel12);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Location = new System.Drawing.Point(0, 58);
            this.pnlMain.Size = new System.Drawing.Size(893, 590);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(896, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(16, 659);
            this.btnEdit.Size = new System.Drawing.Size(12, 39);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(486, 659);
            this.btnSave.Size = new System.Drawing.Size(36, 28);
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(32, 659);
            this.btnDelete.Size = new System.Drawing.Size(12, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(659, 654);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(773, 654);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(48, 659);
            this.btnPrint.Size = new System.Drawing.Size(12, 39);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 698);
            this.groupBox1.Size = new System.Drawing.Size(896, 23);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(58, 0);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(12, 16);
            this.smartLabel6.TabIndex = 16;
            this.smartLabel6.Text = ":";
            // 
            // smartLabel12
            // 
            this.smartLabel12.AutoSize = true;
            this.smartLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel12.Location = new System.Drawing.Point(448, 1);
            this.smartLabel12.Name = "smartLabel12";
            this.smartLabel12.Size = new System.Drawing.Size(12, 16);
            this.smartLabel12.TabIndex = 40;
            this.smartLabel12.Text = ":";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(640, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(71, 33);
            this.btnAdd.TabIndex = 43;
            this.btnAdd.Text = "Print";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grdAllUser
            // 
            this.grdAllUser.AllowUserToAddRows = false;
            this.grdAllUser.AllowUserToDeleteRows = false;
            this.grdAllUser.AllowUserToOrderColumns = true;
            this.grdAllUser.AllowUserToResizeColumns = false;
            this.grdAllUser.AllowUserToResizeRows = false;
            this.grdAllUser.BackgroundColor = System.Drawing.Color.White;
            this.grdAllUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.grdAllUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grdAllUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdAllUser.DefaultCellStyle = dataGridViewCellStyle5;
            this.grdAllUser.Location = new System.Drawing.Point(5, 77);
            this.grdAllUser.MultiSelect = false;
            this.grdAllUser.Name = "grdAllUser";
            this.grdAllUser.RowHeadersVisible = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            this.grdAllUser.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.grdAllUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdAllUser.Size = new System.Drawing.Size(875, 508);
            this.grdAllUser.TabIndex = 49;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(553, 3);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(81, 31);
            this.btnLoad.TabIndex = 52;
            this.btnLoad.Text = "Show";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(16, 51);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(109, 13);
            this.smartLabel3.TabIndex = 197;
            this.smartLabel3.Text = "Search by Emp ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(444, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 201;
            this.label1.Text = "To";
            // 
            // tdt
            // 
            this.tdt.CustomFormat = "dd/MM/yyyy";
            this.tdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tdt.Location = new System.Drawing.Point(468, 8);
            this.tdt.Name = "tdt";
            this.tdt.Size = new System.Drawing.Size(79, 20);
            this.tdt.TabIndex = 200;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(324, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 199;
            this.label3.Text = "From";
            // 
            // fdt
            // 
            this.fdt.CustomFormat = "dd/MM/yyyy";
            this.fdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fdt.Location = new System.Drawing.Point(361, 8);
            this.fdt.Name = "fdt";
            this.fdt.Size = new System.Drawing.Size(79, 20);
            this.fdt.TabIndex = 198;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(132, 48);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(401, 20);
            this.txtSearch.TabIndex = 202;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // frmSupplierDueList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(896, 721);
            this.isEnterTabAllow = true;
            this.Name = "frmSupplierDueList";
            this.Load += new System.EventHandler(this.frmAssignUser_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdAllUser)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private AtiqsControlLibrary.SmartLabel smartLabel12;
        private System.Windows.Forms.Button btnAdd;
        private AtiqsControlLibrary.SmartDataGridView grdAllUser;
        private System.Windows.Forms.Button btnLoad;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker tdt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker fdt;
        private System.Windows.Forms.TextBox txtSearch;
    }
}
