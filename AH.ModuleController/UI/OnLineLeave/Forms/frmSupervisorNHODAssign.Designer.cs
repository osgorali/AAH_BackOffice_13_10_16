namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    partial class frmSupervisorNHODAssign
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupervisorNHODAssign));
            this.dgvDept = new System.Windows.Forms.DataGridView();
            this.dgvUnit = new System.Windows.Forms.DataGridView();
            this.cboDeptGrp = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel1 = new AtiqsControlLibrary.SmartLabel();
            this.cboDeptType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel4 = new AtiqsControlLibrary.SmartLabel();
            this.btnShowDeptList = new System.Windows.Forms.Button();
            this.smartLabel5 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel6 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel7 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel8 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel9 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel10 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel11 = new AtiqsControlLibrary.SmartLabel();
            this.txtHOD2Name = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtSupervisor2Name = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtHOD1Name = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtSupervisor1Name = new AtiqsControlLibrary.SmartReadOnlyTextBox(this.components);
            this.txtSupervisor1 = new AtiqsControlLibrary.SmartNumericTextBox();
            this.txtSupervisor2 = new AtiqsControlLibrary.SmartNumericTextBox();
            this.txtHOD1 = new AtiqsControlLibrary.SmartNumericTextBox();
            this.txtHOD2 = new AtiqsControlLibrary.SmartNumericTextBox();
            this.smartLabel12 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel13 = new AtiqsControlLibrary.SmartLabel();
            this.btnAssignHODNSupervisor = new System.Windows.Forms.Button();
            this.smartLabel21 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartment = new AtiqsControlLibrary.SmartComboBox();
            this.cboDepartmentType = new AtiqsControlLibrary.SmartComboBox();
            this.smartLabel2 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel22 = new AtiqsControlLibrary.SmartLabel();
            this.smartLabel3 = new AtiqsControlLibrary.SmartLabel();
            this.cboDepartmentGroup = new AtiqsControlLibrary.SmartComboBox();
            this.cboUnit = new AtiqsControlLibrary.SmartComboBox();
            this.dgvSupNHODList = new System.Windows.Forms.DataGridView();
            this.smartLabel14 = new AtiqsControlLibrary.SmartLabel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupNHODList)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(719, 9);
            this.frmLabel.Size = new System.Drawing.Size(339, 33);
            this.frmLabel.Text = "Supervisor and HOD Assign";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Honeydew;
            this.pnlMain.Controls.Add(this.dgvUnit);
            this.pnlMain.Controls.Add(this.dgvDept);
            this.pnlMain.Controls.Add(this.btnAssignHODNSupervisor);
            this.pnlMain.Controls.Add(this.txtHOD2);
            this.pnlMain.Controls.Add(this.txtHOD1);
            this.pnlMain.Controls.Add(this.txtSupervisor2);
            this.pnlMain.Controls.Add(this.txtSupervisor1);
            this.pnlMain.Controls.Add(this.txtSupervisor1Name);
            this.pnlMain.Controls.Add(this.txtHOD1Name);
            this.pnlMain.Controls.Add(this.txtSupervisor2Name);
            this.pnlMain.Controls.Add(this.txtHOD2Name);
            this.pnlMain.Controls.Add(this.smartLabel11);
            this.pnlMain.Controls.Add(this.smartLabel10);
            this.pnlMain.Controls.Add(this.smartLabel9);
            this.pnlMain.Controls.Add(this.smartLabel8);
            this.pnlMain.Controls.Add(this.smartLabel6);
            this.pnlMain.Controls.Add(this.smartLabel5);
            this.pnlMain.Controls.Add(this.btnShowDeptList);
            this.pnlMain.Controls.Add(this.cboDeptGrp);
            this.pnlMain.Controls.Add(this.smartLabel1);
            this.pnlMain.Controls.Add(this.cboDeptType);
            this.pnlMain.Controls.Add(this.smartLabel4);
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.smartLabel7);
            this.pnlMain.Controls.Add(this.smartLabel12);
            this.pnlMain.Controls.Add(this.smartLabel13);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(1744, 793);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1744, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(34, 840);
            this.btnEdit.Size = new System.Drawing.Size(10, 10);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(23, 840);
            this.btnSave.Size = new System.Drawing.Size(10, 10);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(46, 840);
            this.btnDelete.Size = new System.Drawing.Size(10, 10);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(12, 840);
            this.btnNew.Size = new System.Drawing.Size(10, 10);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(74, 840);
            this.btnClose.Size = new System.Drawing.Size(10, 10);
            this.btnClose.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(58, 840);
            this.btnPrint.Size = new System.Drawing.Size(10, 10);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 850);
            this.groupBox1.Size = new System.Drawing.Size(1744, 25);
            // 
            // dgvDept
            // 
            this.dgvDept.BackgroundColor = System.Drawing.Color.OldLace;
            this.dgvDept.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDept.Location = new System.Drawing.Point(2, 71);
            this.dgvDept.Name = "dgvDept";
            this.dgvDept.Size = new System.Drawing.Size(297, 719);
            this.dgvDept.TabIndex = 214;
            this.dgvDept.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDept_CellClick);
            // 
            // dgvUnit
            // 
            this.dgvUnit.BackgroundColor = System.Drawing.Color.OldLace;
            this.dgvUnit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUnit.Location = new System.Drawing.Point(318, 71);
            this.dgvUnit.Name = "dgvUnit";
            this.dgvUnit.Size = new System.Drawing.Size(1148, 719);
            this.dgvUnit.TabIndex = 215;
            this.dgvUnit.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUnit_CellClick);
            this.dgvUnit.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUnit_CellContentClick);
            // 
            // cboDeptGrp
            // 
            this.cboDeptGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptGrp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptGrp.ForeColor = System.Drawing.Color.Blue;
            this.cboDeptGrp.FormattingEnabled = true;
            this.cboDeptGrp.Location = new System.Drawing.Point(198, 22);
            this.cboDeptGrp.Name = "cboDeptGrp";
            this.cboDeptGrp.Size = new System.Drawing.Size(208, 26);
            this.cboDeptGrp.TabIndex = 217;
            // 
            // smartLabel1
            // 
            this.smartLabel1.AutoSize = true;
            this.smartLabel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel1.Location = new System.Drawing.Point(203, 3);
            this.smartLabel1.Name = "smartLabel1";
            this.smartLabel1.Size = new System.Drawing.Size(133, 16);
            this.smartLabel1.TabIndex = 219;
            this.smartLabel1.Text = "Department Group :";
            // 
            // cboDeptType
            // 
            this.cboDeptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptType.ForeColor = System.Drawing.Color.Blue;
            this.cboDeptType.FormattingEnabled = true;
            this.cboDeptType.Location = new System.Drawing.Point(4, 22);
            this.cboDeptType.Name = "cboDeptType";
            this.cboDeptType.Size = new System.Drawing.Size(183, 26);
            this.cboDeptType.TabIndex = 216;
            this.cboDeptType.SelectedIndexChanged += new System.EventHandler(this.cboDeptType_SelectedIndexChanged);
            // 
            // smartLabel4
            // 
            this.smartLabel4.AutoSize = true;
            this.smartLabel4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel4.Location = new System.Drawing.Point(4, 3);
            this.smartLabel4.Name = "smartLabel4";
            this.smartLabel4.Size = new System.Drawing.Size(124, 16);
            this.smartLabel4.TabIndex = 218;
            this.smartLabel4.Text = "Department Type :";
            // 
            // btnShowDeptList
            // 
            this.btnShowDeptList.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnShowDeptList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowDeptList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowDeptList.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnShowDeptList.Location = new System.Drawing.Point(417, 16);
            this.btnShowDeptList.Name = "btnShowDeptList";
            this.btnShowDeptList.Size = new System.Drawing.Size(129, 33);
            this.btnShowDeptList.TabIndex = 220;
            this.btnShowDeptList.Text = "Show Dept. List";
            this.btnShowDeptList.UseVisualStyleBackColor = false;
            this.btnShowDeptList.Click += new System.EventHandler(this.btnShowDeptList_Click);
            // 
            // smartLabel5
            // 
            this.smartLabel5.AutoSize = true;
            this.smartLabel5.BackColor = System.Drawing.Color.LimeGreen;
            this.smartLabel5.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel5.Location = new System.Drawing.Point(2, 53);
            this.smartLabel5.Name = "smartLabel5";
            this.smartLabel5.Size = new System.Drawing.Size(297, 18);
            this.smartLabel5.TabIndex = 221;
            this.smartLabel5.Text = "                      Department List                      ";
            // 
            // smartLabel6
            // 
            this.smartLabel6.AutoSize = true;
            this.smartLabel6.BackColor = System.Drawing.Color.LimeGreen;
            this.smartLabel6.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel6.Location = new System.Drawing.Point(319, 53);
            this.smartLabel6.Name = "smartLabel6";
            this.smartLabel6.Size = new System.Drawing.Size(1147, 18);
            this.smartLabel6.TabIndex = 222;
            this.smartLabel6.Text = resources.GetString("smartLabel6.Text");
            // 
            // smartLabel7
            // 
            this.smartLabel7.AutoSize = true;
            this.smartLabel7.BackColor = System.Drawing.Color.LimeGreen;
            this.smartLabel7.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel7.Location = new System.Drawing.Point(299, 268);
            this.smartLabel7.Name = "smartLabel7";
            this.smartLabel7.Size = new System.Drawing.Size(21, 22);
            this.smartLabel7.TabIndex = 223;
            this.smartLabel7.Text = ">";
            // 
            // smartLabel8
            // 
            this.smartLabel8.AutoSize = true;
            this.smartLabel8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel8.Location = new System.Drawing.Point(1472, 71);
            this.smartLabel8.Name = "smartLabel8";
            this.smartLabel8.Size = new System.Drawing.Size(91, 16);
            this.smartLabel8.TabIndex = 226;
            this.smartLabel8.Text = "Supervisor 1 ";
            // 
            // smartLabel9
            // 
            this.smartLabel9.AutoSize = true;
            this.smartLabel9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel9.Location = new System.Drawing.Point(1472, 164);
            this.smartLabel9.Name = "smartLabel9";
            this.smartLabel9.Size = new System.Drawing.Size(87, 16);
            this.smartLabel9.TabIndex = 228;
            this.smartLabel9.Text = "Supervisor 2";
            // 
            // smartLabel10
            // 
            this.smartLabel10.AutoSize = true;
            this.smartLabel10.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel10.Location = new System.Drawing.Point(1472, 257);
            this.smartLabel10.Name = "smartLabel10";
            this.smartLabel10.Size = new System.Drawing.Size(51, 16);
            this.smartLabel10.TabIndex = 230;
            this.smartLabel10.Text = "HOD 1 ";
            // 
            // smartLabel11
            // 
            this.smartLabel11.AutoSize = true;
            this.smartLabel11.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel11.Location = new System.Drawing.Point(1472, 350);
            this.smartLabel11.Name = "smartLabel11";
            this.smartLabel11.Size = new System.Drawing.Size(47, 16);
            this.smartLabel11.TabIndex = 232;
            this.smartLabel11.Text = "HOD 2";
            // 
            // txtHOD2Name
            // 
            this.txtHOD2Name.BackColor = System.Drawing.Color.Linen;
            this.txtHOD2Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHOD2Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHOD2Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtHOD2Name.Location = new System.Drawing.Point(1472, 405);
            this.txtHOD2Name.Name = "txtHOD2Name";
            this.txtHOD2Name.ReadOnly = true;
            this.txtHOD2Name.Size = new System.Drawing.Size(268, 24);
            this.txtHOD2Name.TabIndex = 233;
            this.txtHOD2Name.TabStop = false;
            // 
            // txtSupervisor2Name
            // 
            this.txtSupervisor2Name.BackColor = System.Drawing.Color.Linen;
            this.txtSupervisor2Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupervisor2Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupervisor2Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtSupervisor2Name.Location = new System.Drawing.Point(1472, 221);
            this.txtSupervisor2Name.Name = "txtSupervisor2Name";
            this.txtSupervisor2Name.ReadOnly = true;
            this.txtSupervisor2Name.Size = new System.Drawing.Size(268, 24);
            this.txtSupervisor2Name.TabIndex = 234;
            this.txtSupervisor2Name.TabStop = false;
            // 
            // txtHOD1Name
            // 
            this.txtHOD1Name.BackColor = System.Drawing.Color.Linen;
            this.txtHOD1Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHOD1Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHOD1Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtHOD1Name.Location = new System.Drawing.Point(1472, 314);
            this.txtHOD1Name.Name = "txtHOD1Name";
            this.txtHOD1Name.ReadOnly = true;
            this.txtHOD1Name.Size = new System.Drawing.Size(268, 24);
            this.txtHOD1Name.TabIndex = 235;
            this.txtHOD1Name.TabStop = false;
            // 
            // txtSupervisor1Name
            // 
            this.txtSupervisor1Name.BackColor = System.Drawing.Color.Linen;
            this.txtSupervisor1Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupervisor1Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupervisor1Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtSupervisor1Name.Location = new System.Drawing.Point(1472, 128);
            this.txtSupervisor1Name.Name = "txtSupervisor1Name";
            this.txtSupervisor1Name.ReadOnly = true;
            this.txtSupervisor1Name.Size = new System.Drawing.Size(268, 24);
            this.txtSupervisor1Name.TabIndex = 236;
            this.txtSupervisor1Name.TabStop = false;
            // 
            // txtSupervisor1
            // 
            this.txtSupervisor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupervisor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupervisor1.Location = new System.Drawing.Point(1472, 91);
            this.txtSupervisor1.MaxLength = 4;
            this.txtSupervisor1.Name = "txtSupervisor1";
            this.txtSupervisor1.Size = new System.Drawing.Size(100, 24);
            this.txtSupervisor1.TabIndex = 237;
            this.txtSupervisor1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSupervisor1_KeyUp);
            // 
            // txtSupervisor2
            // 
            this.txtSupervisor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupervisor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupervisor2.Location = new System.Drawing.Point(1472, 184);
            this.txtSupervisor2.MaxLength = 4;
            this.txtSupervisor2.Name = "txtSupervisor2";
            this.txtSupervisor2.Size = new System.Drawing.Size(100, 24);
            this.txtSupervisor2.TabIndex = 238;
            this.txtSupervisor2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSupervisor2_KeyUp);
            // 
            // txtHOD1
            // 
            this.txtHOD1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHOD1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHOD1.Location = new System.Drawing.Point(1472, 277);
            this.txtHOD1.MaxLength = 4;
            this.txtHOD1.Name = "txtHOD1";
            this.txtHOD1.Size = new System.Drawing.Size(100, 24);
            this.txtHOD1.TabIndex = 239;
            this.txtHOD1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtHOD1_KeyUp);
            // 
            // txtHOD2
            // 
            this.txtHOD2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHOD2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHOD2.Location = new System.Drawing.Point(1472, 369);
            this.txtHOD2.MaxLength = 4;
            this.txtHOD2.Name = "txtHOD2";
            this.txtHOD2.Size = new System.Drawing.Size(100, 24);
            this.txtHOD2.TabIndex = 240;
            this.txtHOD2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtHOD2_KeyUp);
            // 
            // smartLabel12
            // 
            this.smartLabel12.AutoSize = true;
            this.smartLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.smartLabel12.ForeColor = System.Drawing.Color.Red;
            this.smartLabel12.Location = new System.Drawing.Point(1575, 92);
            this.smartLabel12.Name = "smartLabel12";
            this.smartLabel12.Size = new System.Drawing.Size(24, 29);
            this.smartLabel12.TabIndex = 241;
            this.smartLabel12.Text = "*";
            // 
            // smartLabel13
            // 
            this.smartLabel13.AutoSize = true;
            this.smartLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.smartLabel13.ForeColor = System.Drawing.Color.Red;
            this.smartLabel13.Location = new System.Drawing.Point(1575, 279);
            this.smartLabel13.Name = "smartLabel13";
            this.smartLabel13.Size = new System.Drawing.Size(24, 29);
            this.smartLabel13.TabIndex = 242;
            this.smartLabel13.Text = "*";
            // 
            // btnAssignHODNSupervisor
            // 
            this.btnAssignHODNSupervisor.BackColor = System.Drawing.Color.Green;
            this.btnAssignHODNSupervisor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignHODNSupervisor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssignHODNSupervisor.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAssignHODNSupervisor.Location = new System.Drawing.Point(1605, 459);
            this.btnAssignHODNSupervisor.Name = "btnAssignHODNSupervisor";
            this.btnAssignHODNSupervisor.Size = new System.Drawing.Size(135, 38);
            this.btnAssignHODNSupervisor.TabIndex = 243;
            this.btnAssignHODNSupervisor.Text = "Assign";
            this.btnAssignHODNSupervisor.UseVisualStyleBackColor = false;
            this.btnAssignHODNSupervisor.Click += new System.EventHandler(this.btnAssignHODNSupervisor_Click);
            // 
            // smartLabel21
            // 
            this.smartLabel21.AutoSize = true;
            this.smartLabel21.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel21.Location = new System.Drawing.Point(7, 22);
            this.smartLabel21.Name = "smartLabel21";
            this.smartLabel21.Size = new System.Drawing.Size(124, 16);
            this.smartLabel21.TabIndex = 210;
            this.smartLabel21.Text = "Department Type :";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(3, 99);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(402, 26);
            this.cboDepartment.TabIndex = 206;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            // 
            // cboDepartmentType
            // 
            this.cboDepartmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartmentType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartmentType.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartmentType.FormattingEnabled = true;
            this.cboDepartmentType.Location = new System.Drawing.Point(3, 46);
            this.cboDepartmentType.Name = "cboDepartmentType";
            this.cboDepartmentType.Size = new System.Drawing.Size(198, 26);
            this.cboDepartmentType.TabIndex = 204;
            this.cboDepartmentType.SelectedIndexChanged += new System.EventHandler(this.cboDepartmentType_SelectedIndexChanged);
            // 
            // smartLabel2
            // 
            this.smartLabel2.AutoSize = true;
            this.smartLabel2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel2.Location = new System.Drawing.Point(7, 77);
            this.smartLabel2.Name = "smartLabel2";
            this.smartLabel2.Size = new System.Drawing.Size(90, 16);
            this.smartLabel2.TabIndex = 208;
            this.smartLabel2.Text = "Department :";
            // 
            // smartLabel22
            // 
            this.smartLabel22.AutoSize = true;
            this.smartLabel22.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel22.Location = new System.Drawing.Point(211, 22);
            this.smartLabel22.Name = "smartLabel22";
            this.smartLabel22.Size = new System.Drawing.Size(133, 16);
            this.smartLabel22.TabIndex = 211;
            this.smartLabel22.Text = "Department Group :";
            // 
            // smartLabel3
            // 
            this.smartLabel3.AutoSize = true;
            this.smartLabel3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.smartLabel3.Location = new System.Drawing.Point(7, 129);
            this.smartLabel3.Name = "smartLabel3";
            this.smartLabel3.Size = new System.Drawing.Size(45, 16);
            this.smartLabel3.TabIndex = 209;
            this.smartLabel3.Text = "Unit  :";
            // 
            // cboDepartmentGroup
            // 
            this.cboDepartmentGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartmentGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartmentGroup.ForeColor = System.Drawing.Color.Blue;
            this.cboDepartmentGroup.FormattingEnabled = true;
            this.cboDepartmentGroup.Location = new System.Drawing.Point(207, 46);
            this.cboDepartmentGroup.Name = "cboDepartmentGroup";
            this.cboDepartmentGroup.Size = new System.Drawing.Size(198, 26);
            this.cboDepartmentGroup.TabIndex = 205;
            this.cboDepartmentGroup.SelectedIndexChanged += new System.EventHandler(this.cboDepartmentGroup_SelectedIndexChanged);
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.ForeColor = System.Drawing.Color.Blue;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(3, 152);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(402, 26);
            this.cboUnit.TabIndex = 207;
            this.cboUnit.SelectedIndexChanged += new System.EventHandler(this.cboUnit_SelectedIndexChanged);
            // 
            // dgvSupNHODList
            // 
            this.dgvSupNHODList.BackgroundColor = System.Drawing.Color.OldLace;
            this.dgvSupNHODList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupNHODList.Location = new System.Drawing.Point(1, 211);
            this.dgvSupNHODList.Name = "dgvSupNHODList";
            this.dgvSupNHODList.Size = new System.Drawing.Size(410, 178);
            this.dgvSupNHODList.TabIndex = 213;
            // 
            // smartLabel14
            // 
            this.smartLabel14.AutoSize = true;
            this.smartLabel14.BackColor = System.Drawing.Color.LimeGreen;
            this.smartLabel14.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
            this.smartLabel14.Location = new System.Drawing.Point(2, 187);
            this.smartLabel14.Name = "smartLabel14";
            this.smartLabel14.Size = new System.Drawing.Size(409, 18);
            this.smartLabel14.TabIndex = 222;
            this.smartLabel14.Text = "                            Supervisor and HOD List                            ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.smartLabel14);
            this.groupBox2.Controls.Add(this.dgvSupNHODList);
            this.groupBox2.Controls.Add(this.cboUnit);
            this.groupBox2.Controls.Add(this.cboDepartmentGroup);
            this.groupBox2.Controls.Add(this.smartLabel3);
            this.groupBox2.Controls.Add(this.smartLabel22);
            this.groupBox2.Controls.Add(this.smartLabel2);
            this.groupBox2.Controls.Add(this.cboDepartmentType);
            this.groupBox2.Controls.Add(this.cboDepartment);
            this.groupBox2.Controls.Add(this.smartLabel21);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(1614, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(73, 10);
            this.groupBox2.TabIndex = 212;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search ";
            this.groupBox2.Visible = false;
            // 
            // frmSupervisorNHODAssign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1744, 875);
            this.isEnterTabAllow = true;
            this.Name = "frmSupervisorNHODAssign";
            this.Load += new System.EventHandler(this.frmSupervisorNHODAssign_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupNHODList)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartComboBox cboDeptGrp;
        private AtiqsControlLibrary.SmartLabel smartLabel1;
        private AtiqsControlLibrary.SmartComboBox cboDeptType;
        private AtiqsControlLibrary.SmartLabel smartLabel4;
        private System.Windows.Forms.DataGridView dgvUnit;
        private System.Windows.Forms.DataGridView dgvDept;
        private AtiqsControlLibrary.SmartLabel smartLabel6;
        private AtiqsControlLibrary.SmartLabel smartLabel5;
        private System.Windows.Forms.Button btnShowDeptList;
        private AtiqsControlLibrary.SmartLabel smartLabel7;
        private AtiqsControlLibrary.SmartLabel smartLabel11;
        private AtiqsControlLibrary.SmartLabel smartLabel10;
        private AtiqsControlLibrary.SmartLabel smartLabel9;
        private AtiqsControlLibrary.SmartLabel smartLabel8;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtSupervisor1Name;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtHOD1Name;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtSupervisor2Name;
        private AtiqsControlLibrary.SmartReadOnlyTextBox txtHOD2Name;
        private AtiqsControlLibrary.SmartNumericTextBox txtHOD2;
        private AtiqsControlLibrary.SmartNumericTextBox txtHOD1;
        private AtiqsControlLibrary.SmartNumericTextBox txtSupervisor2;
        private AtiqsControlLibrary.SmartNumericTextBox txtSupervisor1;
        private AtiqsControlLibrary.SmartLabel smartLabel12;
        private AtiqsControlLibrary.SmartLabel smartLabel13;
        private System.Windows.Forms.Button btnAssignHODNSupervisor;
        private System.Windows.Forms.GroupBox groupBox2;
        private AtiqsControlLibrary.SmartLabel smartLabel14;
        private System.Windows.Forms.DataGridView dgvSupNHODList;
        private AtiqsControlLibrary.SmartComboBox cboUnit;
        private AtiqsControlLibrary.SmartComboBox cboDepartmentGroup;
        private AtiqsControlLibrary.SmartLabel smartLabel3;
        private AtiqsControlLibrary.SmartLabel smartLabel22;
        private AtiqsControlLibrary.SmartLabel smartLabel2;
        private AtiqsControlLibrary.SmartComboBox cboDepartmentType;
        private AtiqsControlLibrary.SmartComboBox cboDepartment;
        private AtiqsControlLibrary.SmartLabel smartLabel21;
    }
}