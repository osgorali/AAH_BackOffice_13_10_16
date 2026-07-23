namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmListofCompnay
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
            this.LvwBranchList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(314, 9);
            this.frmLabel.Size = new System.Drawing.Size(177, 33);
            this.frmLabel.Text = "List of Branch";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.LvwBranchList);
            this.pnlMain.Size = new System.Drawing.Size(809, 419);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(809, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(340, 338);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(227, 338);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(453, 338);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(114, 338);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(675, 338);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(564, 338);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 390);
            this.groupBox1.Size = new System.Drawing.Size(809, 25);
            // 
            // LvwBranchList
            // 
            this.LvwBranchList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.LvwBranchList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LvwBranchList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.LvwBranchList.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LvwBranchList.ForeColor = System.Drawing.Color.Blue;
            this.LvwBranchList.FullRowSelect = true;
            this.LvwBranchList.GridLines = true;
            this.LvwBranchList.Location = new System.Drawing.Point(11, 150);
            this.LvwBranchList.Name = "LvwBranchList";
            this.LvwBranchList.Size = new System.Drawing.Size(783, 262);
            this.LvwBranchList.TabIndex = 19;
            this.LvwBranchList.UseCompatibleStateImageBehavior = false;
            this.LvwBranchList.View = System.Windows.Forms.View.Details;
            this.LvwBranchList.SelectedIndexChanged += new System.EventHandler(this.LvwBranchList_SelectedIndexChanged);
            this.LvwBranchList.DoubleClick += new System.EventHandler(this.LvwBranchList_DoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Code";
            this.columnHeader1.Width = 70;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Company Name";
            this.columnHeader2.Width = 700;
            // 
            // frmListofCompnay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(809, 415);
            this.isEnterTabAllow = true;
            this.Name = "frmListofCompnay";
            this.Load += new System.EventHandler(this.frmListofCompnay_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView LvwBranchList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}
