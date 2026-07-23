namespace AH.ModuleController.UI.IPD.Reports.ParameterForms
{
    partial class frmIPDReportManagerForOtherModule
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
            this.GroupDateRange = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.GroupDateRange.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(295, 201);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(178, 201);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(21, 9);
            this.frmLabel.Size = new System.Drawing.Size(381, 32);
            this.frmLabel.Text = "User Collection Details Report";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.GroupDateRange);
            this.pnlMain.Location = new System.Drawing.Point(-1, 50);
            this.pnlMain.Size = new System.Drawing.Size(425, 145);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(426, 51);
            // 
            // GroupDateRange
            // 
            this.GroupDateRange.BackColor = System.Drawing.Color.AliceBlue;
            this.GroupDateRange.Controls.Add(this.label3);
            this.GroupDateRange.Controls.Add(this.label1);
            this.GroupDateRange.Controls.Add(this.txtUserId);
            this.GroupDateRange.Controls.Add(this.dtpFromDate);
            this.GroupDateRange.Location = new System.Drawing.Point(3, 6);
            this.GroupDateRange.Name = "GroupDateRange";
            this.GroupDateRange.Size = new System.Drawing.Size(417, 134);
            this.GroupDateRange.TabIndex = 25;
            this.GroupDateRange.TabStop = false;
            this.GroupDateRange.Text = "Select Filter Option";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(94, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 28;
            this.label3.Text = "Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(91, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "User ID";
            // 
            // txtUserId
            // 
            this.txtUserId.Location = new System.Drawing.Point(150, 31);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.ReadOnly = true;
            this.txtUserId.Size = new System.Drawing.Size(125, 20);
            this.txtUserId.TabIndex = 26;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(150, 78);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(125, 20);
            this.dtpFromDate.TabIndex = 25;
            // 
            // frmIPDReportManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(426, 270);
            this.Name = "frmIPDReportManager";
            this.Load += new System.EventHandler(this.frmIPDReportManager_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.GroupDateRange.ResumeLayout(false);
            this.GroupDateRange.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GroupDateRange;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUserId;
    }
}
