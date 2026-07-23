namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmSubLedgerTree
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSubLedgerTree));
            this.tvwGroup = new AtiqsControlLibrary.SmartTreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.treeviewprint = new System.Windows.Forms.TreeView();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(229, 9);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.treeviewprint);
            this.pnlMain.Controls.Add(this.tvwGroup);
            this.pnlMain.Size = new System.Drawing.Size(646, 664);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(647, 58);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(316, 578);
            this.btnEdit.Size = new System.Drawing.Size(110, 39);
            this.btnEdit.Text = "Export";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(83, 574);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(23, 574);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(200, 578);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(538, 578);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(428, 578);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 622);
            this.groupBox1.Size = new System.Drawing.Size(647, 25);
            // 
            // tvwGroup
            // 
            this.tvwGroup.BackColor = System.Drawing.Color.LightYellow;
            this.tvwGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tvwGroup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tvwGroup.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.tvwGroup.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tvwGroup.ForeColor = System.Drawing.Color.RoyalBlue;
            this.tvwGroup.ImageIndex = 0;
            this.tvwGroup.ImageList = this.imageList1;
            this.tvwGroup.LineColor = System.Drawing.Color.Crimson;
            this.tvwGroup.Location = new System.Drawing.Point(5, 149);
            this.tvwGroup.Name = "tvwGroup";
            this.tvwGroup.SelectedImageIndex = 0;
            this.tvwGroup.Size = new System.Drawing.Size(634, 508);
            this.tvwGroup.TabIndex = 1;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "FOLDRS01.ICO");
            this.imageList1.Images.SetKeyName(1, "DATA16.ICO");
            this.imageList1.Images.SetKeyName(2, "Text.ico");
            // 
            // treeviewprint
            // 
            this.treeviewprint.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeviewprint.Location = new System.Drawing.Point(119, 49);
            this.treeviewprint.Name = "treeviewprint";
            this.treeviewprint.Size = new System.Drawing.Size(407, 564);
            this.treeviewprint.TabIndex = 17;
            this.treeviewprint.Visible = false;
            // 
            // frmSubLedgerTree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(647, 647);
            this.isEnterTabAllow = true;
            this.Name = "frmSubLedgerTree";
            this.Load += new System.EventHandler(this.frmSubLedgerTree_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartTreeView tvwGroup;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TreeView treeviewprint;
    }
}
