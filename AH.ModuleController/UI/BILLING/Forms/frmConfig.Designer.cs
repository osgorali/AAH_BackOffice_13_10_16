namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmConfig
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
            this.txtGmrNo = new System.Windows.Forms.TextBox();
            this.txtPoNo = new System.Windows.Forms.TextBox();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chkvat = new System.Windows.Forms.CheckBox();
            this.chkTax = new System.Windows.Forms.CheckBox();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(288, 9);
            this.frmLabel.Size = new System.Drawing.Size(275, 33);
            this.frmLabel.Text = "Vat/Tax Configuration";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.txtSupplierCode);
            this.pnlMain.Controls.Add(this.chkTax);
            this.pnlMain.Controls.Add(this.chkvat);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.txtSupplierName);
            this.pnlMain.Controls.Add(this.txtPoNo);
            this.pnlMain.Controls.Add(this.txtGmrNo);
            this.pnlMain.Size = new System.Drawing.Size(795, 377);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(801, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(352, 296);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(576, 295);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(465, 296);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(126, 296);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(687, 296);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(6, 296);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 344);
            this.groupBox1.Size = new System.Drawing.Size(801, 25);
            // 
            // txtGmrNo
            // 
            this.txtGmrNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtGmrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGmrNo.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGmrNo.Location = new System.Drawing.Point(86, 165);
            this.txtGmrNo.Name = "txtGmrNo";
            this.txtGmrNo.ReadOnly = true;
            this.txtGmrNo.Size = new System.Drawing.Size(240, 22);
            this.txtGmrNo.TabIndex = 0;
            // 
            // txtPoNo
            // 
            this.txtPoNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtPoNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPoNo.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPoNo.Location = new System.Drawing.Point(533, 168);
            this.txtPoNo.Name = "txtPoNo";
            this.txtPoNo.ReadOnly = true;
            this.txtPoNo.Size = new System.Drawing.Size(240, 22);
            this.txtPoNo.TabIndex = 1;
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(209, 232);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.ReadOnly = true;
            this.txtSupplierName.Size = new System.Drawing.Size(513, 22);
            this.txtSupplierName.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(448, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "PO NO:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "GMR No.:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(123, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Supplier Name.:";
            // 
            // chkvat
            // 
            this.chkvat.AutoSize = true;
            this.chkvat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkvat.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkvat.Location = new System.Drawing.Point(212, 299);
            this.chkvat.Name = "chkvat";
            this.chkvat.Size = new System.Drawing.Size(109, 18);
            this.chkvat.TabIndex = 6;
            this.chkvat.Text = "Vat Inclusive";
            this.chkvat.UseVisualStyleBackColor = true;
            // 
            // chkTax
            // 
            this.chkTax.AutoSize = true;
            this.chkTax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkTax.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTax.Location = new System.Drawing.Point(466, 299);
            this.chkTax.Name = "chkTax";
            this.chkTax.Size = new System.Drawing.Size(111, 18);
            this.chkTax.TabIndex = 7;
            this.chkTax.Text = "Tax Inclusive";
            this.chkTax.UseVisualStyleBackColor = true;
            // 
            // txtSupplierCode
            // 
            this.txtSupplierCode.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierCode.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierCode.Location = new System.Drawing.Point(209, 204);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.ReadOnly = true;
            this.txtSupplierCode.Size = new System.Drawing.Size(240, 22);
            this.txtSupplierCode.TabIndex = 8;
            this.txtSupplierCode.Visible = false;
            // 
            // frmConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(801, 369);
            this.isEnterTabAllow = true;
            this.Name = "frmConfig";
            this.Load += new System.EventHandler(this.frmConfig_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtGmrNo;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.CheckBox chkTax;
        private System.Windows.Forms.CheckBox chkvat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtPoNo;
    }
}
