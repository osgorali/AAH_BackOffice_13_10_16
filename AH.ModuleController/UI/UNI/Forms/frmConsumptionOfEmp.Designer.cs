namespace AH.ModuleController.UI.UNI.Forms
{
    partial class frmConsumptionOfEmp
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.labelSlrate = new AtiqsControlLibrary.SmartLabel();
            this.labelRackrate = new AtiqsControlLibrary.SmartLabel();
            this.labelDiscount = new AtiqsControlLibrary.SmartLabel();
            this.labelVat = new AtiqsControlLibrary.SmartLabel();
            this.txtRemQty = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtProdCompName = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtProdPackName = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtProdUnitName = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtProdGroupName = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtProductionPacketID = new AtiqsControlLibrary.SmartTextBox();
            this.txtProductionGroupID = new AtiqsControlLibrary.SmartTextBox();
            this.txtProductionCompanyID = new AtiqsControlLibrary.SmartTextBox();
            this.labelRate = new AtiqsControlLibrary.SmartLabel();
            this.txtStock = new AtiqsControlLibrary.SmartLabel();
            this.txtSlNo = new AtiqsControlLibrary.SmartTextBox();
            this.txtStoreLocation = new AtiqsControlLibrary.SmartLabel();
            this.txtDepartment = new AtiqsControlLibrary.SmartLabel();
            this.txtUnit = new AtiqsControlLibrary.SmartLabel();
            this.txtBrandID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtModelID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtStoreTypeID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtMajorGroupID = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtEmpID = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel17 = new AtiqsControlLibrary.SmartLabel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvEmpConsumpInfo = new System.Windows.Forms.DataGridView();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpConsumpInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(112, 9);
            this.frmLabel.Size = new System.Drawing.Size(540, 33);
            this.frmLabel.Text = "Consumption Record of Individual Employee";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.dgvEmpConsumpInfo);
            this.pnlMain.Controls.Add(this.lblInfo);
            this.pnlMain.Controls.Add(this.smartLabel17);
            this.pnlMain.Controls.Add(this.txtEmpID);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(831, 690);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(831, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(349, 767);
            this.btnEdit.Size = new System.Drawing.Size(33, 19);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(592, 755);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(336, 756);
            this.btnDelete.Size = new System.Drawing.Size(37, 19);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(483, 755);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(706, 756);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(19, 759);
            this.btnPrint.Size = new System.Drawing.Size(25, 25);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 799);
            this.groupBox1.Size = new System.Drawing.Size(831, 25);
            // 
            // labelSlrate
            // 
            this.labelSlrate.AutoSize = true;
            this.labelSlrate.BackColor = System.Drawing.Color.Transparent;
            this.labelSlrate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelSlrate.Location = new System.Drawing.Point(317, 777);
            this.labelSlrate.Name = "labelSlrate";
            this.labelSlrate.Size = new System.Drawing.Size(14, 15);
            this.labelSlrate.TabIndex = 147;
            this.labelSlrate.Text = "0";
            this.labelSlrate.Visible = false;
            // 
            // labelRackrate
            // 
            this.labelRackrate.AutoSize = true;
            this.labelRackrate.BackColor = System.Drawing.Color.Transparent;
            this.labelRackrate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelRackrate.Location = new System.Drawing.Point(289, 777);
            this.labelRackrate.Name = "labelRackrate";
            this.labelRackrate.Size = new System.Drawing.Size(14, 15);
            this.labelRackrate.TabIndex = 146;
            this.labelRackrate.Text = "0";
            this.labelRackrate.Visible = false;
            // 
            // labelDiscount
            // 
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.BackColor = System.Drawing.Color.Transparent;
            this.labelDiscount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelDiscount.Location = new System.Drawing.Point(267, 747);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(14, 15);
            this.labelDiscount.TabIndex = 145;
            this.labelDiscount.Text = "0";
            this.labelDiscount.Visible = false;
            // 
            // labelVat
            // 
            this.labelVat.AutoSize = true;
            this.labelVat.BackColor = System.Drawing.Color.Transparent;
            this.labelVat.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelVat.Location = new System.Drawing.Point(247, 760);
            this.labelVat.Name = "labelVat";
            this.labelVat.Size = new System.Drawing.Size(14, 15);
            this.labelVat.TabIndex = 144;
            this.labelVat.Text = "0";
            this.labelVat.Visible = false;
            // 
            // txtRemQty
            // 
            this.txtRemQty.BackColor = System.Drawing.Color.Linen;
            this.txtRemQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtRemQty.Location = new System.Drawing.Point(274, 750);
            this.txtRemQty.Name = "txtRemQty";
            this.txtRemQty.ReadOnly = true;
            this.txtRemQty.Size = new System.Drawing.Size(43, 24);
            this.txtRemQty.TabIndex = 143;
            this.txtRemQty.TabStop = false;
            this.txtRemQty.Visible = false;
            // 
            // txtProdCompName
            // 
            this.txtProdCompName.BackColor = System.Drawing.Color.Linen;
            this.txtProdCompName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProdCompName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProdCompName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtProdCompName.Location = new System.Drawing.Point(210, 750);
            this.txtProdCompName.Name = "txtProdCompName";
            this.txtProdCompName.ReadOnly = true;
            this.txtProdCompName.Size = new System.Drawing.Size(30, 24);
            this.txtProdCompName.TabIndex = 142;
            this.txtProdCompName.TabStop = false;
            this.txtProdCompName.Visible = false;
            // 
            // txtProdPackName
            // 
            this.txtProdPackName.BackColor = System.Drawing.Color.Linen;
            this.txtProdPackName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProdPackName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProdPackName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtProdPackName.Location = new System.Drawing.Point(174, 750);
            this.txtProdPackName.Name = "txtProdPackName";
            this.txtProdPackName.ReadOnly = true;
            this.txtProdPackName.Size = new System.Drawing.Size(30, 24);
            this.txtProdPackName.TabIndex = 141;
            this.txtProdPackName.TabStop = false;
            this.txtProdPackName.Visible = false;
            // 
            // txtProdUnitName
            // 
            this.txtProdUnitName.BackColor = System.Drawing.Color.Linen;
            this.txtProdUnitName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProdUnitName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProdUnitName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtProdUnitName.Location = new System.Drawing.Point(156, 750);
            this.txtProdUnitName.Name = "txtProdUnitName";
            this.txtProdUnitName.ReadOnly = true;
            this.txtProdUnitName.Size = new System.Drawing.Size(30, 24);
            this.txtProdUnitName.TabIndex = 140;
            this.txtProdUnitName.TabStop = false;
            this.txtProdUnitName.Visible = false;
            // 
            // txtProdGroupName
            // 
            this.txtProdGroupName.BackColor = System.Drawing.Color.Linen;
            this.txtProdGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProdGroupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProdGroupName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtProdGroupName.Location = new System.Drawing.Point(128, 750);
            this.txtProdGroupName.Name = "txtProdGroupName";
            this.txtProdGroupName.ReadOnly = true;
            this.txtProdGroupName.Size = new System.Drawing.Size(30, 24);
            this.txtProdGroupName.TabIndex = 139;
            this.txtProdGroupName.TabStop = false;
            this.txtProdGroupName.Visible = false;
            // 
            // txtProductionPacketID
            // 
            this.txtProductionPacketID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductionPacketID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductionPacketID.Location = new System.Drawing.Point(75, 750);
            this.txtProductionPacketID.Name = "txtProductionPacketID";
            this.txtProductionPacketID.ReadOnly = true;
            this.txtProductionPacketID.Size = new System.Drawing.Size(31, 24);
            this.txtProductionPacketID.TabIndex = 138;
            this.txtProductionPacketID.Visible = false;
            // 
            // txtProductionGroupID
            // 
            this.txtProductionGroupID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductionGroupID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductionGroupID.Location = new System.Drawing.Point(528, 756);
            this.txtProductionGroupID.Name = "txtProductionGroupID";
            this.txtProductionGroupID.ReadOnly = true;
            this.txtProductionGroupID.Size = new System.Drawing.Size(21, 24);
            this.txtProductionGroupID.TabIndex = 136;
            this.txtProductionGroupID.Visible = false;
            // 
            // txtProductionCompanyID
            // 
            this.txtProductionCompanyID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductionCompanyID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductionCompanyID.Location = new System.Drawing.Point(100, 750);
            this.txtProductionCompanyID.Name = "txtProductionCompanyID";
            this.txtProductionCompanyID.ReadOnly = true;
            this.txtProductionCompanyID.Size = new System.Drawing.Size(29, 24);
            this.txtProductionCompanyID.TabIndex = 137;
            this.txtProductionCompanyID.Visible = false;
            // 
            // labelRate
            // 
            this.labelRate.AutoSize = true;
            this.labelRate.BackColor = System.Drawing.Color.Transparent;
            this.labelRate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelRate.Location = new System.Drawing.Point(267, 765);
            this.labelRate.Name = "labelRate";
            this.labelRate.Size = new System.Drawing.Size(14, 15);
            this.labelRate.TabIndex = 148;
            this.labelRate.Text = "0";
            this.labelRate.Visible = false;
            // 
            // txtStock
            // 
            this.txtStock.AutoSize = true;
            this.txtStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtStock.Location = new System.Drawing.Point(555, 765);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(40, 13);
            this.txtStock.TabIndex = 149;
            this.txtStock.Text = "Stock";
            this.txtStock.Visible = false;
            // 
            // txtSlNo
            // 
            this.txtSlNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSlNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlNo.Location = new System.Drawing.Point(601, 760);
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.ReadOnly = true;
            this.txtSlNo.Size = new System.Drawing.Size(27, 24);
            this.txtSlNo.TabIndex = 150;
            this.txtSlNo.Visible = false;
            // 
            // txtStoreLocation
            // 
            this.txtStoreLocation.AutoSize = true;
            this.txtStoreLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtStoreLocation.Location = new System.Drawing.Point(638, 767);
            this.txtStoreLocation.Name = "txtStoreLocation";
            this.txtStoreLocation.Size = new System.Drawing.Size(62, 13);
            this.txtStoreLocation.TabIndex = 151;
            this.txtStoreLocation.Text = "Pharmacy";
            this.txtStoreLocation.Visible = false;
            // 
            // txtDepartment
            // 
            this.txtDepartment.AutoSize = true;
            this.txtDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtDepartment.ForeColor = System.Drawing.Color.RoyalBlue;
            this.txtDepartment.Location = new System.Drawing.Point(55, 775);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(74, 15);
            this.txtDepartment.TabIndex = 317;
            this.txtDepartment.Text = "Department";
            this.txtDepartment.Visible = false;
            // 
            // txtUnit
            // 
            this.txtUnit.AutoSize = true;
            this.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.txtUnit.Location = new System.Drawing.Point(147, 776);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(32, 15);
            this.txtUnit.TabIndex = 318;
            this.txtUnit.Text = "Unit";
            this.txtUnit.Visible = false;
            // 
            // txtBrandID
            // 
            this.txtBrandID.BackColor = System.Drawing.Color.Linen;
            this.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBrandID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrandID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtBrandID.Location = new System.Drawing.Point(398, 759);
            this.txtBrandID.Name = "txtBrandID";
            this.txtBrandID.ReadOnly = true;
            this.txtBrandID.Size = new System.Drawing.Size(27, 24);
            this.txtBrandID.TabIndex = 319;
            this.txtBrandID.TabStop = false;
            this.txtBrandID.Visible = false;
            // 
            // txtModelID
            // 
            this.txtModelID.BackColor = System.Drawing.Color.Linen;
            this.txtModelID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModelID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModelID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtModelID.Location = new System.Drawing.Point(431, 756);
            this.txtModelID.Name = "txtModelID";
            this.txtModelID.ReadOnly = true;
            this.txtModelID.Size = new System.Drawing.Size(27, 24);
            this.txtModelID.TabIndex = 320;
            this.txtModelID.TabStop = false;
            this.txtModelID.Visible = false;
            // 
            // txtStoreTypeID
            // 
            this.txtStoreTypeID.BackColor = System.Drawing.Color.Linen;
            this.txtStoreTypeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStoreTypeID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStoreTypeID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtStoreTypeID.Location = new System.Drawing.Point(461, 755);
            this.txtStoreTypeID.Name = "txtStoreTypeID";
            this.txtStoreTypeID.ReadOnly = true;
            this.txtStoreTypeID.Size = new System.Drawing.Size(27, 24);
            this.txtStoreTypeID.TabIndex = 321;
            this.txtStoreTypeID.TabStop = false;
            this.txtStoreTypeID.Visible = false;
            // 
            // txtMajorGroupID
            // 
            this.txtMajorGroupID.BackColor = System.Drawing.Color.Linen;
            this.txtMajorGroupID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMajorGroupID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMajorGroupID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtMajorGroupID.Location = new System.Drawing.Point(495, 756);
            this.txtMajorGroupID.Name = "txtMajorGroupID";
            this.txtMajorGroupID.ReadOnly = true;
            this.txtMajorGroupID.Size = new System.Drawing.Size(27, 24);
            this.txtMajorGroupID.TabIndex = 322;
            this.txtMajorGroupID.TabStop = false;
            this.txtMajorGroupID.Visible = false;
            // 
            // txtEmpID
            // 
            this.txtEmpID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.ForeColor = System.Drawing.Color.Magenta;
            this.txtEmpID.Location = new System.Drawing.Point(18, 35);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(131, 24);
            this.txtEmpID.TabIndex = 13;
            this.txtEmpID.TextChanged += new System.EventHandler(this.txtEmpID_TextChanged);
            // 
            // smartLabel17
            // 
            this.smartLabel17.AutoSize = true;
            this.smartLabel17.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel17.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel17.ForeColor = System.Drawing.Color.Magenta;
            this.smartLabel17.Location = new System.Drawing.Point(20, 19);
            this.smartLabel17.Name = "smartLabel17";
            this.smartLabel17.Size = new System.Drawing.Size(81, 15);
            this.smartLabel17.TabIndex = 339;
            this.smartLabel17.Text = "Employee ID :";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.Magenta;
            this.lblInfo.Location = new System.Drawing.Point(160, 35);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(33, 17);
            this.lblInfo.TabIndex = 341;
            this.lblInfo.Text = "info";
            // 
            // dgvEmpConsumpInfo
            // 
            this.dgvEmpConsumpInfo.BackgroundColor = System.Drawing.Color.Cyan;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmpConsumpInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEmpConsumpInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpConsumpInfo.GridColor = System.Drawing.Color.LightCyan;
            this.dgvEmpConsumpInfo.Location = new System.Drawing.Point(18, 95);
            this.dgvEmpConsumpInfo.Name = "dgvEmpConsumpInfo";
            this.dgvEmpConsumpInfo.Size = new System.Drawing.Size(795, 579);
            this.dgvEmpConsumpInfo.TabIndex = 1;
            // 
            // frmConsumptionOfEmp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(831, 824);
            this.Controls.Add(this.txtMajorGroupID);
            this.Controls.Add(this.txtStoreTypeID);
            this.Controls.Add(this.txtModelID);
            this.Controls.Add(this.txtBrandID);
            this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.txtStoreLocation);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.txtSlNo);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.labelRate);
            this.Controls.Add(this.labelSlrate);
            this.Controls.Add(this.labelRackrate);
            this.Controls.Add(this.labelDiscount);
            this.Controls.Add(this.labelVat);
            this.Controls.Add(this.txtRemQty);
            this.Controls.Add(this.txtProdCompName);
            this.Controls.Add(this.txtProdPackName);
            this.Controls.Add(this.txtProdUnitName);
            this.Controls.Add(this.txtProdGroupName);
            this.Controls.Add(this.txtProductionPacketID);
            this.Controls.Add(this.txtProductionGroupID);
            this.Controls.Add(this.txtProductionCompanyID);
            this.isEnterTabAllow = true;
            this.KeyPreview = false;
            this.Name = "frmConsumptionOfEmp";
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.txtProductionCompanyID, 0);
            this.Controls.SetChildIndex(this.txtProductionGroupID, 0);
            this.Controls.SetChildIndex(this.txtProductionPacketID, 0);
            this.Controls.SetChildIndex(this.txtProdGroupName, 0);
            this.Controls.SetChildIndex(this.txtProdUnitName, 0);
            this.Controls.SetChildIndex(this.txtProdPackName, 0);
            this.Controls.SetChildIndex(this.txtProdCompName, 0);
            this.Controls.SetChildIndex(this.txtRemQty, 0);
            this.Controls.SetChildIndex(this.labelVat, 0);
            this.Controls.SetChildIndex(this.labelDiscount, 0);
            this.Controls.SetChildIndex(this.labelRackrate, 0);
            this.Controls.SetChildIndex(this.labelSlrate, 0);
            this.Controls.SetChildIndex(this.labelRate, 0);
            this.Controls.SetChildIndex(this.txtStock, 0);
            this.Controls.SetChildIndex(this.txtSlNo, 0);
            this.Controls.SetChildIndex(this.txtDepartment, 0);
            this.Controls.SetChildIndex(this.txtStoreLocation, 0);
            this.Controls.SetChildIndex(this.txtUnit, 0);
            this.Controls.SetChildIndex(this.txtBrandID, 0);
            this.Controls.SetChildIndex(this.txtModelID, 0);
            this.Controls.SetChildIndex(this.txtStoreTypeID, 0);
            this.Controls.SetChildIndex(this.txtMajorGroupID, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpConsumpInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel labelSlrate;
        private AtiqsControlLibrary.SmartLabel labelRackrate;
        private AtiqsControlLibrary.SmartLabel labelDiscount;
        private AtiqsControlLibrary.SmartLabel labelVat;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtRemQty;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtProdCompName;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtProdPackName;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtProdUnitName;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtProdGroupName;
        private AtiqsControlLibrary.SmartTextBox txtProductionPacketID;
        private AtiqsControlLibrary.SmartTextBox txtProductionGroupID;
        private AtiqsControlLibrary.SmartTextBox txtProductionCompanyID;
        private AtiqsControlLibrary.SmartLabel labelRate;
        private AtiqsControlLibrary.SmartLabel txtStock;
        private AtiqsControlLibrary.SmartTextBox txtSlNo;
        private AtiqsControlLibrary.SmartLabel txtStoreLocation;
        private AtiqsControlLibrary.SmartLabel txtUnit;
        private AtiqsControlLibrary.SmartLabel txtDepartment;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtBrandID;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtModelID;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtStoreTypeID;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtMajorGroupID;
        private AtiqsControlLibrary.SmartLabel smartLabel17;
        private AtiqsControlLibrary.SmartTextBox txtEmpID;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvEmpConsumpInfo;
    }
}
