namespace AH.ModuleController.UI.ACCMS.Reports.ParameterForms
{
    partial class frmACCMSReportMain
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Ledger Wise");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Group Wise");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Voucher Wise");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Final Accounts");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Cost  Category");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Cash Flow");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Reports", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6});
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Revenue");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Hospital Revenue", new System.Windows.Forms.TreeNode[] {
            treeNode8});
            this.treeview = new AtiqsControlLibrary.SmartTreeView();
            this.grpMrSelection = new System.Windows.Forms.GroupBox();
            this.txtMrNo = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtStartDate = new System.Windows.Forms.DateTimePicker();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.chkDetails = new System.Windows.Forms.CheckBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.grpMrSelection.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(652, 491);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(540, 491);
            this.btnPrint.Visible = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(311, 8);
            this.frmLabel.Size = new System.Drawing.Size(108, 32);
            this.frmLabel.Text = "Reports";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.chkDetails);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.grpMrSelection);
            this.pnlMain.Controls.Add(this.treeview);
            this.pnlMain.Size = new System.Drawing.Size(839, 436);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(801, 57);
            // 
            // treeview
            // 
            this.treeview.BackColor = System.Drawing.Color.LightYellow;
            this.treeview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.treeview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.treeview.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.treeview.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeview.ForeColor = System.Drawing.Color.RoyalBlue;
            this.treeview.LineColor = System.Drawing.Color.Crimson;
            this.treeview.Location = new System.Drawing.Point(38, 20);
            this.treeview.Name = "treeview";
            treeNode1.Name = "Node1";
            treeNode1.Text = "Ledger Wise";
            treeNode2.Name = "Node2";
            treeNode2.Text = "Group Wise";
            treeNode3.Name = "Node3";
            treeNode3.Text = "Voucher Wise";
            treeNode4.Name = "Node4";
            treeNode4.Text = "Final Accounts";
            treeNode5.Name = "Node7";
            treeNode5.Text = "Cost  Category";
            treeNode6.Name = "Node8";
            treeNode6.Text = "Cash Flow";
            treeNode7.Name = "Node0";
            treeNode7.Text = "Reports";
            treeNode8.Name = "Node9";
            treeNode8.Text = "Revenue";
            treeNode9.Name = "Node8";
            treeNode9.Text = "Hospital Revenue";
            this.treeview.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode9});
            this.treeview.Size = new System.Drawing.Size(249, 400);
            this.treeview.TabIndex = 0;
            this.treeview.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeview_AfterSelect);
            // 
            // grpMrSelection
            // 
            this.grpMrSelection.Controls.Add(this.txtMrNo);
            this.grpMrSelection.Location = new System.Drawing.Point(377, 145);
            this.grpMrSelection.Name = "grpMrSelection";
            this.grpMrSelection.Size = new System.Drawing.Size(355, 62);
            this.grpMrSelection.TabIndex = 1;
            this.grpMrSelection.TabStop = false;
            this.grpMrSelection.Text = "Mr No";
            this.grpMrSelection.Visible = false;
            // 
            // txtMrNo
            // 
            this.txtMrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMrNo.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMrNo.Location = new System.Drawing.Point(17, 23);
            this.txtMrNo.Name = "txtMrNo";
            this.txtMrNo.Size = new System.Drawing.Size(325, 22);
            this.txtMrNo.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtEndDate);
            this.groupBox2.Controls.Add(this.dtStartDate);
            this.groupBox2.Controls.Add(this.lvlStartDate);
            this.groupBox2.Controls.Add(this.lvlEndDate);
            this.groupBox2.Location = new System.Drawing.Point(382, 257);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(337, 137);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Visible = false;
            // 
            // dtEndDate
            // 
            this.dtEndDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.Location = new System.Drawing.Point(123, 71);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(184, 26);
            this.dtEndDate.TabIndex = 22;
            // 
            // dtStartDate
            // 
            this.dtStartDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.Location = new System.Drawing.Point(123, 40);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(184, 26);
            this.dtStartDate.TabIndex = 21;
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(43, 45);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(71, 18);
            this.lvlStartDate.TabIndex = 19;
            this.lvlStartDate.Text = "Start Date:";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(47, 75);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(67, 18);
            this.lvlEndDate.TabIndex = 20;
            this.lvlEndDate.Text = "End Date:";
            // 
            // chkDetails
            // 
            this.chkDetails.AutoSize = true;
            this.chkDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDetails.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkDetails.Location = new System.Drawing.Point(299, 367);
            this.chkDetails.Name = "chkDetails";
            this.chkDetails.Size = new System.Drawing.Size(55, 17);
            this.chkDetails.TabIndex = 3;
            this.chkDetails.Text = "Details";
            this.chkDetails.UseVisualStyleBackColor = true;
            this.chkDetails.Visible = false;
            // 
            // frmACCMSReportMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(801, 551);
            this.KeyPreview = false;
            this.Name = "frmACCMSReportMain";
            this.Load += new System.EventHandler(this.frmACCMSReportMain_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpMrSelection.ResumeLayout(false);
            this.grpMrSelection.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartTreeView treeview;
        private System.Windows.Forms.GroupBox grpMrSelection;
        private System.Windows.Forms.TextBox txtMrNo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dtEndDate;
        private System.Windows.Forms.DateTimePicker dtStartDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;
        private System.Windows.Forms.CheckBox chkDetails;
    }
}
