namespace AH.ModuleController.UI.HR.Forms
{
    partial class fmrDutyRoasterNew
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

        private System.Windows.Forms.DataGridView dgvDutyRoster;
        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.Label lblUnit;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.dgvDutyRoster = new System.Windows.Forms.DataGridView();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvShift = new System.Windows.Forms.DataGridView();
            this.cboYear = new AtiqsControlLibrary.SmartComboBox();
            this.cboMonth = new AtiqsControlLibrary.SmartComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblMonth = new System.Windows.Forms.Label();
            this.btnNew1 = new System.Windows.Forms.Button();
            this.dgvDutyRosterSum = new System.Windows.Forms.DataGridView();
            this.btnCopy = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cboDesignation = new System.Windows.Forms.ComboBox();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.btnUnitPrint = new System.Windows.Forms.Button();
            this.btnDesignationWisePrint = new System.Windows.Forms.Button();
            this.chkAllInOneUnit = new System.Windows.Forms.CheckBox();
            this.btnHideShiftTime = new System.Windows.Forms.Button();
            this.userWidgetMetro1 = new AtiqsControlLibrary.UserWidgetMetro();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDutyRoster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDutyRosterSum)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(840, 3);
            this.frmLabel.Size = new System.Drawing.Size(155, 33);
            this.frmLabel.Text = "Duty Roster";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.dgvDutyRosterSum);
            this.pnlMain.Controls.Add(this.userWidgetMetro1);
            this.pnlMain.Controls.Add(this.btnHideShiftTime);
            this.pnlMain.Controls.Add(this.chkAllInOneUnit);
            this.pnlMain.Controls.Add(this.lblDesignation);
            this.pnlMain.Controls.Add(this.cboDesignation);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.btnCopy);
            this.pnlMain.Controls.Add(this.lblMonth);
            this.pnlMain.Controls.Add(this.lblYear);
            this.pnlMain.Controls.Add(this.cboMonth);
            this.pnlMain.Controls.Add(this.cboYear);
            this.pnlMain.Controls.Add(this.dgvShift);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.dgvDutyRoster);
            this.pnlMain.Controls.Add(this.cboUnit);
            this.pnlMain.Controls.Add(this.lblUnit);
            this.pnlMain.Location = new System.Drawing.Point(0, 57);
            this.pnlMain.Size = new System.Drawing.Size(1884, 773);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1884, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(116, 835);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1291, 836);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(236, 835);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(360, 835);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1759, 836);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(9, 835);
            this.btnPrint.Size = new System.Drawing.Size(101, 39);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 875);
            this.groupBox1.Size = new System.Drawing.Size(1884, 35);
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnit.Location = new System.Drawing.Point(24, 20);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(46, 16);
            this.lblUnit.TabIndex = 0;
            this.lblUnit.Text = "Unit :";
            // 
            // cboUnit
            // 
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(74, 16);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(323, 26);
            this.cboUnit.TabIndex = 1;
            this.cboUnit.SelectedIndexChanged += new System.EventHandler(this.cboUnit_SelectedIndexChanged);
            // 
            // dgvDutyRoster
            // 
            this.dgvDutyRoster.AllowUserToAddRows = false;
            this.dgvDutyRoster.AllowUserToDeleteRows = false;
            this.dgvDutyRoster.BackgroundColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDutyRoster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDutyRoster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDutyRoster.GridColor = System.Drawing.Color.DodgerBlue;
            this.dgvDutyRoster.Location = new System.Drawing.Point(-1, 55);
            this.dgvDutyRoster.Name = "dgvDutyRoster";
            this.dgvDutyRoster.RowHeadersVisible = false;
            this.dgvDutyRoster.RowHeadersWidth = 50;
            this.dgvDutyRoster.ShowRowErrors = false;
            this.dgvDutyRoster.Size = new System.Drawing.Size(1884, 337);
            this.dgvDutyRoster.TabIndex = 2;
            this.dgvDutyRoster.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDutyRoster_CellDoubleClick);
            this.dgvDutyRoster.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvDutyRoster_EditingControlShowing);
            this.dgvDutyRoster.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.dgvDutyRoster_PreviewKeyDown);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow.Location = new System.Drawing.Point(1468, 16);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(108, 26);
            this.btnShow.TabIndex = 20;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dgvShift
            // 
            this.dgvShift.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShift.Location = new System.Drawing.Point(712, 68);
            this.dgvShift.Name = "dgvShift";
            this.dgvShift.Size = new System.Drawing.Size(275, 159);
            this.dgvShift.TabIndex = 23;
            this.dgvShift.Visible = false;
            this.dgvShift.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShift_CellDoubleClick);
            this.dgvShift.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.dgvShift_PreviewKeyDown);
            // 
            // cboYear
            // 
            this.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboYear.ForeColor = System.Drawing.Color.Blue;
            this.cboYear.FormattingEnabled = true;
            this.cboYear.Location = new System.Drawing.Point(1002, 16);
            this.cboYear.Name = "cboYear";
            this.cboYear.Size = new System.Drawing.Size(186, 26);
            this.cboYear.TabIndex = 24;
            this.cboYear.SelectedIndexChanged += new System.EventHandler(this.cboYear_SelectedIndexChanged);
            // 
            // cboMonth
            // 
            this.cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMonth.ForeColor = System.Drawing.Color.Blue;
            this.cboMonth.FormattingEnabled = true;
            this.cboMonth.Location = new System.Drawing.Point(1264, 16);
            this.cboMonth.Name = "cboMonth";
            this.cboMonth.Size = new System.Drawing.Size(186, 26);
            this.cboMonth.TabIndex = 25;
            this.cboMonth.SelectedIndexChanged += new System.EventHandler(this.cboMonth_SelectedIndexChanged);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYear.Location = new System.Drawing.Point(948, 20);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(51, 16);
            this.lblYear.TabIndex = 26;
            this.lblYear.Text = "Year :";
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonth.Location = new System.Drawing.Point(1199, 20);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(62, 16);
            this.lblMonth.TabIndex = 27;
            this.lblMonth.Text = "Month :";
            // 
            // btnNew1
            // 
            this.btnNew1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnNew1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnNew1.Location = new System.Drawing.Point(1181, 836);
            this.btnNew1.Name = "btnNew1";
            this.btnNew1.Size = new System.Drawing.Size(108, 39);
            this.btnNew1.TabIndex = 15;
            this.btnNew1.Text = "New";
            this.btnNew1.UseVisualStyleBackColor = false;
            this.btnNew1.Click += new System.EventHandler(this.btnNew1_Click);
            // 
            // dgvDutyRosterSum
            // 
            this.dgvDutyRosterSum.AllowUserToAddRows = false;
            this.dgvDutyRosterSum.AllowUserToDeleteRows = false;
            this.dgvDutyRosterSum.BackgroundColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDutyRosterSum.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDutyRosterSum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDutyRosterSum.GridColor = System.Drawing.Color.DodgerBlue;
            this.dgvDutyRosterSum.Location = new System.Drawing.Point(-1, 424);
            this.dgvDutyRosterSum.Name = "dgvDutyRosterSum";
            this.dgvDutyRosterSum.RowHeadersVisible = false;
            this.dgvDutyRosterSum.RowHeadersWidth = 50;
            this.dgvDutyRosterSum.ShowRowErrors = false;
            this.dgvDutyRosterSum.Size = new System.Drawing.Size(1884, 346);
            this.dgvDutyRosterSum.TabIndex = 28;
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.Location = new System.Drawing.Point(1577, 16);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(108, 26);
            this.btnCopy.TabIndex = 29;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 15.75F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(3, 396);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 25);
            this.label1.TabIndex = 30;
            this.label1.Text = "Summary:";
            // 
            // cboDesignation
            // 
            this.cboDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.cboDesignation.FormattingEnabled = true;
            this.cboDesignation.Location = new System.Drawing.Point(608, 16);
            this.cboDesignation.Name = "cboDesignation";
            this.cboDesignation.Size = new System.Drawing.Size(323, 26);
            this.cboDesignation.TabIndex = 31;
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.Location = new System.Drawing.Point(501, 20);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(103, 16);
            this.lblDesignation.TabIndex = 32;
            this.lblDesignation.Text = "Designation :";
            // 
            // btnUnitPrint
            // 
            this.btnUnitPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnUnitPrint.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnUnitPrint.Location = new System.Drawing.Point(1405, 836);
            this.btnUnitPrint.Name = "btnUnitPrint";
            this.btnUnitPrint.Size = new System.Drawing.Size(158, 39);
            this.btnUnitPrint.TabIndex = 17;
            this.btnUnitPrint.Text = "Print Unit Wise";
            this.btnUnitPrint.UseVisualStyleBackColor = false;
            this.btnUnitPrint.Click += new System.EventHandler(this.btnUnitPrint_Click);
            // 
            // btnDesignationWisePrint
            // 
            this.btnDesignationWisePrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(221)))), ((int)(((byte)(223)))));
            this.btnDesignationWisePrint.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnDesignationWisePrint.Location = new System.Drawing.Point(1569, 836);
            this.btnDesignationWisePrint.Name = "btnDesignationWisePrint";
            this.btnDesignationWisePrint.Size = new System.Drawing.Size(181, 39);
            this.btnDesignationWisePrint.TabIndex = 17;
            this.btnDesignationWisePrint.Text = "Print Designation Wise";
            this.btnDesignationWisePrint.UseVisualStyleBackColor = false;
            this.btnDesignationWisePrint.Click += new System.EventHandler(this.btnDesignationWisePrint_Click);
            // 
            // chkAllInOneUnit
            // 
            this.chkAllInOneUnit.AutoSize = true;
            this.chkAllInOneUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllInOneUnit.Location = new System.Drawing.Point(434, 19);
            this.chkAllInOneUnit.Name = "chkAllInOneUnit";
            this.chkAllInOneUnit.Size = new System.Drawing.Size(42, 19);
            this.chkAllInOneUnit.TabIndex = 33;
            this.chkAllInOneUnit.Text = "All";
            this.chkAllInOneUnit.UseVisualStyleBackColor = true;
            this.chkAllInOneUnit.CheckedChanged += new System.EventHandler(this.chkAllInOneUnit_CheckedChanged);
            // 
            // btnHideShiftTime
            // 
            this.btnHideShiftTime.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnHideShiftTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHideShiftTime.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnHideShiftTime.Location = new System.Drawing.Point(1826, 6);
            this.btnHideShiftTime.Name = "btnHideShiftTime";
            this.btnHideShiftTime.Size = new System.Drawing.Size(49, 43);
            this.btnHideShiftTime.TabIndex = 34;
            this.btnHideShiftTime.Text = "Hide Shift Time";
            this.btnHideShiftTime.UseVisualStyleBackColor = false;
            this.btnHideShiftTime.Click += new System.EventHandler(this.btnHideShiftTime_Click);
            // 
            // userWidgetMetro1
            // 
            this.userWidgetMetro1.Location = new System.Drawing.Point(736, 537);
            this.userWidgetMetro1.Name = "userWidgetMetro1";
            this.userWidgetMetro1.Size = new System.Drawing.Size(364, 122);
            this.userWidgetMetro1.TabIndex = 35;
            // 
            // fmrDutyRoasterNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1884, 910);
            this.Controls.Add(this.btnDesignationWisePrint);
            this.Controls.Add(this.btnUnitPrint);
            this.Controls.Add(this.btnNew1);
            this.isEnterTabAllow = true;
            this.Name = "fmrDutyRoasterNew";
            this.Load += new System.EventHandler(this.fmrDutyRoasterNew_Load);
            this.Controls.SetChildIndex(this.btnNew1, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnEdit, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnNew, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.btnUnitPrint, 0);
            this.Controls.SetChildIndex(this.btnDesignationWisePrint, 0);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDutyRoster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDutyRosterSum)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvShift;
        private AtiqsControlLibrary.SmartComboBox cboYear;
        private AtiqsControlLibrary.SmartComboBox cboMonth;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Button btnNew1;
        private System.Windows.Forms.DataGridView dgvDutyRosterSum;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.ComboBox cboDesignation;
        private System.Windows.Forms.Button btnUnitPrint;
        private System.Windows.Forms.Button btnDesignationWisePrint;
        private System.Windows.Forms.CheckBox chkAllInOneUnit;
        private System.Windows.Forms.Button btnHideShiftTime;
        private AtiqsControlLibrary.UserWidgetMetro userWidgetMetro1;

    }
}
