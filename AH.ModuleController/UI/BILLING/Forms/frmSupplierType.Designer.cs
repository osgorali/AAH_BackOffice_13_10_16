namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmSupplierType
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
            this.txtTypeNameEng = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTypeNameBangla = new System.Windows.Forms.TextBox();
            this.lvwContractorType = new AtiqsControlLibrary.SmartListViewDetails();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtFrmRange = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTRange = new System.Windows.Forms.TextBox();
            this.txtPercentage = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label8 = new System.Windows.Forms.Label();
            this.txtVat = new System.Windows.Forms.TextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboSupplierType = new AtiqsControlLibrary.SmartComboBox();
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Size = new System.Drawing.Size(177, 33);
            this.frmLabel.Text = "Supplier Type";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.cboSupplierType);
            this.pnlMain.Controls.Add(this.label8);
            this.pnlMain.Controls.Add(this.txtVat);
            this.pnlMain.Controls.Add(this.label6);
            this.pnlMain.Controls.Add(this.txtPercentage);
            this.pnlMain.Controls.Add(this.label5);
            this.pnlMain.Controls.Add(this.txtTRange);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.txtFrmRange);
            this.pnlMain.Controls.Add(this.txtCode);
            this.pnlMain.Controls.Add(this.lvwContractorType);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.txtTypeNameBangla);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.txtTypeNameEng);
            this.pnlMain.Size = new System.Drawing.Size(918, 636);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(924, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Enabled = false;
            this.btnEdit.Location = new System.Drawing.Point(690, 553);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(577, 553);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(122, 555);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(464, 553);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(804, 555);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(233, 555);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Size = new System.Drawing.Size(924, 25);
            // 
            // txtTypeNameEng
            // 
            this.txtTypeNameEng.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTypeNameEng.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTypeNameEng.Location = new System.Drawing.Point(232, 181);
            this.txtTypeNameEng.Name = "txtTypeNameEng";
            this.txtTypeNameEng.Size = new System.Drawing.Size(455, 27);
            this.txtTypeNameEng.TabIndex = 1;
            this.txtTypeNameEng.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTypeNameEng_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 184);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Supplier Type Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 217);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(194, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Supplier Type(Bangla):";
            // 
            // txtTypeNameBangla
            // 
            this.txtTypeNameBangla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTypeNameBangla.Font = new System.Drawing.Font("Siyam Rupali", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTypeNameBangla.Location = new System.Drawing.Point(232, 214);
            this.txtTypeNameBangla.Name = "txtTypeNameBangla";
            this.txtTypeNameBangla.Size = new System.Drawing.Size(455, 30);
            this.txtTypeNameBangla.TabIndex = 2;
            this.txtTypeNameBangla.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTypeNameBangla_KeyPress);
            // 
            // lvwContractorType
            // 
            this.lvwContractorType.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvwContractorType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvwContractorType.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.lvwContractorType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvwContractorType.Font = new System.Drawing.Font("Maiandra GD", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvwContractorType.FullRowSelect = true;
            this.lvwContractorType.GridLines = true;
            this.lvwContractorType.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwContractorType.Location = new System.Drawing.Point(20, 348);
            this.lvwContractorType.Name = "lvwContractorType";
            this.lvwContractorType.Size = new System.Drawing.Size(887, 281);
            this.lvwContractorType.TabIndex = 4;
            this.lvwContractorType.UseCompatibleStateImageBehavior = false;
            this.lvwContractorType.View = System.Windows.Forms.View.Details;
            this.lvwContractorType.SelectedIndexChanged += new System.EventHandler(this.lvwContractorType_SelectedIndexChanged);
            // 
            // columnHeader3
            // 
            this.columnHeader3.DisplayIndex = 2;
            this.columnHeader3.Text = "Code";
            this.columnHeader3.Width = 0;
            // 
            // columnHeader1
            // 
            this.columnHeader1.DisplayIndex = 0;
            this.columnHeader1.Text = "Supplier Type";
            this.columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            this.columnHeader2.DisplayIndex = 1;
            this.columnHeader2.Text = "Supplier Type Bangla";
            this.columnHeader2.Width = 200;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "From Range";
            this.columnHeader4.Width = 180;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "To Range";
            this.columnHeader5.Width = 180;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "%";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(754, 153);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 20);
            this.txtCode.TabIndex = 5;
            this.txtCode.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(107, 252);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "From Range:";
            // 
            // txtFrmRange
            // 
            this.txtFrmRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFrmRange.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFrmRange.Location = new System.Drawing.Point(232, 250);
            this.txtFrmRange.Name = "txtFrmRange";
            this.txtFrmRange.Size = new System.Drawing.Size(187, 27);
            this.txtFrmRange.TabIndex = 6;
            this.txtFrmRange.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFrmRange_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(449, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 18);
            this.label5.TabIndex = 9;
            this.label5.Text = "To Range:";
            // 
            // txtTRange
            // 
            this.txtTRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTRange.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTRange.Location = new System.Drawing.Point(545, 251);
            this.txtTRange.Name = "txtTRange";
            this.txtTRange.Size = new System.Drawing.Size(142, 27);
            this.txtTRange.TabIndex = 8;
            this.txtTRange.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTRange_KeyPress);
            // 
            // txtPercentage
            // 
            this.txtPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPercentage.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPercentage.Location = new System.Drawing.Point(232, 281);
            this.txtPercentage.Name = "txtPercentage";
            this.txtPercentage.Size = new System.Drawing.Size(187, 27);
            this.txtPercentage.TabIndex = 10;
            this.txtPercentage.Text = "0";
            this.txtPercentage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPercentage_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(140, 283);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 18);
            this.label6.TabIndex = 11;
            this.label6.Text = "Tax (%):";
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Vat";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(146, 317);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 18);
            this.label8.TabIndex = 13;
            this.label8.Text = "Vat(%):";
            // 
            // txtVat
            // 
            this.txtVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVat.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVat.Location = new System.Drawing.Point(232, 314);
            this.txtVat.Name = "txtVat";
            this.txtVat.Size = new System.Drawing.Size(187, 27);
            this.txtVat.TabIndex = 12;
            this.txtVat.Text = "0";
            this.txtVat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVat_KeyPress);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Verdana", 12F);
            this.smartLabel1.Location = new System.Drawing.Point(95, 152);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(124, 18);
            this.smartLabel1.TabIndex = 169;
            this.smartLabel1.Text = "Supplier Type:";
            // 
            // cboSupplierType
            // 
            this.cboSupplierType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplierType.Font = new System.Drawing.Font("ArialMJ", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplierType.ForeColor = System.Drawing.Color.Blue;
            this.cboSupplierType.FormattingEnabled = true;
            this.cboSupplierType.Location = new System.Drawing.Point(232, 149);
            this.cboSupplierType.Name = "cboSupplierType";
            this.cboSupplierType.Size = new System.Drawing.Size(455, 26);
            this.cboSupplierType.TabIndex = 0;
            this.cboSupplierType.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboSupplierType_KeyPress);
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Type";
            this.columnHeader8.Width = 0;
            // 
            // frmSupplierType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(924, 623);
            this.isEnterTabAllow = true;
            this.KeyPreview = false;
            this.Name = "frmSupplierType";
            this.Load += new System.EventHandler(this.frmSupplierType_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtTypeNameEng;
        private AtiqsControlLibrary.SmartListViewDetails lvwContractorType;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTypeNameBangla;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPercentage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTRange;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtFrmRange;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtVat;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboSupplierType;
        private System.Windows.Forms.ColumnHeader columnHeader8;
    }
}
