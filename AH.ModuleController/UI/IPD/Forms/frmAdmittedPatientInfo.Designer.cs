namespace AH.ModuleController.UI.IPD.Forms
{
    partial class frmAdmittedPatientInfo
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPatList = new AtiqsControlLibrary.SmartDataGridView();
            this.rdoCensus = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.rdoDischargeDate = new System.Windows.Forms.RadioButton();
            this.rdoTransferDate = new System.Windows.Forms.RadioButton();
            this.rdoAdmissionDate = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboDoctorWise = new System.Windows.Forms.RadioButton();
            this.rdoFloorWise = new System.Windows.Forms.RadioButton();
            this.rdoSearchByDepartment = new System.Windows.Forms.RadioButton();
            this.rdoCurrentPat = new System.Windows.Forms.RadioButton();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblText = new System.Windows.Forms.Label();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.txtSearchItem = new AtiqsControlLibrary.SmartTextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.txtName = new AtiqsControlLibrary.SmartTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboUnit = new AtiqsControlLibrary.SmartComboBox();
            this.cboFloorNo = new AtiqsControlLibrary.SmartComboBox();
            this.cboPatDept = new AtiqsControlLibrary.SmartComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboDoctorName = new AtiqsControlLibrary.SmartComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDayCare = new System.Windows.Forms.Label();
            this.lblInpatient = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatList)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(547, 9);
            this.frmLabel.Size = new System.Drawing.Size(361, 33);
            this.frmLabel.Text = "Admitted Patient Information";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Lavender;
            this.pnlMain.Controls.Add(this.lblInpatient);
            this.pnlMain.Controls.Add(this.txtDayCare);
            this.pnlMain.Controls.Add(this.btnRefresh);
            this.pnlMain.Controls.Add(this.label9);
            this.pnlMain.Controls.Add(this.label8);
            this.pnlMain.Controls.Add(this.cboDoctorName);
            this.pnlMain.Controls.Add(this.label6);
            this.pnlMain.Controls.Add(this.label5);
            this.pnlMain.Controls.Add(this.dtpToDate);
            this.pnlMain.Controls.Add(this.dtpFromDate);
            this.pnlMain.Controls.Add(this.cboUnit);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.cboFloorNo);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.cboPatDept);
            this.pnlMain.Controls.Add(this.lblText);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.panel3);
            this.pnlMain.Controls.Add(this.dgvPatList);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.panel4);
            this.pnlMain.Location = new System.Drawing.Point(1, 54);
            this.pnlMain.Size = new System.Drawing.Size(1426, 657);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.rdoCurrentPat);
            this.pnlTop.Controls.Add(this.rdoDischargeDate);
            this.pnlTop.Size = new System.Drawing.Size(1427, 58);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            this.pnlTop.Controls.SetChildIndex(this.rdoDischargeDate, 0);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.rdoCurrentPat, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(77, 717);
            this.btnEdit.Size = new System.Drawing.Size(30, 39);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(116, 728);
            this.btnSave.Size = new System.Drawing.Size(28, 17);
            this.btnSave.TabIndex = 0;
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(57, 717);
            this.btnDelete.Size = new System.Drawing.Size(14, 39);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(150, 728);
            this.btnNew.Size = new System.Drawing.Size(31, 21);
            this.btnNew.TabIndex = 2;
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1307, 717);
            this.btnClose.TabIndex = 1;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(28, 717);
            this.btnPrint.Size = new System.Drawing.Size(23, 39);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 758);
            this.groupBox1.Size = new System.Drawing.Size(1427, 25);
            // 
            // dgvPatList
            // 
            this.dgvPatList.AllowUserToAddRows = false;
            this.dgvPatList.AllowUserToDeleteRows = false;
            this.dgvPatList.AllowUserToOrderColumns = true;
            this.dgvPatList.AllowUserToResizeColumns = false;
            this.dgvPatList.AllowUserToResizeRows = false;
            this.dgvPatList.BackgroundColor = System.Drawing.Color.White;
            this.dgvPatList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvPatList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPatList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Lavender;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPatList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPatList.Location = new System.Drawing.Point(-1, 170);
            this.dgvPatList.MultiSelect = false;
            this.dgvPatList.Name = "dgvPatList";
            this.dgvPatList.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            this.dgvPatList.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPatList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatList.Size = new System.Drawing.Size(1424, 443);
            this.dgvPatList.TabIndex = 0;
            this.dgvPatList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatList_CellContentClick);
            this.dgvPatList.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatList_CellContentDoubleClick);
            // 
            // rdoCensus
            // 
            this.rdoCensus.AutoSize = true;
            this.rdoCensus.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoCensus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCensus.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoCensus.Location = new System.Drawing.Point(99, 17);
            this.rdoCensus.Name = "rdoCensus";
            this.rdoCensus.Size = new System.Drawing.Size(155, 20);
            this.rdoCensus.TabIndex = 3;
            this.rdoCensus.TabStop = true;
            this.rdoCensus.Text = "Current Patient List";
            this.rdoCensus.UseVisualStyleBackColor = false;
            this.rdoCensus.CheckedChanged += new System.EventHandler(this.rdoCensus_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Lavender;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkViolet;
            this.label3.Location = new System.Drawing.Point(684, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 18);
            this.label3.TabIndex = 17;
            this.label3.Text = "To";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Lavender;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkViolet;
            this.label1.Location = new System.Drawing.Point(382, 144);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 18);
            this.label1.TabIndex = 16;
            this.label1.Text = "From ";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.CustomFormat = " dd/MM/ yyyy hh: mm: ss";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(745, 138);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(200, 24);
            this.dtpToDate.TabIndex = 15;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDate.CustomFormat = "dd /MM /yyyy hh: mm :ss";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(441, 140);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(217, 24);
            this.dtpFromDate.TabIndex = 14;
            // 
            // rdoDischargeDate
            // 
            this.rdoDischargeDate.AutoSize = true;
            this.rdoDischargeDate.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoDischargeDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDischargeDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoDischargeDate.Location = new System.Drawing.Point(335, 9);
            this.rdoDischargeDate.Name = "rdoDischargeDate";
            this.rdoDischargeDate.Size = new System.Drawing.Size(173, 20);
            this.rdoDischargeDate.TabIndex = 13;
            this.rdoDischargeDate.TabStop = true;
            this.rdoDischargeDate.Text = "Discharge Date Wise";
            this.rdoDischargeDate.UseVisualStyleBackColor = false;
            this.rdoDischargeDate.Visible = false;
            this.rdoDischargeDate.CheckedChanged += new System.EventHandler(this.rdoDischargeDate_CheckedChanged);
            // 
            // rdoTransferDate
            // 
            this.rdoTransferDate.AutoSize = true;
            this.rdoTransferDate.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoTransferDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoTransferDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoTransferDate.Location = new System.Drawing.Point(504, 17);
            this.rdoTransferDate.Name = "rdoTransferDate";
            this.rdoTransferDate.Size = new System.Drawing.Size(192, 20);
            this.rdoTransferDate.TabIndex = 12;
            this.rdoTransferDate.TabStop = true;
            this.rdoTransferDate.Text = "Bed Transfer Date Wise";
            this.rdoTransferDate.UseVisualStyleBackColor = false;
            this.rdoTransferDate.CheckedChanged += new System.EventHandler(this.rdoTransferDate_CheckedChanged);
            // 
            // rdoAdmissionDate
            // 
            this.rdoAdmissionDate.AutoSize = true;
            this.rdoAdmissionDate.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoAdmissionDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAdmissionDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoAdmissionDate.Location = new System.Drawing.Point(289, 17);
            this.rdoAdmissionDate.Name = "rdoAdmissionDate";
            this.rdoAdmissionDate.Size = new System.Drawing.Size(174, 20);
            this.rdoAdmissionDate.TabIndex = 11;
            this.rdoAdmissionDate.TabStop = true;
            this.rdoAdmissionDate.Text = "Admission Date Wise";
            this.rdoAdmissionDate.UseVisualStyleBackColor = false;
            this.rdoAdmissionDate.CheckedChanged += new System.EventHandler(this.rdoAdmissionDate_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.AliceBlue;
            this.groupBox2.Controls.Add(this.rdoCensus);
            this.groupBox2.Controls.Add(this.cboDoctorWise);
            this.groupBox2.Controls.Add(this.rdoTransferDate);
            this.groupBox2.Controls.Add(this.rdoAdmissionDate);
            this.groupBox2.Controls.Add(this.rdoFloorWise);
            this.groupBox2.Controls.Add(this.rdoSearchByDepartment);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBox2.Location = new System.Drawing.Point(-2, 45);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1423, 46);
            this.groupBox2.TabIndex = 18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search Criteria";
            // 
            // cboDoctorWise
            // 
            this.cboDoctorWise.AutoSize = true;
            this.cboDoctorWise.BackColor = System.Drawing.Color.AliceBlue;
            this.cboDoctorWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDoctorWise.ForeColor = System.Drawing.Color.MidnightBlue;
            this.cboDoctorWise.Location = new System.Drawing.Point(950, 17);
            this.cboDoctorWise.Name = "cboDoctorWise";
            this.cboDoctorWise.Size = new System.Drawing.Size(156, 20);
            this.cboDoctorWise.TabIndex = 18;
            this.cboDoctorWise.TabStop = true;
            this.cboDoctorWise.Text = "Doctor Name Wise";
            this.cboDoctorWise.UseVisualStyleBackColor = false;
            this.cboDoctorWise.CheckedChanged += new System.EventHandler(this.cboDoctorWise_CheckedChanged);
            // 
            // rdoFloorWise
            // 
            this.rdoFloorWise.AutoSize = true;
            this.rdoFloorWise.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoFloorWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoFloorWise.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoFloorWise.Location = new System.Drawing.Point(1172, 17);
            this.rdoFloorWise.Name = "rdoFloorWise";
            this.rdoFloorWise.Size = new System.Drawing.Size(101, 20);
            this.rdoFloorWise.TabIndex = 165;
            this.rdoFloorWise.TabStop = true;
            this.rdoFloorWise.Text = "Floor Wise";
            this.rdoFloorWise.UseVisualStyleBackColor = false;
            this.rdoFloorWise.CheckedChanged += new System.EventHandler(this.rdoFloorWise_CheckedChanged);
            // 
            // rdoSearchByDepartment
            // 
            this.rdoSearchByDepartment.AutoSize = true;
            this.rdoSearchByDepartment.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoSearchByDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoSearchByDepartment.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoSearchByDepartment.Location = new System.Drawing.Point(739, 17);
            this.rdoSearchByDepartment.Name = "rdoSearchByDepartment";
            this.rdoSearchByDepartment.Size = new System.Drawing.Size(145, 20);
            this.rdoSearchByDepartment.TabIndex = 164;
            this.rdoSearchByDepartment.TabStop = true;
            this.rdoSearchByDepartment.Text = "Department Wise";
            this.rdoSearchByDepartment.UseVisualStyleBackColor = false;
            this.rdoSearchByDepartment.CheckedChanged += new System.EventHandler(this.rdoSearchByDepartment_CheckedChanged);
            // 
            // rdoCurrentPat
            // 
            this.rdoCurrentPat.AutoSize = true;
            this.rdoCurrentPat.BackColor = System.Drawing.Color.AliceBlue;
            this.rdoCurrentPat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCurrentPat.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rdoCurrentPat.Location = new System.Drawing.Point(162, 9);
            this.rdoCurrentPat.Name = "rdoCurrentPat";
            this.rdoCurrentPat.Size = new System.Drawing.Size(155, 20);
            this.rdoCurrentPat.TabIndex = 166;
            this.rdoCurrentPat.TabStop = true;
            this.rdoCurrentPat.Text = "Current Patient List";
            this.rdoCurrentPat.UseVisualStyleBackColor = false;
            this.rdoCurrentPat.Visible = false;
            this.rdoCurrentPat.CheckedChanged += new System.EventHandler(this.rdoCurrentPat_CheckedChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.LightGreen;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(965, 134);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(262, 26);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "Search";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.ForeColor = System.Drawing.Color.Red;
            this.lblText.Location = new System.Drawing.Point(181, 625);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(43, 20);
            this.lblText.TabIndex = 15;
            this.lblText.Text = "Text";
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.smartLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.ForeColor = System.Drawing.Color.SeaShell;
            this.smartLabel1.Location = new System.Drawing.Point(632, 14);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(217, 16);
            this.smartLabel1.TabIndex = 19;
            this.smartLabel1.Text = "Search On HCN/Admission No";
            // 
            // txtSearchItem
            // 
            this.txtSearchItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchItem.Location = new System.Drawing.Point(854, 10);
            this.txtSearchItem.MaxLength = 11;
            this.txtSearchItem.Name = "txtSearchItem";
            this.txtSearchItem.Size = new System.Drawing.Size(251, 24);
            this.txtSearchItem.TabIndex = 20;
            this.txtSearchItem.TextChanged += new System.EventHandler(this.txtSearchItem_TextChanged);
            this.txtSearchItem.Leave += new System.EventHandler(this.txtSearchItem_Leave);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LimeGreen;
            this.panel3.Location = new System.Drawing.Point(11, 622);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(23, 23);
            this.panel3.TabIndex = 21;
            this.panel3.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Lavender;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(40, 625);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 22;
            this.label4.Text = "New Patient";
            this.label4.Visible = false;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.panel4.Controls.Add(this.smartLabel2);
            this.panel4.Controls.Add(this.txtName);
            this.panel4.Controls.Add(this.smartLabel1);
            this.panel4.Controls.Add(this.txtSearchItem);
            this.panel4.Location = new System.Drawing.Point(-1, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1422, 39);
            this.panel4.TabIndex = 161;
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.smartLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.ForeColor = System.Drawing.Color.SeaShell;
            this.smartLabel2.Location = new System.Drawing.Point(204, 11);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(124, 16);
            this.smartLabel2.TabIndex = 21;
            this.smartLabel2.Text = "Search By Name";
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(334, 9);
            this.txtName.MaxLength = 11;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(285, 24);
            this.txtName.TabIndex = 22;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyUp);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(376, 100);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 167;
            this.label5.Text = "Select Unit";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Enabled = false;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.ForeColor = System.Drawing.Color.Blue;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(441, 93);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(217, 26);
            this.cboUnit.TabIndex = 166;
            this.cboUnit.SelectedIndexChanged += new System.EventHandler(this.cboUnit_SelectedIndexChanged);
            // 
            // cboFloorNo
            // 
            this.cboFloorNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFloorNo.Enabled = false;
            this.cboFloorNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFloorNo.ForeColor = System.Drawing.Color.Blue;
            this.cboFloorNo.FormattingEnabled = true;
            this.cboFloorNo.Location = new System.Drawing.Point(1173, 93);
            this.cboFloorNo.Name = "cboFloorNo";
            this.cboFloorNo.Size = new System.Drawing.Size(134, 26);
            this.cboFloorNo.TabIndex = 163;
            this.cboFloorNo.SelectedIndexChanged += new System.EventHandler(this.cboFloorNo_SelectedIndexChanged);
            // 
            // cboPatDept
            // 
            this.cboPatDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPatDept.Enabled = false;
            this.cboPatDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPatDept.ForeColor = System.Drawing.Color.Blue;
            this.cboPatDept.FormattingEnabled = true;
            this.cboPatDept.Location = new System.Drawing.Point(125, 93);
            this.cboPatDept.Name = "cboPatDept";
            this.cboPatDept.Size = new System.Drawing.Size(217, 26);
            this.cboPatDept.TabIndex = 162;
            this.cboPatDept.SelectedIndexChanged += new System.EventHandler(this.cboPatDept_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(24, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 13);
            this.label6.TabIndex = 168;
            this.label6.Text = "Select Department";
            // 
            // cboDoctorName
            // 
            this.cboDoctorName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctorName.Enabled = false;
            this.cboDoctorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDoctorName.ForeColor = System.Drawing.Color.Blue;
            this.cboDoctorName.FormattingEnabled = true;
            this.cboDoctorName.Location = new System.Drawing.Point(745, 93);
            this.cboDoctorName.Name = "cboDoctorName";
            this.cboDoctorName.Size = new System.Drawing.Size(324, 26);
            this.cboDoctorName.TabIndex = 169;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.DarkBlue;
            this.label8.Location = new System.Drawing.Point(666, 100);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 13);
            this.label8.TabIndex = 170;
            this.label8.Text = "Select Doctor";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.DarkBlue;
            this.label9.Location = new System.Drawing.Point(1098, 100);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 13);
            this.label9.TabIndex = 171;
            this.label9.Text = "Select Floor";
            // 
            // txtDayCare
            // 
            this.txtDayCare.AutoSize = true;
            this.txtDayCare.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDayCare.ForeColor = System.Drawing.Color.Red;
            this.txtDayCare.Location = new System.Drawing.Point(1178, 625);
            this.txtDayCare.Name = "txtDayCare";
            this.txtDayCare.Size = new System.Drawing.Size(43, 20);
            this.txtDayCare.TabIndex = 172;
            this.txtDayCare.Text = "Text";
            // 
            // lblInpatient
            // 
            this.lblInpatient.AutoSize = true;
            this.lblInpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInpatient.ForeColor = System.Drawing.Color.Red;
            this.lblInpatient.Location = new System.Drawing.Point(846, 625);
            this.lblInpatient.Name = "lblInpatient";
            this.lblInpatient.Size = new System.Drawing.Size(43, 20);
            this.lblInpatient.TabIndex = 173;
            this.lblInpatient.Text = "Text";
            // 
            // frmAdmittedPatientInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1427, 783);
            this.isEnterTabAllow = true;
            this.Name = "frmAdmittedPatientInfo";
            this.Load += new System.EventHandler(this.frmAdmittedPatientInfo_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatList)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.RadioButton rdoCensus;
        private AtiqsControlLibrary.SmartDataGridView dgvPatList;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdoTransferDate;
        private System.Windows.Forms.RadioButton rdoAdmissionDate;
        private System.Windows.Forms.RadioButton rdoDischargeDate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblText;
        private AtiqsControlLibrary.SmartTextBox txtSearchItem;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton cboDoctorWise;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private AtiqsControlLibrary.SmartComboBox cboUnit;
        private AtiqsControlLibrary.SmartComboBox cboFloorNo;
        private System.Windows.Forms.RadioButton rdoFloorWise;
        private AtiqsControlLibrary.SmartComboBox cboPatDept;
        private System.Windows.Forms.RadioButton rdoSearchByDepartment;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private AtiqsControlLibrary.SmartComboBox cboDoctorName;
        private System.Windows.Forms.RadioButton rdoCurrentPat;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartTextBox txtName;
        private System.Windows.Forms.Label txtDayCare;
        private System.Windows.Forms.Label lblInpatient;

    }
}