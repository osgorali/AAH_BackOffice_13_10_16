namespace AH.ModuleController.UI.PHRMS.Forms
{
    partial class frmDrugDose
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.smartLabel12 = new AtiqsControlLibrary.SmartLabel();
            this.dgvDrugDose = new AtiqsControlLibrary.SmartDataGridView();
            this.txtDrugName = new AtiqsControlLibrary.SmartTextBox();
            this.txtDrugCompany = new AtiqsControlLibrary.SmartTextBox();
            this.txtDrugGroup = new AtiqsControlLibrary.SmartTextBox();
            this.txtDrugUnit = new AtiqsControlLibrary.SmartTextBox();
            this.txtDrugPacket = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtDrugID = new AtiqsControlLibrary.SmartTextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvGenericName = new AtiqsControlLibrary.SmartDataGridView();
            this.txtGenericID = new AtiqsControlLibrary.SmartTextBox();
            this.txtGenericName = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lvDrugMaster = new AtiqsControlLibrary.SmartListViewDetails();
            this.lvDrugDose = new AtiqsControlLibrary.SmartListViewDetails();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnRouteAdd = new System.Windows.Forms.Button();
            this.btnRouteFormRefresh = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.smartLabel17 = new AtiqsControlLibrary.SmartLabel();
            this.cboConsumption = new AtiqsControlLibrary.SmartComboBox();
            this.txtConsQty = new AtiqsControlLibrary.SmartNumericTextBox();
            this.smartLabel14 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel23 = new AtiqsControlLibrary.SmartLabel();
            this.btnConsFormAdd = new System.Windows.Forms.Button();
            this.btnConsFormRefresh = new System.Windows.Forms.Button();
            this.smartLabel16 = new AtiqsControlLibrary.SmartLabel();
            this.cboAgeGroup = new AtiqsControlLibrary.SmartComboBox();
            this.cboRoute = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel15 = new AtiqsControlLibrary.SmartLabel();
            this.txtDose = new AtiqsControlLibrary.SmartTextBox();
            this.smartLabel18 = new AtiqsControlLibrary.SmartLabel();
            this.cboMeal = new AtiqsControlLibrary.SmartComboBox();
            this.cboDurationIndicator = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel22 = new AtiqsControlLibrary.SmartLabel();
            this.txtMinUseDuration = new AtiqsControlLibrary.SmartNumericTextBox();
            this.cboHM = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel19 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel21 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel20 = new AtiqsControlLibrary.SmartLabel();
            this.cboBeforeOrAfter = new AtiqsControlLibrary.SmartComboBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDrugDose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenericName)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTopClose
            // 
            this.btnTopClose.Location = new System.Drawing.Point(853, 6);
            this.btnTopClose.TabIndex = 43;
            this.btnTopClose.TabStop = false;
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(473, 6);
            this.frmLabel.Size = new System.Drawing.Size(239, 33);
            this.frmLabel.Text = "Drug Dose(Modify)";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnRouteAdd);
            this.pnlMain.Controls.Add(this.btnRouteFormRefresh);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.smartLabel17);
            this.pnlMain.Controls.Add(this.cboConsumption);
            this.pnlMain.Controls.Add(this.txtConsQty);
            this.pnlMain.Controls.Add(this.smartLabel14);
            this.pnlMain.Controls.Add(this.smartLabel23);
            this.pnlMain.Controls.Add(this.btnConsFormAdd);
            this.pnlMain.Controls.Add(this.btnConsFormRefresh);
            this.pnlMain.Controls.Add(this.smartLabel16);
            this.pnlMain.Controls.Add(this.cboAgeGroup);
            this.pnlMain.Controls.Add(this.cboRoute);
            this.pnlMain.Controls.Add(this.smartLabel15);
            this.pnlMain.Controls.Add(this.txtDose);
            this.pnlMain.Controls.Add(this.smartLabel18);
            this.pnlMain.Controls.Add(this.cboMeal);
            this.pnlMain.Controls.Add(this.cboDurationIndicator);
            this.pnlMain.Controls.Add(this.smartLabel22);
            this.pnlMain.Controls.Add(this.txtMinUseDuration);
            this.pnlMain.Controls.Add(this.cboHM);
            this.pnlMain.Controls.Add(this.smartLabel19);
            this.pnlMain.Controls.Add(this.smartLabel21);
            this.pnlMain.Controls.Add(this.smartLabel20);
            this.pnlMain.Controls.Add(this.cboBeforeOrAfter);
            this.pnlMain.Controls.Add(this.dgvGenericName);
            this.pnlMain.Controls.Add(this.groupBox3);
            this.pnlMain.Controls.Add(this.txtGenericName);
            this.pnlMain.Controls.Add(this.txtGenericID);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.smartLabel2);
            this.pnlMain.Controls.Add(this.smartLabel12);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Location = new System.Drawing.Point(1, 51);
            this.pnlMain.Size = new System.Drawing.Size(1184, 620);
            this.pnlMain.Click += new System.EventHandler(this.pnlMain_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1186, 51);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(523, 674);
            this.btnEdit.Size = new System.Drawing.Size(33, 39);
            this.btnEdit.TabIndex = 74;
            this.btnEdit.TabStop = false;
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(957, 677);
            this.btnSave.TabIndex = 9;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(18, 677);
            this.btnDelete.Size = new System.Drawing.Size(36, 39);
            this.btnDelete.TabIndex = 66;
            this.btnDelete.TabStop = false;
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(843, 677);
            this.btnNew.TabIndex = 77;
            this.btnNew.TabStop = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1070, 677);
            this.btnClose.TabIndex = 61;
            this.btnClose.TabStop = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(278, 677);
            this.btnPrint.Size = new System.Drawing.Size(30, 39);
            this.btnPrint.TabIndex = 58;
            this.btnPrint.TabStop = false;
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 716);
            this.groupBox1.Size = new System.Drawing.Size(1186, 23);
            // 
            // smartLabel12
            // 
            this.smartLabel12.AutoSize = true;
            this.smartLabel12.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel12.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel12.Location = new System.Drawing.Point(13, 16);
            this.smartLabel12.Name = "smartLabel12";
            this.smartLabel12.Size = new System.Drawing.Size(74, 15);
            this.smartLabel12.TabIndex = 55;
            this.smartLabel12.Text = "Generic ID :";
            // 
            // dgvDrugDose
            // 
            this.dgvDrugDose.AllowUserToAddRows = false;
            this.dgvDrugDose.AllowUserToDeleteRows = false;
            this.dgvDrugDose.AllowUserToOrderColumns = true;
            this.dgvDrugDose.AllowUserToResizeColumns = false;
            this.dgvDrugDose.AllowUserToResizeRows = false;
            this.dgvDrugDose.BackgroundColor = System.Drawing.Color.White;
            this.dgvDrugDose.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvDrugDose.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDrugDose.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDrugDose.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDrugDose.Location = new System.Drawing.Point(171, 674);
            this.dgvDrugDose.MultiSelect = false;
            this.dgvDrugDose.Name = "dgvDrugDose";
            this.dgvDrugDose.RowHeadersVisible = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            this.dgvDrugDose.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDrugDose.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDrugDose.Size = new System.Drawing.Size(41, 29);
            this.dgvDrugDose.TabIndex = 86;
            this.dgvDrugDose.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDrugDose_CellClick);
            this.dgvDrugDose.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvDrugDose_KeyPress);
            // 
            // txtDrugName
            // 
            this.txtDrugName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugName.Location = new System.Drawing.Point(380, 686);
            this.txtDrugName.Name = "txtDrugName";
            this.txtDrugName.ReadOnly = true;
            this.txtDrugName.Size = new System.Drawing.Size(38, 24);
            this.txtDrugName.TabIndex = 88;
            this.txtDrugName.TabStop = false;
            this.txtDrugName.Visible = false;
            // 
            // txtDrugCompany
            // 
            this.txtDrugCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugCompany.Location = new System.Drawing.Point(104, 674);
            this.txtDrugCompany.Name = "txtDrugCompany";
            this.txtDrugCompany.Size = new System.Drawing.Size(32, 24);
            this.txtDrugCompany.TabIndex = 15;
            this.txtDrugCompany.Visible = false;
            // 
            // txtDrugGroup
            // 
            this.txtDrugGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugGroup.Location = new System.Drawing.Point(92, 686);
            this.txtDrugGroup.Name = "txtDrugGroup";
            this.txtDrugGroup.Size = new System.Drawing.Size(32, 24);
            this.txtDrugGroup.TabIndex = 16;
            this.txtDrugGroup.Visible = false;
            // 
            // txtDrugUnit
            // 
            this.txtDrugUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugUnit.Location = new System.Drawing.Point(133, 674);
            this.txtDrugUnit.Name = "txtDrugUnit";
            this.txtDrugUnit.Size = new System.Drawing.Size(32, 24);
            this.txtDrugUnit.TabIndex = 17;
            this.txtDrugUnit.Visible = false;
            // 
            // txtDrugPacket
            // 
            this.txtDrugPacket.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugPacket.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugPacket.Location = new System.Drawing.Point(124, 691);
            this.txtDrugPacket.Name = "txtDrugPacket";
            this.txtDrugPacket.Size = new System.Drawing.Size(32, 24);
            this.txtDrugPacket.TabIndex = 18;
            this.txtDrugPacket.Visible = false;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(13, 46);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(92, 15);
            this.smartLabel2.TabIndex = 87;
            this.smartLabel2.Text = "Generic Name :";
            // 
            // txtDrugID
            // 
            this.txtDrugID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDrugID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugID.Location = new System.Drawing.Point(434, 686);
            this.txtDrugID.Name = "txtDrugID";
            this.txtDrugID.Size = new System.Drawing.Size(38, 24);
            this.txtDrugID.TabIndex = 105;
            this.txtDrugID.Visible = false;
            this.txtDrugID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDrugID_KeyDown_1);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.DarkGreen;
            this.btnShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.Font = new System.Drawing.Font("Georgia", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Location = new System.Drawing.Point(225, 11);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(53, 25);
            this.btnShow.TabIndex = 176;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dgvGenericName
            // 
            this.dgvGenericName.AllowUserToAddRows = false;
            this.dgvGenericName.AllowUserToDeleteRows = false;
            this.dgvGenericName.AllowUserToOrderColumns = true;
            this.dgvGenericName.AllowUserToResizeColumns = false;
            this.dgvGenericName.AllowUserToResizeRows = false;
            this.dgvGenericName.BackgroundColor = System.Drawing.Color.White;
            this.dgvGenericName.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvGenericName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvGenericName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGenericName.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvGenericName.Location = new System.Drawing.Point(116, 71);
            this.dgvGenericName.MultiSelect = false;
            this.dgvGenericName.Name = "dgvGenericName";
            this.dgvGenericName.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            this.dgvGenericName.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvGenericName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGenericName.Size = new System.Drawing.Size(234, 33);
            this.dgvGenericName.TabIndex = 178;
            this.dgvGenericName.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGenericName_CellContentClick);
            this.dgvGenericName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvGenericName_KeyPress);
            // 
            // txtGenericID
            // 
            this.txtGenericID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenericID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenericID.Location = new System.Drawing.Point(116, 11);
            this.txtGenericID.Name = "txtGenericID";
            this.txtGenericID.Size = new System.Drawing.Size(110, 24);
            this.txtGenericID.TabIndex = 177;
            this.txtGenericID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGenericID_KeyDown);
            // 
            // txtGenericName
            // 
            this.txtGenericName.BackColor = System.Drawing.Color.Linen;
            this.txtGenericName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenericName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenericName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtGenericName.Location = new System.Drawing.Point(116, 41);
            this.txtGenericName.Name = "txtGenericName";
            this.txtGenericName.ReadOnly = true;
            this.txtGenericName.Size = new System.Drawing.Size(369, 24);
            this.txtGenericName.TabIndex = 179;
            this.txtGenericName.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lvDrugMaster);
            this.groupBox2.Location = new System.Drawing.Point(3, 130);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(495, 485);
            this.groupBox2.TabIndex = 180;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Drugs";
            // 
            // lvDrugMaster
            // 
            this.lvDrugMaster.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvDrugMaster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvDrugMaster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvDrugMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvDrugMaster.FullRowSelect = true;
            this.lvDrugMaster.GridLines = true;
            this.lvDrugMaster.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDrugMaster.Location = new System.Drawing.Point(8, 19);
            this.lvDrugMaster.Name = "lvDrugMaster";
            this.lvDrugMaster.Size = new System.Drawing.Size(479, 460);
            this.lvDrugMaster.TabIndex = 0;
            this.lvDrugMaster.UseCompatibleStateImageBehavior = false;
            this.lvDrugMaster.View = System.Windows.Forms.View.Details;
            this.lvDrugMaster.SelectedIndexChanged += new System.EventHandler(this.lvDrugMaster_SelectedIndexChanged);
            // 
            // lvDrugDose
            // 
            this.lvDrugDose.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvDrugDose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvDrugDose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvDrugDose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvDrugDose.FullRowSelect = true;
            this.lvDrugDose.GridLines = true;
            this.lvDrugDose.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDrugDose.Location = new System.Drawing.Point(8, 17);
            this.lvDrugDose.Name = "lvDrugDose";
            this.lvDrugDose.Size = new System.Drawing.Size(641, 462);
            this.lvDrugDose.TabIndex = 84;
            this.lvDrugDose.UseCompatibleStateImageBehavior = false;
            this.lvDrugDose.View = System.Windows.Forms.View.Details;
            this.lvDrugDose.SelectedIndexChanged += new System.EventHandler(this.lvDrugDose_SelectedIndexChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lvDrugDose);
            this.groupBox3.Location = new System.Drawing.Point(511, 130);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(663, 485);
            this.groupBox3.TabIndex = 181;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Drug Dose";
            // 
            // btnRouteAdd
            // 
            this.btnRouteAdd.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRouteAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRouteAdd.ForeColor = System.Drawing.Color.White;
            this.btnRouteAdd.Location = new System.Drawing.Point(840, 83);
            this.btnRouteAdd.Name = "btnRouteAdd";
            this.btnRouteAdd.Size = new System.Drawing.Size(19, 26);
            this.btnRouteAdd.TabIndex = 205;
            this.btnRouteAdd.Text = "+";
            this.btnRouteAdd.UseVisualStyleBackColor = false;
            // 
            // btnRouteFormRefresh
            // 
            this.btnRouteFormRefresh.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnRouteFormRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRouteFormRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRouteFormRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRouteFormRefresh.Location = new System.Drawing.Point(859, 84);
            this.btnRouteFormRefresh.Name = "btnRouteFormRefresh";
            this.btnRouteFormRefresh.Size = new System.Drawing.Size(24, 24);
            this.btnRouteFormRefresh.TabIndex = 206;
            this.btnRouteFormRefresh.Text = "..";
            this.btnRouteFormRefresh.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(1101, 84);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(59, 24);
            this.btnAdd.TabIndex = 204;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // smartLabel17
            // 
            this.smartLabel17.AutoSize = true;
            this.smartLabel17.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel17.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel17.Location = new System.Drawing.Point(669, 14);
            this.smartLabel17.Name = "smartLabel17";
            this.smartLabel17.Size = new System.Drawing.Size(41, 15);
            this.smartLabel17.TabIndex = 200;
            this.smartLabel17.Text = "Dose :";
            // 
            // cboConsumption
            // 
            this.cboConsumption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboConsumption.ForeColor = System.Drawing.Color.Blue;
            this.cboConsumption.FormattingEnabled = true;
            this.cboConsumption.Location = new System.Drawing.Point(955, 83);
            this.cboConsumption.Name = "cboConsumption";
            this.cboConsumption.Size = new System.Drawing.Size(101, 26);
            this.cboConsumption.TabIndex = 182;
            // 
            // txtConsQty
            // 
            this.txtConsQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConsQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsQty.Location = new System.Drawing.Point(884, 84);
            this.txtConsQty.Name = "txtConsQty";
            this.txtConsQty.Size = new System.Drawing.Size(69, 24);
            this.txtConsQty.TabIndex = 203;
            // 
            // smartLabel14
            // 
            this.smartLabel14.AutoSize = true;
            this.smartLabel14.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel14.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel14.Location = new System.Drawing.Point(956, 62);
            this.smartLabel14.Name = "smartLabel14";
            this.smartLabel14.Size = new System.Drawing.Size(74, 15);
            this.smartLabel14.TabIndex = 183;
            this.smartLabel14.Text = "Cons Form :";
            // 
            // smartLabel23
            // 
            this.smartLabel23.AutoSize = true;
            this.smartLabel23.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel23.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel23.Location = new System.Drawing.Point(883, 62);
            this.smartLabel23.Name = "smartLabel23";
            this.smartLabel23.Size = new System.Drawing.Size(65, 15);
            this.smartLabel23.TabIndex = 202;
            this.smartLabel23.Text = "Cons Qty :";
            // 
            // btnConsFormAdd
            // 
            this.btnConsFormAdd.BackColor = System.Drawing.Color.ForestGreen;
            this.btnConsFormAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsFormAdd.ForeColor = System.Drawing.Color.White;
            this.btnConsFormAdd.Location = new System.Drawing.Point(1055, 83);
            this.btnConsFormAdd.Name = "btnConsFormAdd";
            this.btnConsFormAdd.Size = new System.Drawing.Size(19, 26);
            this.btnConsFormAdd.TabIndex = 184;
            this.btnConsFormAdd.Text = "+";
            this.btnConsFormAdd.UseVisualStyleBackColor = false;
            // 
            // btnConsFormRefresh
            // 
            this.btnConsFormRefresh.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnConsFormRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsFormRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsFormRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnConsFormRefresh.Location = new System.Drawing.Point(1074, 84);
            this.btnConsFormRefresh.Name = "btnConsFormRefresh";
            this.btnConsFormRefresh.Size = new System.Drawing.Size(24, 24);
            this.btnConsFormRefresh.TabIndex = 185;
            this.btnConsFormRefresh.Text = "..";
            this.btnConsFormRefresh.UseVisualStyleBackColor = false;
            // 
            // smartLabel16
            // 
            this.smartLabel16.AutoSize = true;
            this.smartLabel16.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel16.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel16.Location = new System.Drawing.Point(727, 62);
            this.smartLabel16.Name = "smartLabel16";
            this.smartLabel16.Size = new System.Drawing.Size(46, 15);
            this.smartLabel16.TabIndex = 201;
            this.smartLabel16.Text = "Route :";
            // 
            // cboAgeGroup
            // 
            this.cboAgeGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAgeGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAgeGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboAgeGroup.FormattingEnabled = true;
            this.cboAgeGroup.Location = new System.Drawing.Point(512, 35);
            this.cboAgeGroup.Name = "cboAgeGroup";
            this.cboAgeGroup.Size = new System.Drawing.Size(155, 26);
            this.cboAgeGroup.TabIndex = 186;
            // 
            // cboRoute
            // 
            this.cboRoute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoute.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRoute.ForeColor = System.Drawing.Color.Blue;
            this.cboRoute.FormattingEnabled = true;
            this.cboRoute.Items.AddRange(new object[] {
            "select"});
            this.cboRoute.Location = new System.Drawing.Point(722, 83);
            this.cboRoute.Name = "cboRoute";
            this.cboRoute.Size = new System.Drawing.Size(118, 26);
            this.cboRoute.TabIndex = 199;
            // 
            // smartLabel15
            // 
            this.smartLabel15.AutoSize = true;
            this.smartLabel15.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel15.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel15.Location = new System.Drawing.Point(516, 14);
            this.smartLabel15.Name = "smartLabel15";
            this.smartLabel15.Size = new System.Drawing.Size(73, 15);
            this.smartLabel15.TabIndex = 187;
            this.smartLabel15.Text = "Age Group :";
            // 
            // txtDose
            // 
            this.txtDose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDose.Location = new System.Drawing.Point(668, 36);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(115, 24);
            this.txtDose.TabIndex = 188;
            this.txtDose.Text = "0+0+0";
            // 
            // smartLabel18
            // 
            this.smartLabel18.AutoSize = true;
            this.smartLabel18.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel18.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel18.Location = new System.Drawing.Point(593, 62);
            this.smartLabel18.Name = "smartLabel18";
            this.smartLabel18.Size = new System.Drawing.Size(56, 15);
            this.smartLabel18.TabIndex = 198;
            this.smartLabel18.Text = "Dur Ind :";
            // 
            // cboMeal
            // 
            this.cboMeal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMeal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMeal.ForeColor = System.Drawing.Color.Blue;
            this.cboMeal.FormattingEnabled = true;
            this.cboMeal.Location = new System.Drawing.Point(1037, 35);
            this.cboMeal.Name = "cboMeal";
            this.cboMeal.Size = new System.Drawing.Size(123, 26);
            this.cboMeal.TabIndex = 191;
            // 
            // cboDurationIndicator
            // 
            this.cboDurationIndicator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDurationIndicator.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDurationIndicator.ForeColor = System.Drawing.Color.Blue;
            this.cboDurationIndicator.FormattingEnabled = true;
            this.cboDurationIndicator.Location = new System.Drawing.Point(592, 83);
            this.cboDurationIndicator.Name = "cboDurationIndicator";
            this.cboDurationIndicator.Size = new System.Drawing.Size(129, 26);
            this.cboDurationIndicator.TabIndex = 196;
            // 
            // smartLabel22
            // 
            this.smartLabel22.AutoSize = true;
            this.smartLabel22.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel22.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel22.Location = new System.Drawing.Point(1039, 14);
            this.smartLabel22.Name = "smartLabel22";
            this.smartLabel22.Size = new System.Drawing.Size(44, 15);
            this.smartLabel22.TabIndex = 192;
            this.smartLabel22.Text = "Meal  :";
            // 
            // txtMinUseDuration
            // 
            this.txtMinUseDuration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinUseDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinUseDuration.Location = new System.Drawing.Point(516, 84);
            this.txtMinUseDuration.Name = "txtMinUseDuration";
            this.txtMinUseDuration.Size = new System.Drawing.Size(75, 24);
            this.txtMinUseDuration.TabIndex = 195;
            // 
            // cboHM
            // 
            this.cboHM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHM.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboHM.ForeColor = System.Drawing.Color.Blue;
            this.cboHM.FormattingEnabled = true;
            this.cboHM.Location = new System.Drawing.Point(923, 35);
            this.cboHM.Name = "cboHM";
            this.cboHM.Size = new System.Drawing.Size(114, 26);
            this.cboHM.TabIndex = 190;
            // 
            // smartLabel19
            // 
            this.smartLabel19.AutoSize = true;
            this.smartLabel19.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel19.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel19.Location = new System.Drawing.Point(518, 62);
            this.smartLabel19.Name = "smartLabel19";
            this.smartLabel19.Size = new System.Drawing.Size(61, 15);
            this.smartLabel19.TabIndex = 197;
            this.smartLabel19.Text = "Min Dur :";
            // 
            // smartLabel21
            // 
            this.smartLabel21.AutoSize = true;
            this.smartLabel21.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel21.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel21.Location = new System.Drawing.Point(924, 14);
            this.smartLabel21.Name = "smartLabel21";
            this.smartLabel21.Size = new System.Drawing.Size(63, 15);
            this.smartLabel21.TabIndex = 193;
            this.smartLabel21.Text = "Duration :";
            // 
            // smartLabel20
            // 
            this.smartLabel20.AutoSize = true;
            this.smartLabel20.BackColor = System.Drawing.Color.Transparent;
            this.smartLabel20.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel20.Location = new System.Drawing.Point(788, 14);
            this.smartLabel20.Name = "smartLabel20";
            this.smartLabel20.Size = new System.Drawing.Size(65, 15);
            this.smartLabel20.TabIndex = 194;
            this.smartLabel20.Text = "B/A Meal :";
            // 
            // cboBeforeOrAfter
            // 
            this.cboBeforeOrAfter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBeforeOrAfter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBeforeOrAfter.ForeColor = System.Drawing.Color.Blue;
            this.cboBeforeOrAfter.FormattingEnabled = true;
            this.cboBeforeOrAfter.Location = new System.Drawing.Point(786, 35);
            this.cboBeforeOrAfter.Name = "cboBeforeOrAfter";
            this.cboBeforeOrAfter.Size = new System.Drawing.Size(136, 26);
            this.cboBeforeOrAfter.TabIndex = 189;
            // 
            // frmDrugDose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1186, 739);
            this.Controls.Add(this.txtDrugPacket);
            this.Controls.Add(this.txtDrugUnit);
            this.Controls.Add(this.txtDrugGroup);
            this.Controls.Add(this.txtDrugCompany);
            this.Controls.Add(this.txtDrugID);
            this.Controls.Add(this.dgvDrugDose);
            this.Controls.Add(this.txtDrugName);
            this.isEnterTabAllow = true;
            this.KeyPreview = false;
            this.Name = "frmDrugDose";
            this.Load += new System.EventHandler(this.frmDrugDose_Load);
            this.Controls.SetChildIndex(this.txtDrugName, 0);
            this.Controls.SetChildIndex(this.dgvDrugDose, 0);
            this.Controls.SetChildIndex(this.txtDrugID, 0);
            this.Controls.SetChildIndex(this.txtDrugCompany, 0);
            this.Controls.SetChildIndex(this.txtDrugGroup, 0);
            this.Controls.SetChildIndex(this.txtDrugUnit, 0);
            this.Controls.SetChildIndex(this.txtDrugPacket, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDrugDose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenericName)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AtiqsControlLibrary.SmartLabel smartLabel12;
        private AtiqsControlLibrary.SmartDataGridView dgvDrugDose;
        private AtiqsControlLibrary.SmartTextBox txtDrugName;
        private AtiqsControlLibrary.SmartTextBox txtDrugCompany;
        private AtiqsControlLibrary.SmartTextBox txtDrugGroup;
        private AtiqsControlLibrary.SmartTextBox txtDrugUnit;
        private AtiqsControlLibrary.SmartTextBox txtDrugPacket;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartTextBox txtDrugID;
        private System.Windows.Forms.Button btnShow;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtGenericName;
        private AtiqsControlLibrary.SmartDataGridView dgvGenericName;
        private AtiqsControlLibrary.SmartTextBox txtGenericID;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartListViewDetails lvDrugMaster;
        private System.Windows.Forms.GroupBox groupBox3;
        private AtiqsControlLibrary.SmartListViewDetails lvDrugDose;
        private System.Windows.Forms.Button btnRouteAdd;
        private System.Windows.Forms.Button btnRouteFormRefresh;
        private System.Windows.Forms.Button btnAdd;
        private AtiqsControlLibrary.SmartLabel smartLabel17;
        private AtiqsControlLibrary.SmartComboBox cboConsumption;
        private AtiqsControlLibrary.SmartNumericTextBox txtConsQty;
        private AtiqsControlLibrary.SmartLabel smartLabel14;
        private AtiqsControlLibrary.SmartLabel smartLabel23;
        private System.Windows.Forms.Button btnConsFormAdd;
        private System.Windows.Forms.Button btnConsFormRefresh;
        private AtiqsControlLibrary.SmartLabel smartLabel16;
        private AtiqsControlLibrary.SmartComboBox cboAgeGroup;
        private AtiqsControlLibrary.SmartComboBox cboRoute;
        private AtiqsControlLibrary.SmartLabel smartLabel15;
        private AtiqsControlLibrary.SmartTextBox txtDose;
        private AtiqsControlLibrary.SmartLabel smartLabel18;
        private AtiqsControlLibrary.SmartComboBox cboMeal;
        private AtiqsControlLibrary.SmartComboBox cboDurationIndicator;
        private AtiqsControlLibrary.SmartLabel smartLabel22;
        private AtiqsControlLibrary.SmartNumericTextBox txtMinUseDuration;
        private AtiqsControlLibrary.SmartComboBox cboHM;
        private AtiqsControlLibrary.SmartLabel smartLabel19;
        private AtiqsControlLibrary.SmartLabel smartLabel21;
        private AtiqsControlLibrary.SmartLabel smartLabel20;
        private AtiqsControlLibrary.SmartComboBox cboBeforeOrAfter;
    }
}
