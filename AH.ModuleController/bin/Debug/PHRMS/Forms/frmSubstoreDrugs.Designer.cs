namespace AH.ModuleController.UI.PHRMS.Forms
{
    partial class frmSubstoreDrugs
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel8 = new AtiqsControlLibrary.SmartLabel();
            this.cboSubstore = new AtiqsControlLibrary.SmartComboBox();
            this.dgvSubstoreStock = new AtiqsControlLibrary.SmartDataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDrugSearch = new System.Windows.Forms.Button();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtItem = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstoreStock)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(281, 9);
            this.frmLabel.Size = new System.Drawing.Size(282, 33);
            this.frmLabel.Text = "Substore Drugs(Stock)";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.btnDrugSearch);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.txtItem);
            this.pnlMain.Controls.Add(this.dgvSubstoreStock);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.smartLabel8);
            this.pnlMain.Controls.Add(this.cboSubstore);
            this.pnlMain.Size = new System.Drawing.Size(864, 636);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(287, 555);
            this.btnEdit.Size = new System.Drawing.Size(20, 39);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(242, 555);
            this.btnSave.Size = new System.Drawing.Size(27, 39);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(313, 555);
            this.btnDelete.Size = new System.Drawing.Size(30, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Size = new System.Drawing.Size(38, 39);
            this.btnNew.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(117, 157);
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
            this.smartLabel8.Location = new System.Drawing.Point(4, 156);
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
            this.cboSubstore.Location = new System.Drawing.Point(134, 150);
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvSubstoreStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSubstoreStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSubstoreStock.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSubstoreStock.Location = new System.Drawing.Point(0, 212);
            this.dgvSubstoreStock.MultiSelect = false;
            this.dgvSubstoreStock.Name = "dgvSubstoreStock";
            this.dgvSubstoreStock.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            this.dgvSubstoreStock.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSubstoreStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubstoreStock.Size = new System.Drawing.Size(862, 422);
            this.dgvSubstoreStock.TabIndex = 320;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Georgia", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(475, 564);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(62, 25);
            this.btnSearch.TabIndex = 321;
            this.btnSearch.Text = "Show";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Visible = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDrugSearch
            // 
            this.btnDrugSearch.BackColor = System.Drawing.Color.DarkGreen;
            this.btnDrugSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDrugSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrugSearch.Font = new System.Drawing.Font("Georgia", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDrugSearch.ForeColor = System.Drawing.Color.White;
            this.btnDrugSearch.Location = new System.Drawing.Point(734, 151);
            this.btnDrugSearch.Name = "btnDrugSearch";
            this.btnDrugSearch.Size = new System.Drawing.Size(64, 25);
            this.btnDrugSearch.TabIndex = 324;
            this.btnDrugSearch.Text = "Search";
            this.btnDrugSearch.UseVisualStyleBackColor = false;
            this.btnDrugSearch.Visible = false;
            this.btnDrugSearch.Click += new System.EventHandler(this.btnDrugSearch_Click);
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(4, 188);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(115, 13);
            this.smartLabel2.TabIndex = 323;
            this.smartLabel2.Text = "Quick Drug Search";
            // 
            // txtItem
            // 
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItem.Location = new System.Drawing.Point(134, 182);
            this.txtItem.Name = "txtItem";
            this.txtItem.Size = new System.Drawing.Size(365, 24);
            this.txtItem.TabIndex = 322;
            this.txtItem.Leave += new System.EventHandler(this.txtItem_Leave);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(117, 188);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(11, 13);
            this.smartLabel1.TabIndex = 325;
            this.smartLabel1.Text = ":";
            // 
            // frmSubstoreDrugs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(864, 623);
            this.Controls.Add(this.btnSearch);
            this.isEnterTabAllow = true;
            this.Name = "frmSubstoreDrugs";
            this.Load += new System.EventHandler(this.frmSubstoreStock_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstoreStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private AtiqsControlLibrary.SmartLabel smartLabel8;
        private AtiqsControlLibrary.SmartComboBox cboSubstore;
        private AtiqsControlLibrary.SmartDataGridView dgvSubstoreStock;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDrugSearch;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartTextBox txtItem;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
    }
}
