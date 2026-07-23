namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmBillTracking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBillTracking));
            this.smartLabel14 = new AtiqsControlLibrary.SmartLabel();
            this.cboStoreType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel10 = new AtiqsControlLibrary.SmartLabel();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.tvNode = new AtiqsControlLibrary.SmartTreeView();
            this.DG = new System.Windows.Forms.DataGridView();
            this.chkManual = new System.Windows.Forms.CheckBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtChallanNo = new System.Windows.Forms.TextBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.txtBillAmount = new System.Windows.Forms.TextBox();
            this.dteDate = new System.Windows.Forms.DateTimePicker();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.cboSupplierName = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(692, 9);
            this.frmLabel.Size = new System.Drawing.Size(243, 33);
            this.frmLabel.Text = "Bill  Forwad  to A/C";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.chkManual);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Controls.Add(this.smartLabel10);
            this.pnlMain.Controls.Add(this.cboYear);
            this.pnlMain.Controls.Add(this.tvNode);
            this.pnlMain.Controls.Add(this.smartLabel14);
            this.pnlMain.Controls.Add(this.cboStoreType);
            this.pnlMain.Size = new System.Drawing.Size(1747, 876);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1750, 58);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(1070, 685);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(957, 685);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(1183, 685);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(844, 685);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1406, 685);
            this.btnClose.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(1294, 685);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 790);
            this.groupBox1.Size = new System.Drawing.Size(1750, 25);
            // 
            // smartLabel14
            // 
            this.smartLabel14.AutoSize = true;
            this.smartLabel14.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel14.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel14.Location = new System.Drawing.Point(300, 150);
            this.smartLabel14.Name = "smartLabel14";
            this.smartLabel14.Size = new System.Drawing.Size(68, 15);
            this.smartLabel14.TabIndex = 290;
            this.smartLabel14.Text = "Store Type ";
            this.smartLabel14.Click += new System.EventHandler(this.smartLabel14_Click);
            // 
            // cboStoreType
            // 
            this.cboStoreType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStoreType.Font = new System.Drawing.Font("ArialMJ", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStoreType.ForeColor = System.Drawing.Color.Blue;
            this.cboStoreType.FormattingEnabled = true;
            this.cboStoreType.Location = new System.Drawing.Point(303, 170);
            this.cboStoreType.Name = "cboStoreType";
            this.cboStoreType.Size = new System.Drawing.Size(335, 26);
            this.cboStoreType.TabIndex = 289;
            this.cboStoreType.SelectedIndexChanged += new System.EventHandler(this.cboStoreType_SelectedIndexChanged);
            // 
            // smartLabel10
            // 
            this.smartLabel10.AutoSize = true;
            this.smartLabel10.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.smartLabel10.Location = new System.Drawing.Point(22, 151);
            this.smartLabel10.Name = "smartLabel10";
            this.smartLabel10.Size = new System.Drawing.Size(109, 14);
            this.smartLabel10.TabIndex = 293;
            this.smartLabel10.Text = "Selection Year:";
            // 
            // cboYear
            // 
            this.cboYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboYear.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cboYear.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboYear.ForeColor = System.Drawing.Color.Red;
            this.cboYear.FormattingEnabled = true;
            this.cboYear.Items.AddRange(new object[] {
            "2001",
            "2002",
            "2003",
            "2004",
            "2005",
            "2006",
            "2007",
            "2008",
            "2009",
            "2010",
            "2011",
            "2012",
            "2013",
            "2014",
            "2015",
            "2016",
            "2017",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030",
            "2031",
            "2032",
            "2033",
            "2034",
            "2035",
            "2036",
            "2037",
            "2038",
            "2039",
            "2040",
            "2041",
            "2042",
            "2043",
            "2044",
            "2045",
            "2046",
            "2047",
            "2048",
            "2049",
            "2050"});
            this.cboYear.Location = new System.Drawing.Point(5, 172);
            this.cboYear.Name = "cboYear";
            this.cboYear.Size = new System.Drawing.Size(255, 24);
            this.cboYear.TabIndex = 292;
            this.cboYear.SelectedIndexChanged += new System.EventHandler(this.cboYear_SelectedIndexChanged);
            // 
            // tvNode
            // 
            this.tvNode.BackColor = System.Drawing.Color.LightYellow;
            this.tvNode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tvNode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tvNode.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.tvNode.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tvNode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.tvNode.LineColor = System.Drawing.Color.Crimson;
            this.tvNode.Location = new System.Drawing.Point(5, 201);
            this.tvNode.Name = "tvNode";
            this.tvNode.Size = new System.Drawing.Size(255, 669);
            this.tvNode.TabIndex = 291;
            this.tvNode.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvNode_AfterSelect);
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(266, 250);
            this.DG.Name = "DG";
            this.DG.Size = new System.Drawing.Size(1476, 620);
            this.DG.TabIndex = 294;
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // chkManual
            // 
            this.chkManual.AutoSize = true;
            this.chkManual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkManual.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManual.ForeColor = System.Drawing.Color.Red;
            this.chkManual.Location = new System.Drawing.Point(1374, 148);
            this.chkManual.Name = "chkManual";
            this.chkManual.Size = new System.Drawing.Size(139, 22);
            this.chkManual.TabIndex = 296;
            this.chkManual.Text = "Manual Entry";
            this.chkManual.UseVisualStyleBackColor = true;
            this.chkManual.Visible = false;
            this.chkManual.Click += new System.EventHandler(this.chkManual_Click);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnShow.Image = ((System.Drawing.Image)(resources.GetObject("btnShow.Image")));
            this.btnShow.Location = new System.Drawing.Point(643, 170);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(41, 27);
            this.btnShow.TabIndex = 297;
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtChallanNo);
            this.groupBox2.Controls.Add(this.smartLabel1);
            this.groupBox2.Controls.Add(this.btnAdd);
            this.groupBox2.Controls.Add(this.smartLabel4);
            this.groupBox2.Controls.Add(this.txtBillAmount);
            this.groupBox2.Controls.Add(this.dteDate);
            this.groupBox2.Controls.Add(this.smartLabel3);
            this.groupBox2.Controls.Add(this.cboSupplierName);
            this.groupBox2.Controls.Add(this.smartLabel2);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Location = new System.Drawing.Point(271, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1210, 44);
            this.groupBox2.TabIndex = 298;
            this.groupBox2.TabStop = false;
            this.groupBox2.Visible = false;
            // 
            // txtChallanNo
            // 
            this.txtChallanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChallanNo.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChallanNo.Location = new System.Drawing.Point(98, 17);
            this.txtChallanNo.Name = "txtChallanNo";
            this.txtChallanNo.Size = new System.Drawing.Size(164, 21);
            this.txtChallanNo.TabIndex = 303;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(6, 18);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(90, 16);
            this.smartLabel1.TabIndex = 302;
            this.smartLabel1.Text = "Challan No:";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(1153, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(42, 23);
            this.btnAdd.TabIndex = 301;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(927, 17);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(70, 16);
            this.smartLabel4.TabIndex = 300;
            this.smartLabel4.Text = "Amount:";
            // 
            // txtBillAmount
            // 
            this.txtBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillAmount.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillAmount.Location = new System.Drawing.Point(1001, 15);
            this.txtBillAmount.Name = "txtBillAmount";
            this.txtBillAmount.Size = new System.Drawing.Size(139, 21);
            this.txtBillAmount.TabIndex = 299;
            // 
            // dteDate
            // 
            this.dteDate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteDate.Location = new System.Drawing.Point(789, 15);
            this.dteDate.Name = "dteDate";
            this.dteDate.Size = new System.Drawing.Size(117, 22);
            this.dteDate.TabIndex = 298;
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(738, 18);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(47, 16);
            this.smartLabel3.TabIndex = 297;
            this.smartLabel3.Text = "Date:";
            // 
            // cboSupplierName
            // 
            this.cboSupplierName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplierName.Font = new System.Drawing.Font("ArialMJ", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplierName.ForeColor = System.Drawing.Color.Blue;
            this.cboSupplierName.FormattingEnabled = true;
            this.cboSupplierName.Location = new System.Drawing.Point(390, 15);
            this.cboSupplierName.Name = "cboSupplierName";
            this.cboSupplierName.Size = new System.Drawing.Size(342, 26);
            this.cboSupplierName.TabIndex = 296;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(269, 18);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(114, 16);
            this.smartLabel2.TabIndex = 295;
            this.smartLabel2.Text = "Suppler Name:";
            // 
            // frmBillTracking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScroll = false;
            this.ClientSize = new System.Drawing.Size(1750, 815);
            this.isEnterTabAllow = true;
            this.Name = "frmBillTracking";
            this.Opacity = 1D;
            this.Load += new System.EventHandler(this.frmBillTracking_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel smartLabel14;
        private AtiqsControlLibrary.SmartComboBox cboStoreType;
        private AtiqsControlLibrary.SmartLabel smartLabel10;
        private System.Windows.Forms.ComboBox cboYear;
        private AtiqsControlLibrary.SmartTreeView tvNode;
        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.CheckBox chkManual;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnAdd;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private System.Windows.Forms.TextBox txtBillAmount;
        private System.Windows.Forms.DateTimePicker dteDate;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartComboBox cboSupplierName;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private System.Windows.Forms.TextBox txtChallanNo;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
    }
}
