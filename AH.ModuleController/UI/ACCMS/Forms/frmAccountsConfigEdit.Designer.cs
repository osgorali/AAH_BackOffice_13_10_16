namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmAccountsConfigEdit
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
            this.lvwGroupList = new AtiqsControlLibrary.SmartListViewDetails();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.txtSearch = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.txtGroupName = new AtiqsControlLibrary.SmartTextBox();
            this.txtSlNo = new AtiqsControlLibrary.SmartTextBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(177, 9);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.txtSlNo);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.txtGroupName);
            this.pnlMain.Controls.Add(this.smartLabel5);
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.lvwGroupList);
            this.pnlMain.Size = new System.Drawing.Size(568, 501);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(570, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(334, 420);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(-1, 420);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(130, 420);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(-114, 420);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(447, 420);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(86, 420);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 470);
            this.groupBox1.Size = new System.Drawing.Size(570, 25);
            // 
            // lvwGroupList
            // 
            this.lvwGroupList.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvwGroupList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvwGroupList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvwGroupList.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvwGroupList.FullRowSelect = true;
            this.lvwGroupList.GridLines = true;
            this.lvwGroupList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwGroupList.Location = new System.Drawing.Point(5, 229);
            this.lvwGroupList.Name = "lvwGroupList";
            this.lvwGroupList.Size = new System.Drawing.Size(552, 255);
            this.lvwGroupList.TabIndex = 153;
            this.lvwGroupList.UseCompatibleStateImageBehavior = false;
            this.lvwGroupList.View = System.Windows.Forms.View.Details;
            this.lvwGroupList.SelectedIndexChanged += new System.EventHandler(this.lvwGroupList_SelectedIndexChanged);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.smartLabel5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(6, 189);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(75, 18);
            this.smartLabel5.TabIndex = 155;
            this.smartLabel5.Text = "Serach:";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(85, 187);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(449, 24);
            this.txtSearch.TabIndex = 154;
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(112, 159);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(60, 20);
            this.smartLabel1.TabIndex = 157;
            this.smartLabel1.Text = "Name:";
            // 
            // txtGroupName
            // 
            this.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGroupName.Location = new System.Drawing.Point(182, 157);
            this.txtGroupName.MaxLength = 100;
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(317, 24);
            this.txtGroupName.TabIndex = 156;
            // 
            // txtSlNo
            // 
            this.txtSlNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSlNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlNo.Location = new System.Drawing.Point(5, 148);
            this.txtSlNo.MaxLength = 100;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(60, 24);
            this.txtSlNo.TabIndex = 158;
            this.txtSlNo.Visible = false;
            // 
            // frmAccountsConfigEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(570, 495);
            this.isEnterTabAllow = true;
            this.Name = "frmAccountsConfigEdit";
            this.Load += new System.EventHandler(this.frmAccountsConfigEdit_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartListViewDetails lvwGroupList;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartTextBox txtGroupName;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private AtiqsControlLibrary.SmartTextBox txtSearch;
        private AtiqsControlLibrary.SmartTextBox txtSlNo;
    }
}
