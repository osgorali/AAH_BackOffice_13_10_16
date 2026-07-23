namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmSupplierList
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
            this.lvwSuppList = new AtiqsControlLibrary.SmartListViewDetails();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(351, 9);
            this.frmLabel.Size = new System.Drawing.Size(159, 33);
            this.frmLabel.Text = "Supplier List";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.lvwSuppList);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.radPhramacy);
            this.pnlTop.Controls.Add(this.radInventory);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.radInventory, 0);
            this.pnlTop.Controls.SetChildIndex(this.radPhramacy, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Visible = false;
            // 
            // lvwSuppList
            // 
            this.lvwSuppList.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvwSuppList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvwSuppList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.lvwSuppList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvwSuppList.Font = new System.Drawing.Font("Maiandra GD", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvwSuppList.FullRowSelect = true;
            this.lvwSuppList.GridLines = true;
            this.lvwSuppList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwSuppList.Location = new System.Drawing.Point(5, 150);
            this.lvwSuppList.Name = "lvwSuppList";
            this.lvwSuppList.Size = new System.Drawing.Size(849, 466);
            this.lvwSuppList.TabIndex = 0;
            this.lvwSuppList.UseCompatibleStateImageBehavior = false;
            this.lvwSuppList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Supplier Name";
            this.columnHeader1.Width = 300;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Supplier Name Bangla";
            this.columnHeader2.Width = 300;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Supplier Type";
            this.columnHeader3.Width = 250;
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.radPhramacy.Location = new System.Drawing.Point(160, 22);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 183;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            this.radPhramacy.CheckedChanged += new System.EventHandler(this.radPhramacy_CheckedChanged);
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.radInventory.Location = new System.Drawing.Point(31, 22);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 182;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.CheckedChanged += new System.EventHandler(this.radInventory_CheckedChanged);
            // 
            // frmSupplierList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(864, 623);
            this.isEnterTabAllow = true;
            this.Name = "frmSupplierList";
            this.Load += new System.EventHandler(this.frmSupplierList_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartListViewDetails lvwSuppList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;

    }
}
