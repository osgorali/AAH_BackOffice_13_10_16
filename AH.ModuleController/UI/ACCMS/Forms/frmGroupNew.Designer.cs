namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmGroupNew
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGroupNew));
            this.btnSearch = new System.Windows.Forms.Button();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.cboCashFlowType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.lblUnder = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboNature = new AtiqsControlLibrary.SmartComboBox();
            this.txtGroupName = new AtiqsControlLibrary.SmartTextBox();
            this.txtLedger = new AtiqsControlLibrary.SmartTextBox();
            this.lstLedger = new System.Windows.Forms.ListBox();
            this.lvwGroupList = new AtiqsControlLibrary.SmartListViewDetails();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.txtSearch = new AtiqsControlLibrary.SmartTextBox();
            this.txtSlNo = new AtiqsControlLibrary.SmartTextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.txtSlNo);
            this.pnlMain.Controls.Add(this.smartLabel5);
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.lvwGroupList);
            this.pnlMain.Controls.Add(this.lstLedger);
            this.pnlMain.Controls.Add(this.txtLedger);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.cboCashFlowType);
            this.pnlMain.Controls.Add(this.smartLabel3);
            this.pnlMain.Controls.Add(this.lblUnder);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.cboNature);
            this.pnlMain.Controls.Add(this.txtGroupName);
            this.pnlMain.Size = new System.Drawing.Size(1163, 636);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1175, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Size = new System.Drawing.Size(1175, 25);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.Location = new System.Drawing.Point(522, 203);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(33, 26);
            this.btnSearch.TabIndex = 58;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Visible = false;
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(39, 329);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(140, 20);
            this.smartLabel4.TabIndex = 57;
            this.smartLabel4.Text = "Cash Flow Type:";
            // 
            // cboCashFlowType
            // 
            this.cboCashFlowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCashFlowType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCashFlowType.ForeColor = System.Drawing.Color.Blue;
            this.cboCashFlowType.FormattingEnabled = true;
            this.cboCashFlowType.Items.AddRange(new object[] {
            "End of List",
            "Operating Activities",
            "Investing Activities",
            "Financing Activities"});
            this.cboCashFlowType.Location = new System.Drawing.Point(185, 322);
            this.cboCashFlowType.Name = "cboCashFlowType";
            this.cboCashFlowType.Size = new System.Drawing.Size(317, 26);
            this.cboCashFlowType.TabIndex = 53;
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(116, 296);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(68, 20);
            this.smartLabel3.TabIndex = 56;
            this.smartLabel3.Text = "Nature:";
            // 
            // lblUnder
            // 
            this.lblUnder.AutoSize = true;
            this.lblUnder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblUnder.Location = new System.Drawing.Point(116, 252);
            this.lblUnder.Name = "lblUnder";
            this.lblUnder.Size = new System.Drawing.Size(63, 20);
            this.lblUnder.TabIndex = 55;
            this.lblUnder.Text = "Under:";
            this.lblUnder.Visible = false;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(119, 209);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(60, 20);
            this.smartLabel1.TabIndex = 54;
            this.smartLabel1.Text = "Name:";
            // 
            // cboNature
            // 
            this.cboNature.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNature.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNature.ForeColor = System.Drawing.Color.Blue;
            this.cboNature.FormattingEnabled = true;
            this.cboNature.Items.AddRange(new object[] {
            "Assets",
            "Liabilities",
            "Income",
            "Expenses"});
            this.cboNature.Location = new System.Drawing.Point(185, 290);
            this.cboNature.Name = "cboNature";
            this.cboNature.Size = new System.Drawing.Size(317, 26);
            this.cboNature.TabIndex = 52;
            // 
            // txtGroupName
            // 
            this.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGroupName.Location = new System.Drawing.Point(185, 205);
            this.txtGroupName.MaxLength = 100;
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(317, 24);
            this.txtGroupName.TabIndex = 50;
            // 
            // txtLedger
            // 
            this.txtLedger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLedger.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLedger.Location = new System.Drawing.Point(185, 248);
            this.txtLedger.Name = "txtLedger";
            this.txtLedger.Size = new System.Drawing.Size(502, 24);
            this.txtLedger.TabIndex = 59;
            this.txtLedger.TextChanged += new System.EventHandler(this.txtLedger_TextChanged);
            this.txtLedger.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtLedger_KeyDown);
            this.txtLedger.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLedger_KeyPress);
            // 
            // lstLedger
            // 
            this.lstLedger.FormattingEnabled = true;
            this.lstLedger.Location = new System.Drawing.Point(467, 309);
            this.lstLedger.Name = "lstLedger";
            this.lstLedger.Size = new System.Drawing.Size(220, 147);
            this.lstLedger.TabIndex = 60;
            this.lstLedger.DoubleClick += new System.EventHandler(this.lstLedger_DoubleClick);
            // 
            // lvwGroupList
            // 
            this.lvwGroupList.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvwGroupList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvwGroupList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvwGroupList.Font = new System.Drawing.Font("Maiandra GD", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvwGroupList.FullRowSelect = true;
            this.lvwGroupList.GridLines = true;
            this.lvwGroupList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwGroupList.Location = new System.Drawing.Point(755, 174);
            this.lvwGroupList.Name = "lvwGroupList";
            this.lvwGroupList.Size = new System.Drawing.Size(392, 408);
            this.lvwGroupList.TabIndex = 61;
            this.lvwGroupList.UseCompatibleStateImageBehavior = false;
            this.lvwGroupList.View = System.Windows.Forms.View.Details;
            this.lvwGroupList.SelectedIndexChanged += new System.EventHandler(this.lvwGroupList_SelectedIndexChanged);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.smartLabel5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(752, 149);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(75, 18);
            this.smartLabel5.TabIndex = 142;
            this.smartLabel5.Text = "Serach:";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(834, 148);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(190, 24);
            this.txtSearch.TabIndex = 141;
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // txtSlNo
            // 
            this.txtSlNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSlNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlNo.Location = new System.Drawing.Point(617, 147);
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(100, 24);
            this.txtSlNo.TabIndex = 143;
            this.txtSlNo.Visible = false;
            // 
            // frmGroupNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1175, 623);
            this.isEnterTabAllow = true;
            this.Name = "frmGroupNew";
            this.Load += new System.EventHandler(this.frmGroupNew_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSearch;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartComboBox cboCashFlowType;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel lblUnder;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboNature;
        private AtiqsControlLibrary.SmartTextBox txtGroupName;
        private AtiqsControlLibrary.SmartTextBox txtLedger;
        private System.Windows.Forms.ListBox lstLedger;
        private AtiqsControlLibrary.SmartListViewDetails lvwGroupList;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartTextBox txtSearch;
        private AtiqsControlLibrary.SmartTextBox txtSlNo;
    }
}
