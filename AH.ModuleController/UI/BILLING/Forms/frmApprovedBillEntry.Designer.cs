namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmApprovedBillEntry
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtDrSupplier = new System.Windows.Forms.TextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dteApprovedDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCr = new System.Windows.Forms.Button();
            this.txtCrLedger = new System.Windows.Forms.TextBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.DG = new System.Windows.Forms.DataGridView();
            this.txtDrAmount = new System.Windows.Forms.TextBox();
            this.txtbillKey = new System.Windows.Forms.TextBox();
            this.txtGmrNo = new System.Windows.Forms.TextBox();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCrAmount = new System.Windows.Forms.TextBox();
            this.txtLedgerCode = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblDrTotal = new System.Windows.Forms.Label();
            this.lblCrAmount = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(516, 9);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.label9);
            this.pnlMain.Controls.Add(this.lblCrAmount);
            this.pnlMain.Controls.Add(this.lblDrTotal);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.label8);
            this.pnlMain.Controls.Add(this.txtCrAmount);
            this.pnlMain.Controls.Add(this.label6);
            this.pnlMain.Controls.Add(this.txtDrAmount);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Controls.Add(this.label5);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.btnCr);
            this.pnlMain.Controls.Add(this.txtCrLedger);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.dteApprovedDate);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.txtDrSupplier);
            this.pnlMain.Size = new System.Drawing.Size(1256, 685);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.txtLedgerCode);
            this.pnlTop.Controls.Add(this.txtbillKey);
            this.pnlTop.Controls.Add(this.txtGmrNo);
            this.pnlTop.Controls.Add(this.txtSupplierCode);
            this.pnlTop.Size = new System.Drawing.Size(1259, 58);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtSupplierCode, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtGmrNo, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtbillKey, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.txtLedgerCode, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(810, 604);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(697, 604);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(923, 604);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(584, 604);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1145, 604);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(1034, 604);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 649);
            this.groupBox1.Size = new System.Drawing.Size(1259, 25);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtDrSupplier
            // 
            this.txtDrSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrSupplier.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrSupplier.Location = new System.Drawing.Point(85, 171);
            this.txtDrSupplier.Name = "txtDrSupplier";
            this.txtDrSupplier.Size = new System.Drawing.Size(470, 23);
            this.txtDrSupplier.TabIndex = 0;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(558, 171);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(26, 23);
            this.btnShow.TabIndex = 1;
            this.btnShow.Text = "..";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dteApprovedDate
            // 
            this.dteApprovedDate.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteApprovedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteApprovedDate.Location = new System.Drawing.Point(85, 246);
            this.dteApprovedDate.Name = "dteApprovedDate";
            this.dteApprovedDate.Size = new System.Drawing.Size(130, 27);
            this.dteApprovedDate.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Dr";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 252);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 14);
            this.label3.TabIndex = 4;
            this.label3.Text = "Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 208);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 23);
            this.label4.TabIndex = 7;
            this.label4.Text = "Cr";
            // 
            // btnCr
            // 
            this.btnCr.Location = new System.Drawing.Point(558, 208);
            this.btnCr.Name = "btnCr";
            this.btnCr.Size = new System.Drawing.Size(26, 23);
            this.btnCr.TabIndex = 6;
            this.btnCr.Text = "..";
            this.btnCr.UseVisualStyleBackColor = true;
            this.btnCr.Click += new System.EventHandler(this.btnCr_Click);
            // 
            // txtCrLedger
            // 
            this.txtCrLedger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCrLedger.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCrLedger.Location = new System.Drawing.Point(85, 208);
            this.txtCrLedger.Name = "txtCrLedger";
            this.txtCrLedger.Size = new System.Drawing.Size(470, 23);
            this.txtCrLedger.TabIndex = 5;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(297, 251);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtRemarks.Size = new System.Drawing.Size(940, 39);
            this.txtRemarks.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(230, 251);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 14);
            this.label5.TabIndex = 9;
            this.label5.Text = "Remarks";
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(11, 308);
            this.DG.Name = "DG";
            this.DG.Size = new System.Drawing.Size(1235, 337);
            this.DG.TabIndex = 10;
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // txtDrAmount
            // 
            this.txtDrAmount.BackColor = System.Drawing.Color.White;
            this.txtDrAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrAmount.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrAmount.Location = new System.Drawing.Point(794, 171);
            this.txtDrAmount.Name = "txtDrAmount";
            this.txtDrAmount.ReadOnly = true;
            this.txtDrAmount.Size = new System.Drawing.Size(166, 23);
            this.txtDrAmount.TabIndex = 11;
            this.txtDrAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtbillKey
            // 
            this.txtbillKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbillKey.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbillKey.Location = new System.Drawing.Point(175, 12);
            this.txtbillKey.Name = "txtbillKey";
            this.txtbillKey.Size = new System.Drawing.Size(17, 23);
            this.txtbillKey.TabIndex = 12;
            this.txtbillKey.Visible = false;
            // 
            // txtGmrNo
            // 
            this.txtGmrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGmrNo.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGmrNo.Location = new System.Drawing.Point(128, 12);
            this.txtGmrNo.Name = "txtGmrNo";
            this.txtGmrNo.Size = new System.Drawing.Size(14, 23);
            this.txtGmrNo.TabIndex = 13;
            this.txtGmrNo.Visible = false;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(87, 12);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(10, 23);
            this.txtSupplierCode.TabIndex = 14;
            this.txtSupplierCode.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(890, 149);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 14);
            this.label6.TabIndex = 15;
            this.label6.Text = "Dr Amount";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(1141, 156);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 14);
            this.label8.TabIndex = 17;
            this.label8.Text = "Cr Amount";
            // 
            // txtCrAmount
            // 
            this.txtCrAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCrAmount.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCrAmount.Location = new System.Drawing.Point(1071, 208);
            this.txtCrAmount.Name = "txtCrAmount";
            this.txtCrAmount.Size = new System.Drawing.Size(166, 23);
            this.txtCrAmount.TabIndex = 16;
            this.txtCrAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtLedgerCode
            // 
            this.txtLedgerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLedgerCode.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLedgerCode.Location = new System.Drawing.Point(37, 19);
            this.txtLedgerCode.Name = "txtLedgerCode";
            this.txtLedgerCode.Size = new System.Drawing.Size(11, 23);
            this.txtLedgerCode.TabIndex = 18;
            this.txtLedgerCode.Visible = false;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(87, 280);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(127, 23);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblDrTotal
            // 
            this.lblDrTotal.AutoSize = true;
            this.lblDrTotal.Location = new System.Drawing.Point(861, 652);
            this.lblDrTotal.Name = "lblDrTotal";
            this.lblDrTotal.Size = new System.Drawing.Size(13, 13);
            this.lblDrTotal.TabIndex = 19;
            this.lblDrTotal.Text = "0";
            // 
            // lblCrAmount
            // 
            this.lblCrAmount.AutoSize = true;
            this.lblCrAmount.Location = new System.Drawing.Point(1052, 652);
            this.lblCrAmount.Name = "lblCrAmount";
            this.lblCrAmount.Size = new System.Drawing.Size(13, 13);
            this.lblCrAmount.TabIndex = 20;
            this.lblCrAmount.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(602, 652);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Net Total:";
            // 
            // frmApprovedBillEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScroll = false;
            this.ClientSize = new System.Drawing.Size(1259, 674);
            this.isEnterTabAllow = true;
            this.Name = "frmApprovedBillEntry";
            this.Opacity = 1D;
            this.Load += new System.EventHandler(this.frmApprovedBillEntry_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCr;
        private System.Windows.Forms.TextBox txtCrLedger;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dteApprovedDate;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.TextBox txtDrSupplier;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.TextBox txtGmrNo;
        private System.Windows.Forms.TextBox txtbillKey;
        private System.Windows.Forms.TextBox txtDrAmount;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCrAmount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLedgerCode;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblCrAmount;
        private System.Windows.Forms.Label lblDrTotal;
    }
}
