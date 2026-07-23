namespace AH.ModuleController.UI.ACCMS.Reports.ParameterForms
{
    partial class frmACCMSReportaccounts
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
            this.cboCompany = new AtiqsControlLibrary.SmartComboBox();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.dtStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtEndDate = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radIncome = new AtiqsControlLibrary.SmartRadioButton();
            this.optProfitLoss = new AtiqsControlLibrary.SmartRadioButton();
            this.optBalanceSheet = new AtiqsControlLibrary.SmartRadioButton();
            this.optTrailBalance = new AtiqsControlLibrary.SmartRadioButton();
            this.grpselectiontype = new System.Windows.Forms.GroupBox();
            this.radLedger = new AtiqsControlLibrary.SmartRadioButton();
            this.radGroup = new AtiqsControlLibrary.SmartRadioButton();
            this.chkDetails = new AtiqsControlLibrary.SmartCheckBox();
            this.grptrailBalance = new System.Windows.Forms.GroupBox();
            this.radLandscape = new System.Windows.Forms.RadioButton();
            this.radPortrait = new System.Windows.Forms.RadioButton();
            this.chkDate = new AtiqsControlLibrary.SmartCheckBox();
            this.chkNewBlncSheet = new AtiqsControlLibrary.SmartCheckBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpselectiontype.SuspendLayout();
            this.grptrailBalance.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(494, 243);
            this.btnClose.TabIndex = 4;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(380, 243);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(241, 7);
            this.frmLabel.Size = new System.Drawing.Size(195, 32);
            this.frmLabel.Text = "Final Accounts";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.chkNewBlncSheet);
            this.pnlMain.Controls.Add(this.chkDate);
            this.pnlMain.Controls.Add(this.grptrailBalance);
            this.pnlMain.Controls.Add(this.chkDetails);
            this.pnlMain.Controls.Add(this.grpselectiontype);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.dtEndDate);
            this.pnlMain.Controls.Add(this.dtStartDate);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.cboCompany);
            this.pnlMain.Controls.Add(this.lvlStartDate);
            this.pnlMain.Controls.Add(this.lvlEndDate);
            this.pnlMain.Location = new System.Drawing.Point(-1, 52);
            this.pnlMain.Size = new System.Drawing.Size(659, 188);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(656, 51);
            // 
            // cboCompany
            // 
            this.cboCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCompany.ForeColor = System.Drawing.Color.Blue;
            this.cboCompany.FormattingEnabled = true;
            this.cboCompany.Location = new System.Drawing.Point(307, 60);
            this.cboCompany.Name = "cboCompany";
            this.cboCompany.Size = new System.Drawing.Size(319, 26);
            this.cboCompany.TabIndex = 0;
            this.cboCompany.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboCompany_KeyPress);
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(226, 95);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(71, 18);
            this.lvlStartDate.TabIndex = 11;
            this.lvlStartDate.Text = "Start Date:";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(230, 125);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(67, 18);
            this.lvlEndDate.TabIndex = 12;
            this.lvlEndDate.Text = "End Date:";
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel1.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(188, 59);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(109, 18);
            this.smartLabel1.TabIndex = 13;
            this.smartLabel1.Text = "Company Name:";
            // 
            // dtStartDate
            // 
            this.dtStartDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.Location = new System.Drawing.Point(306, 90);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(184, 26);
            this.dtStartDate.TabIndex = 17;
            this.dtStartDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtStartDate_KeyPress);
            // 
            // dtEndDate
            // 
            this.dtEndDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.Location = new System.Drawing.Point(306, 121);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(184, 26);
            this.dtEndDate.TabIndex = 18;
            this.dtEndDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtEndDate_KeyPress);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radIncome);
            this.groupBox2.Controls.Add(this.optProfitLoss);
            this.groupBox2.Controls.Add(this.optBalanceSheet);
            this.groupBox2.Controls.Add(this.optTrailBalance);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(5, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(181, 159);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Report Selection";
            // 
            // radIncome
            // 
            this.radIncome.AutoSize = true;
            this.radIncome.Font = new System.Drawing.Font("Georgia", 11F);
            this.radIncome.ForeColor = System.Drawing.Color.Gray;
            this.radIncome.Location = new System.Drawing.Point(11, 129);
            this.radIncome.Name = "radIncome";
            this.radIncome.Size = new System.Drawing.Size(150, 22);
            this.radIncome.TabIndex = 21;
            this.radIncome.Text = "Income Statement";
            this.radIncome.UseVisualStyleBackColor = true;
            this.radIncome.CheckedChanged += new System.EventHandler(this.radIncome_CheckedChanged);
            // 
            // optProfitLoss
            // 
            this.optProfitLoss.AutoSize = true;
            this.optProfitLoss.Font = new System.Drawing.Font("Georgia", 11F);
            this.optProfitLoss.ForeColor = System.Drawing.Color.Gray;
            this.optProfitLoss.Location = new System.Drawing.Point(11, 97);
            this.optProfitLoss.Name = "optProfitLoss";
            this.optProfitLoss.Size = new System.Drawing.Size(111, 22);
            this.optProfitLoss.TabIndex = 20;
            this.optProfitLoss.Text = "Profit && Loss";
            this.optProfitLoss.UseVisualStyleBackColor = true;
            this.optProfitLoss.CheckedChanged += new System.EventHandler(this.optProfitLoss_CheckedChanged);
            // 
            // optBalanceSheet
            // 
            this.optBalanceSheet.AutoSize = true;
            this.optBalanceSheet.Font = new System.Drawing.Font("Georgia", 11F);
            this.optBalanceSheet.ForeColor = System.Drawing.Color.Gray;
            this.optBalanceSheet.Location = new System.Drawing.Point(11, 62);
            this.optBalanceSheet.Name = "optBalanceSheet";
            this.optBalanceSheet.Size = new System.Drawing.Size(119, 22);
            this.optBalanceSheet.TabIndex = 19;
            this.optBalanceSheet.Text = "Balance Sheet";
            this.optBalanceSheet.UseVisualStyleBackColor = true;
            this.optBalanceSheet.CheckedChanged += new System.EventHandler(this.optBalanceSheet_CheckedChanged);
            // 
            // optTrailBalance
            // 
            this.optTrailBalance.AutoSize = true;
            this.optTrailBalance.Checked = true;
            this.optTrailBalance.Font = new System.Drawing.Font("Georgia", 11F);
            this.optTrailBalance.ForeColor = System.Drawing.Color.Gray;
            this.optTrailBalance.Location = new System.Drawing.Point(11, 28);
            this.optTrailBalance.Name = "optTrailBalance";
            this.optTrailBalance.Size = new System.Drawing.Size(114, 22);
            this.optTrailBalance.TabIndex = 18;
            this.optTrailBalance.TabStop = true;
            this.optTrailBalance.Text = "Trail Balance";
            this.optTrailBalance.UseVisualStyleBackColor = true;
            this.optTrailBalance.CheckedChanged += new System.EventHandler(this.optTrailBalance_CheckedChanged);
            // 
            // grpselectiontype
            // 
            this.grpselectiontype.Controls.Add(this.radLedger);
            this.grpselectiontype.Controls.Add(this.radGroup);
            this.grpselectiontype.Location = new System.Drawing.Point(8, 177);
            this.grpselectiontype.Name = "grpselectiontype";
            this.grpselectiontype.Size = new System.Drawing.Size(166, 17);
            this.grpselectiontype.TabIndex = 21;
            this.grpselectiontype.TabStop = false;
            this.grpselectiontype.Text = "Type Selection";
            this.grpselectiontype.Visible = false;
            // 
            // radLedger
            // 
            this.radLedger.AutoSize = true;
            this.radLedger.Font = new System.Drawing.Font("Georgia", 11F);
            this.radLedger.ForeColor = System.Drawing.Color.Gray;
            this.radLedger.Location = new System.Drawing.Point(15, 42);
            this.radLedger.Name = "radLedger";
            this.radLedger.Size = new System.Drawing.Size(71, 22);
            this.radLedger.TabIndex = 1;
            this.radLedger.Text = "Ledger";
            this.radLedger.UseVisualStyleBackColor = true;
            // 
            // radGroup
            // 
            this.radGroup.AutoSize = true;
            this.radGroup.Checked = true;
            this.radGroup.Font = new System.Drawing.Font("Georgia", 11F);
            this.radGroup.ForeColor = System.Drawing.Color.Gray;
            this.radGroup.Location = new System.Drawing.Point(16, 17);
            this.radGroup.Name = "radGroup";
            this.radGroup.Size = new System.Drawing.Size(69, 22);
            this.radGroup.TabIndex = 0;
            this.radGroup.TabStop = true;
            this.radGroup.Text = "Group";
            this.radGroup.UseVisualStyleBackColor = true;
            // 
            // chkDetails
            // 
            this.chkDetails.AutoSize = true;
            this.chkDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDetails.ForeColor = System.Drawing.Color.Black;
            this.chkDetails.Location = new System.Drawing.Point(190, 17);
            this.chkDetails.Name = "chkDetails";
            this.chkDetails.Size = new System.Drawing.Size(69, 22);
            this.chkDetails.TabIndex = 22;
            this.chkDetails.Text = "Details";
            this.chkDetails.UseVisualStyleBackColor = true;
            this.chkDetails.Visible = false;
            // 
            // grptrailBalance
            // 
            this.grptrailBalance.Controls.Add(this.radLandscape);
            this.grptrailBalance.Controls.Add(this.radPortrait);
            this.grptrailBalance.Location = new System.Drawing.Point(520, 103);
            this.grptrailBalance.Name = "grptrailBalance";
            this.grptrailBalance.Size = new System.Drawing.Size(110, 73);
            this.grptrailBalance.TabIndex = 23;
            this.grptrailBalance.TabStop = false;
            // 
            // radLandscape
            // 
            this.radLandscape.AutoSize = true;
            this.radLandscape.Location = new System.Drawing.Point(16, 46);
            this.radLandscape.Name = "radLandscape";
            this.radLandscape.Size = new System.Drawing.Size(78, 17);
            this.radLandscape.TabIndex = 1;
            this.radLandscape.Text = "Landscape";
            this.radLandscape.UseVisualStyleBackColor = true;
            // 
            // radPortrait
            // 
            this.radPortrait.AutoSize = true;
            this.radPortrait.Checked = true;
            this.radPortrait.Location = new System.Drawing.Point(16, 22);
            this.radPortrait.Name = "radPortrait";
            this.radPortrait.Size = new System.Drawing.Size(58, 17);
            this.radPortrait.TabIndex = 0;
            this.radPortrait.TabStop = true;
            this.radPortrait.Text = "Portrait";
            this.radPortrait.UseVisualStyleBackColor = true;
            // 
            // chkDate
            // 
            this.chkDate.AutoSize = true;
            this.chkDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDate.ForeColor = System.Drawing.Color.Black;
            this.chkDate.Location = new System.Drawing.Point(290, 18);
            this.chkDate.Name = "chkDate";
            this.chkDate.Size = new System.Drawing.Size(56, 22);
            this.chkDate.TabIndex = 24;
            this.chkDate.Text = "Daily";
            this.chkDate.UseVisualStyleBackColor = true;
            this.chkDate.Visible = false;
            // 
            // chkNewBlncSheet
            // 
            this.chkNewBlncSheet.AutoSize = true;
            this.chkNewBlncSheet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNewBlncSheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkNewBlncSheet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNewBlncSheet.ForeColor = System.Drawing.Color.Black;
            this.chkNewBlncSheet.Location = new System.Drawing.Point(365, 18);
            this.chkNewBlncSheet.Name = "chkNewBlncSheet";
            this.chkNewBlncSheet.Size = new System.Drawing.Size(153, 22);
            this.chkNewBlncSheet.TabIndex = 25;
            this.chkNewBlncSheet.Text = "New Balance Sheet";
            this.chkNewBlncSheet.UseVisualStyleBackColor = true;
            this.chkNewBlncSheet.Visible = false;
            // 
            // frmACCMSReportaccounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(656, 311);
            this.KeyPreview = false;
            this.Name = "frmACCMSReportaccounts";
            this.Load += new System.EventHandler(this.frmACCMSReportaccounts_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpselectiontype.ResumeLayout(false);
            this.grpselectiontype.PerformLayout();
            this.grptrailBalance.ResumeLayout(false);
            this.grptrailBalance.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartComboBox cboCompany;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private System.Windows.Forms.DateTimePicker dtEndDate;
        private System.Windows.Forms.DateTimePicker dtStartDate;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartRadioButton optProfitLoss;
        private AtiqsControlLibrary.SmartRadioButton optBalanceSheet;
        private AtiqsControlLibrary.SmartRadioButton optTrailBalance;
        private System.Windows.Forms.GroupBox grpselectiontype;
        private AtiqsControlLibrary.SmartRadioButton radLedger;
        private AtiqsControlLibrary.SmartRadioButton radGroup;
        private AtiqsControlLibrary.SmartCheckBox chkDetails;
        private System.Windows.Forms.GroupBox grptrailBalance;
        private System.Windows.Forms.RadioButton radLandscape;
        private System.Windows.Forms.RadioButton radPortrait;
        private AtiqsControlLibrary.SmartRadioButton radIncome;
        private AtiqsControlLibrary.SmartCheckBox chkDate;
        private AtiqsControlLibrary.SmartCheckBox chkNewBlncSheet;
    }
}
