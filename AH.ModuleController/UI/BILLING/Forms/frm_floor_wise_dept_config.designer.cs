namespace AH.ModuleController.UI.ATMS.Forms
{
    partial class frmBuildingFollrConfig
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
            this.lblBuildingId = new AtiqsControlLibrary.SmartLabel();
            this.txtBuildingId = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.lvStoreLocation = new AtiqsControlLibrary.SmartListViewDetails();
            this.smartTextBox1 = new AtiqsControlLibrary.SmartTextBox();
            this.cboBuilding = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboFromFloor = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartment = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.cboUnit = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(337, 9);
            this.frmLabel.Size = new System.Drawing.Size(252, 33);
            this.frmLabel.Text = "Building Follr Config";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.cboUnit);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.cboDepartment);
            this.pnlMain.Controls.Add(this.smartLabel3);
            this.pnlMain.Controls.Add(this.cboFromFloor);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.cboBuilding);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.lblBuildingId);
            this.pnlMain.Controls.Add(this.txtBuildingId);
            this.pnlMain.Controls.Add(this.lvStoreLocation);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(903, 506);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(903, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(559, 566);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(678, 569);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(42, 567);
            this.btnDelete.Size = new System.Drawing.Size(48, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(447, 565);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(787, 568);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(96, 566);
            this.btnPrint.Size = new System.Drawing.Size(43, 39);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 609);
            this.groupBox1.Size = new System.Drawing.Size(903, 23);
            // 
            // lblBuildingId
            // 
            this.lblBuildingId.AutoSize = true;
            this.lblBuildingId.BackColor = System.Drawing.Color.Transparent;
            this.lblBuildingId.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBuildingId.Location = new System.Drawing.Point(422, 29);
            this.lblBuildingId.Name = "lblBuildingId";
            this.lblBuildingId.Size = new System.Drawing.Size(78, 15);
            this.lblBuildingId.TabIndex = 93;
            this.lblBuildingId.Text = "Building ID :";
            this.lblBuildingId.Visible = false;
            // 
            // txtBuildingId
            // 
            this.txtBuildingId.BackColor = System.Drawing.Color.Linen;
            this.txtBuildingId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuildingId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuildingId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtBuildingId.Location = new System.Drawing.Point(506, 24);
            this.txtBuildingId.Name = "txtBuildingId";
            this.txtBuildingId.ReadOnly = true;
            this.txtBuildingId.Size = new System.Drawing.Size(48, 24);
            this.txtBuildingId.TabIndex = 92;
            this.txtBuildingId.TabStop = false;
            this.txtBuildingId.Visible = false;
            // 
            // lvStoreLocation
            // 
            this.lvStoreLocation.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvStoreLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvStoreLocation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvStoreLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvStoreLocation.FullRowSelect = true;
            this.lvStoreLocation.GridLines = true;
            this.lvStoreLocation.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvStoreLocation.Location = new System.Drawing.Point(-1, 197);
            this.lvStoreLocation.Name = "lvStoreLocation";
            this.lvStoreLocation.Size = new System.Drawing.Size(903, 305);
            this.lvStoreLocation.TabIndex = 91;
            this.lvStoreLocation.UseCompatibleStateImageBehavior = false;
            this.lvStoreLocation.View = System.Windows.Forms.View.Details;
            this.lvStoreLocation.SelectedIndexChanged += new System.EventHandler(this.lvStoreLocation_SelectedIndexChanged);
            // 
            // smartTextBox1
            // 
            this.smartTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.smartTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smartTextBox1.Location = new System.Drawing.Point(0, 0);
            this.smartTextBox1.Name = "smartTextBox1";
            this.smartTextBox1.Size = new System.Drawing.Size(100, 24);
            this.smartTextBox1.TabIndex = 0;
            // 
            // cboBuilding
            // 
            this.cboBuilding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuilding.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuilding.ForeColor = System.Drawing.Color.Blue;
            this.cboBuilding.FormattingEnabled = true;
            this.cboBuilding.Location = new System.Drawing.Point(266, 55);
            this.cboBuilding.Name = "cboBuilding";
            this.cboBuilding.Size = new System.Drawing.Size(288, 26);
            this.cboBuilding.TabIndex = 99;
            this.cboBuilding.SelectedIndexChanged += new System.EventHandler(this.cboBuilding_SelectedIndexChanged);
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(202, 61);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(62, 15);
            this.smartLabel1.TabIndex = 98;
            this.smartLabel1.Text = "Building :";
            // 
            // cboFromFloor
            // 
            this.cboFromFloor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFromFloor.ForeColor = System.Drawing.Color.Blue;
            this.cboFromFloor.FormattingEnabled = true;
            this.cboFromFloor.Location = new System.Drawing.Point(266, 87);
            this.cboFromFloor.Name = "cboFromFloor";
            this.cboFromFloor.Size = new System.Drawing.Size(288, 26);
            this.cboFromFloor.TabIndex = 101;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(221, 93);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(43, 15);
            this.smartLabel2.TabIndex = 100;
            this.smartLabel2.Text = "Floor :";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(266, 119);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(288, 26);
            this.cboDepartment.TabIndex = 103;
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(185, 125);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(78, 15);
            this.smartLabel3.TabIndex = 102;
            this.smartLabel3.Text = "Department :";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.ForeColor = System.Drawing.Color.Blue;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(266, 151);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(288, 26);
            this.cboUnit.TabIndex = 105;
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(229, 157);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(34, 15);
            this.smartLabel4.TabIndex = 104;
            this.smartLabel4.Text = "Unit:";
            // 
            // frmBuildingFollrConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(903, 632);
            this.isEnterTabAllow = true;
            this.Name = "frmBuildingFollrConfig";
            this.Load += new System.EventHandler(this.frmStoreLocation_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel lblBuildingId;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtBuildingId;
        private AtiqsControlLibrary.SmartListViewDetails lvStoreLocation;
        private AtiqsControlLibrary.SmartTextBox smartTextBox1;
        private AtiqsControlLibrary.SmartComboBox cboBuilding;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboFromFloor;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartComboBox cboUnit;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private AtiqsControlLibrary.SmartComboBox cboDepartment;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
    }
}
