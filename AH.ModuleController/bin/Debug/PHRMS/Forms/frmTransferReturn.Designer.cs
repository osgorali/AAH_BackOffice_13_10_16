namespace AH.ModuleController.UI.PHRMS.Forms
{
    partial class frmTransferReturn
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnSearch = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvTransferReturn = new AtiqsControlLibrary.SmartDataGridView();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.txtTrrID = new AtiqsControlLibrary.SmartTextBox();
            this.lblFromPharmacy = new AtiqsControlLibrary.SmartLabel();
            this.lblGRN = new AtiqsControlLibrary.SmartLabel();
            this.lblToPharName = new AtiqsControlLibrary.SmartLabel();
            this.lblFromPharID = new AtiqsControlLibrary.SmartLabel();
            this.lblToPharID = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRemarks = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.txtRetDate = new AtiqsControlLibrary.SmartReadOnlyDateTextBox();
            this.txtRetID = new AtiqsControlLibrary.SmartTextBox();
            this.lblRetID = new AtiqsControlLibrary.SmartLabel();
            this.btnReportPreview = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferReturn)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(441, 9);
            this.frmLabel.Size = new System.Drawing.Size(339, 33);
            this.frmLabel.Text = "Transfer Return(Pharmacy)";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnReportPreview);
            this.pnlMain.Controls.Add(this.lblRetID);
            this.pnlMain.Controls.Add(this.txtRetID);
            this.pnlMain.Controls.Add(this.txtRetDate);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.label6);
            this.pnlMain.Controls.Add(this.label5);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.smartLabel3);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.lblFromPharmacy);
            this.pnlMain.Controls.Add(this.lblToPharName);
            this.pnlMain.Controls.Add(this.lblFromPharID);
            this.pnlMain.Controls.Add(this.lblToPharID);
            this.pnlMain.Controls.Add(this.lblGRN);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.txtTrrID);
            this.pnlMain.Location = new System.Drawing.Point(0, 58);
            this.pnlMain.Size = new System.Drawing.Size(1220, 603);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1221, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(429, 667);
            this.btnEdit.Size = new System.Drawing.Size(29, 39);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(993, 667);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(356, 667);
            this.btnDelete.Size = new System.Drawing.Size(32, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(880, 667);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1107, 667);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(394, 667);
            this.btnPrint.Size = new System.Drawing.Size(31, 39);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 708);
            this.groupBox1.Size = new System.Drawing.Size(1221, 25);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(264, 34);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(53, 26);
            this.btnSearch.TabIndex = 261;
            this.btnSearch.Text = "Find";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvTransferReturn);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBox2.Location = new System.Drawing.Point(3, 139);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1208, 459);
            this.groupBox2.TabIndex = 260;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Transfer Return";
            // 
            // dgvTransferReturn
            // 
            this.dgvTransferReturn.AllowUserToAddRows = false;
            this.dgvTransferReturn.AllowUserToDeleteRows = false;
            this.dgvTransferReturn.AllowUserToOrderColumns = true;
            this.dgvTransferReturn.AllowUserToResizeColumns = false;
            this.dgvTransferReturn.AllowUserToResizeRows = false;
            this.dgvTransferReturn.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransferReturn.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvTransferReturn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvTransferReturn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTransferReturn.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgvTransferReturn.Location = new System.Drawing.Point(9, 18);
            this.dgvTransferReturn.MultiSelect = false;
            this.dgvTransferReturn.Name = "dgvTransferReturn";
            this.dgvTransferReturn.RowHeadersVisible = false;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            this.dgvTransferReturn.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvTransferReturn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransferReturn.Size = new System.Drawing.Size(1191, 435);
            this.dgvTransferReturn.TabIndex = 169;
            this.dgvTransferReturn.TabStop = false;
            this.dgvTransferReturn.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTransferReturn_CellContentClick);
            this.dgvTransferReturn.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTransferReturn_CellEndEdit);
            this.dgvTransferReturn.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvTransferReturn_CellValidating);
            this.dgvTransferReturn.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvTransferReturn_EditingControlShowing);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(11, 41);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(47, 13);
            this.smartLabel1.TabIndex = 259;
            this.smartLabel1.Text = "Trr No.";
            // 
            // txtTrrID
            // 
            this.txtTrrID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrrID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrrID.Location = new System.Drawing.Point(103, 35);
            this.txtTrrID.Name = "txtTrrID";
            this.txtTrrID.Size = new System.Drawing.Size(160, 24);
            this.txtTrrID.TabIndex = 258;
            // 
            // lblFromPharmacy
            // 
            this.lblFromPharmacy.AutoSize = true;
            this.lblFromPharmacy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFromPharmacy.Location = new System.Drawing.Point(195, 86);
            this.lblFromPharmacy.Name = "lblFromPharmacy";
            this.lblFromPharmacy.Size = new System.Drawing.Size(133, 13);
            this.lblFromPharmacy.TabIndex = 262;
            this.lblFromPharmacy.Text = "Pharmacy Name(From)";
            // 
            // lblGRN
            // 
            this.lblGRN.AutoSize = true;
            this.lblGRN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblGRN.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblGRN.Location = new System.Drawing.Point(105, 65);
            this.lblGRN.Name = "lblGRN";
            this.lblGRN.Size = new System.Drawing.Size(34, 13);
            this.lblGRN.TabIndex = 263;
            this.lblGRN.Text = "GRN";
            // 
            // lblToPharName
            // 
            this.lblToPharName.AutoSize = true;
            this.lblToPharName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblToPharName.Location = new System.Drawing.Point(175, 116);
            this.lblToPharName.Name = "lblToPharName";
            this.lblToPharName.Size = new System.Drawing.Size(121, 13);
            this.lblToPharName.TabIndex = 264;
            this.lblToPharName.Text = "Pharmacy Name(To)";
            // 
            // lblFromPharID
            // 
            this.lblFromPharID.AutoSize = true;
            this.lblFromPharID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFromPharID.Location = new System.Drawing.Point(124, 86);
            this.lblFromPharID.Name = "lblFromPharID";
            this.lblFromPharID.Size = new System.Drawing.Size(55, 13);
            this.lblFromPharID.TabIndex = 263;
            this.lblFromPharID.Text = "ID(From)";
            // 
            // lblToPharID
            // 
            this.lblToPharID.AutoSize = true;
            this.lblToPharID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblToPharID.Location = new System.Drawing.Point(124, 116);
            this.lblToPharID.Name = "lblToPharID";
            this.lblToPharID.Size = new System.Drawing.Size(43, 13);
            this.lblToPharID.TabIndex = 265;
            this.lblToPharID.Text = "ID(To)";
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(10, 86);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(97, 13);
            this.smartLabel2.TabIndex = 266;
            this.smartLabel2.Text = "Pharmacy(From)";
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(11, 116);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(85, 13);
            this.smartLabel3.TabIndex = 267;
            this.smartLabel3.Text = "Pharmacy(To)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(110, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(10, 13);
            this.label1.TabIndex = 268;
            this.label1.Text = ":";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(110, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(10, 13);
            this.label3.TabIndex = 269;
            this.label3.Text = ":";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(178, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(10, 13);
            this.label4.TabIndex = 270;
            this.label4.Text = ",";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(597, 294);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(10, 13);
            this.label5.TabIndex = 271;
            this.label5.Text = ",";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(165, 116);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(10, 13);
            this.label6.TabIndex = 272;
            this.label6.Text = ",";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(830, 32);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(295, 24);
            this.txtRemarks.TabIndex = 276;
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(755, 34);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(64, 13);
            this.smartLabel6.TabIndex = 275;
            this.smartLabel6.Text = "Remarks :";
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(755, 12);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(42, 13);
            this.smartLabel4.TabIndex = 273;
            this.smartLabel4.Text = "Date :";
            // 
            // txtRetDate
            // 
            this.txtRetDate.BackColor = System.Drawing.Color.LightCoral;
            this.txtRetDate.Culture = new System.Globalization.CultureInfo("en-GB");
            this.txtRetDate.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold);
            this.txtRetDate.ForeColor = System.Drawing.Color.Yellow;
            this.txtRetDate.Location = new System.Drawing.Point(830, 6);
            this.txtRetDate.Mask = "00/00/0000";
            this.txtRetDate.Name = "txtRetDate";
            this.txtRetDate.ReadOnly = true;
            this.txtRetDate.Size = new System.Drawing.Size(100, 24);
            this.txtRetDate.TabIndex = 277;
            this.txtRetDate.ValidatingType = typeof(System.DateTime);
            // 
            // txtRetID
            // 
            this.txtRetID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRetID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRetID.Location = new System.Drawing.Point(103, 5);
            this.txtRetID.Name = "txtRetID";
            this.txtRetID.Size = new System.Drawing.Size(160, 24);
            this.txtRetID.TabIndex = 278;
            // 
            // lblRetID
            // 
            this.lblRetID.AutoSize = true;
            this.lblRetID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRetID.Location = new System.Drawing.Point(11, 11);
            this.lblRetID.Name = "lblRetID";
            this.lblRetID.Size = new System.Drawing.Size(51, 13);
            this.lblRetID.TabIndex = 279;
            this.lblRetID.Text = "Ret No.";
            // 
            // btnReportPreview
            // 
            this.btnReportPreview.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnReportPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportPreview.Font = new System.Drawing.Font("Georgia", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportPreview.ForeColor = System.Drawing.Color.White;
            this.btnReportPreview.Location = new System.Drawing.Point(264, 5);
            this.btnReportPreview.Name = "btnReportPreview";
            this.btnReportPreview.Size = new System.Drawing.Size(85, 25);
            this.btnReportPreview.TabIndex = 320;
            this.btnReportPreview.Text = "Preview";
            this.btnReportPreview.UseVisualStyleBackColor = false;
            this.btnReportPreview.Click += new System.EventHandler(this.btnReportPreview_Click);
            // 
            // frmTransferReturn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1221, 733);
            this.isEnterTabAllow = true;
            this.Name = "frmTransferReturn";
            this.Load += new System.EventHandler(this.frmTransferReturn_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferReturn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartDataGridView dgvTransferReturn;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartTextBox txtTrrID;
        private AtiqsControlLibrary.SmartLabel lblFromPharmacy;
        private AtiqsControlLibrary.SmartLabel lblFromPharID;
        private AtiqsControlLibrary.SmartLabel lblToPharID;
        private AtiqsControlLibrary.SmartLabel lblToPharName;
        private AtiqsControlLibrary.SmartLabel lblGRN;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private AtiqsControlLibrary.SmartTextBox txtRemarks;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartReadOnlyDateTextBox txtRetDate;
        private AtiqsControlLibrary.SmartLabel lblRetID;
        private AtiqsControlLibrary.SmartTextBox txtRetID;
        private System.Windows.Forms.Button btnReportPreview;
    }
}
