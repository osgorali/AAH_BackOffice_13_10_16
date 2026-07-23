namespace AH.ModuleController
{
    partial class frmOnlineLeaveMain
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
            this.userWidgetMetro1 = new AtiqsControlLibrary.UserWidgetMetro();
            this.dateWidget1 = new AtiqsControlLibrary.DateWidget();
            this.pnlPatientRegistration = new System.Windows.Forms.Panel();
            this.btnCloseModule = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLeaveRequest = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAttendanceRequest = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSupervisorNHOD = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLvReqAOrCancelSupervisor = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAttnReqAOrCancelSupervisor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHR = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSupervisorNHODAssign = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuLvReqAOrCancelHR = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAttnReqAOrCancelHR = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlModuleName = new System.Windows.Forms.Panel();
            this.lblModuleName = new System.Windows.Forms.Label();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.btnLeaveRequest = new System.Windows.Forms.Button();
            this.btnAttnRequest = new System.Windows.Forms.Button();
            this.btnLVNAttnReqAccept = new System.Windows.Forms.Button();
            this.pnlPatientRegistration.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.pnlModuleName.SuspendLayout();
            this.SuspendLayout();
            // 
            // userWidgetMetro1
            // 
            this.userWidgetMetro1.BackColor = System.Drawing.Color.Transparent;
            this.userWidgetMetro1.Location = new System.Drawing.Point(751, 28);
            this.userWidgetMetro1.Name = "userWidgetMetro1";
            this.userWidgetMetro1.Size = new System.Drawing.Size(358, 126);
            this.userWidgetMetro1.TabIndex = 44;
            this.userWidgetMetro1.btnLogout_Clicked += new AtiqsControlLibrary.UserWidgetMetro.LogoutButtonClickHandler(this.userWidgetMetro1_btnLogout_Clicked);
            // 
            // dateWidget1
            // 
            this.dateWidget1.BackColor = System.Drawing.Color.Transparent;
            this.dateWidget1.Location = new System.Drawing.Point(751, 554);
            this.dateWidget1.Name = "dateWidget1";
            this.dateWidget1.Size = new System.Drawing.Size(358, 109);
            this.dateWidget1.TabIndex = 45;
            // 
            // pnlPatientRegistration
            // 
            this.pnlPatientRegistration.BackColor = System.Drawing.Color.Transparent;
            this.pnlPatientRegistration.Controls.Add(this.btnLVNAttnReqAccept);
            this.pnlPatientRegistration.Controls.Add(this.btnAttnRequest);
            this.pnlPatientRegistration.Controls.Add(this.btnLeaveRequest);
            this.pnlPatientRegistration.Controls.Add(this.btnCloseModule);
            this.pnlPatientRegistration.Location = new System.Drawing.Point(273, 177);
            this.pnlPatientRegistration.Name = "pnlPatientRegistration";
            this.pnlPatientRegistration.Size = new System.Drawing.Size(549, 247);
            this.pnlPatientRegistration.TabIndex = 43;
            // 
            // btnCloseModule
            // 
            this.btnCloseModule.BackColor = System.Drawing.Color.IndianRed;
            this.btnCloseModule.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCloseModule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseModule.FlatAppearance.BorderSize = 0;
            this.btnCloseModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseModule.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseModule.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCloseModule.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCloseModule.ImageKey = "gnome_logout.png";
            this.btnCloseModule.Location = new System.Drawing.Point(281, 132);
            this.btnCloseModule.Name = "btnCloseModule";
            this.btnCloseModule.Size = new System.Drawing.Size(247, 102);
            this.btnCloseModule.TabIndex = 38;
            this.btnCloseModule.Text = "Close Module";
            this.btnCloseModule.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCloseModule.UseVisualStyleBackColor = false;
            this.btnCloseModule.Click += new System.EventHandler(this.btnCloseModule_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEmployee,
            this.mnuSupervisorNHOD,
            this.mnuHR});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1117, 24);
            this.menuStrip1.TabIndex = 42;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuEmployee
            // 
            this.mnuEmployee.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLeaveRequest,
            this.mnuAttendanceRequest});
            this.mnuEmployee.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuEmployee.Name = "mnuEmployee";
            this.mnuEmployee.Size = new System.Drawing.Size(92, 20);
            this.mnuEmployee.Text = "Employee";
            // 
            // mnuLeaveRequest
            // 
            this.mnuLeaveRequest.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLeaveRequest.ForeColor = System.Drawing.Color.Firebrick;
            this.mnuLeaveRequest.Name = "mnuLeaveRequest";
            this.mnuLeaveRequest.Size = new System.Drawing.Size(265, 22);
            this.mnuLeaveRequest.Text = "Leave Request and Status";
            this.mnuLeaveRequest.Click += new System.EventHandler(this.mnuLeaveRequest_Click);
            // 
            // mnuAttendanceRequest
            // 
            this.mnuAttendanceRequest.ForeColor = System.Drawing.Color.DarkGreen;
            this.mnuAttendanceRequest.Name = "mnuAttendanceRequest";
            this.mnuAttendanceRequest.Size = new System.Drawing.Size(265, 22);
            this.mnuAttendanceRequest.Text = "Attendance Request";
            this.mnuAttendanceRequest.Click += new System.EventHandler(this.mnuAttendanceRequest_Click);
            // 
            // mnuSupervisorNHOD
            // 
            this.mnuSupervisorNHOD.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLvReqAOrCancelSupervisor,
            this.toolStripSeparator5,
            this.mnuAttnReqAOrCancelSupervisor});
            this.mnuSupervisorNHOD.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuSupervisorNHOD.Name = "mnuSupervisorNHOD";
            this.mnuSupervisorNHOD.Size = new System.Drawing.Size(146, 20);
            this.mnuSupervisorNHOD.Text = "Supervisor | HOD";
            this.mnuSupervisorNHOD.Click += new System.EventHandler(this.mnuSupervisorNHOD_Click);
            // 
            // mnuLvReqAOrCancelSupervisor
            // 
            this.mnuLvReqAOrCancelSupervisor.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLvReqAOrCancelSupervisor.ForeColor = System.Drawing.Color.Firebrick;
            this.mnuLvReqAOrCancelSupervisor.Name = "mnuLvReqAOrCancelSupervisor";
            this.mnuLvReqAOrCancelSupervisor.Size = new System.Drawing.Size(354, 22);
            this.mnuLvReqAOrCancelSupervisor.Text = "Leave Request Approve / Cancel";
            this.mnuLvReqAOrCancelSupervisor.Click += new System.EventHandler(this.mnuLvReqAOrCancelSupervisor_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(351, 6);
            // 
            // mnuAttnReqAOrCancelSupervisor
            // 
            this.mnuAttnReqAOrCancelSupervisor.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAttnReqAOrCancelSupervisor.ForeColor = System.Drawing.Color.DarkGreen;
            this.mnuAttnReqAOrCancelSupervisor.Name = "mnuAttnReqAOrCancelSupervisor";
            this.mnuAttnReqAOrCancelSupervisor.Size = new System.Drawing.Size(354, 22);
            this.mnuAttnReqAOrCancelSupervisor.Text = "Attendance Request Approve / Cancel";
            this.mnuAttnReqAOrCancelSupervisor.Click += new System.EventHandler(this.mnuAttnReqAOrCancelSupervisor_Click);
            // 
            // mnuHR
            // 
            this.mnuHR.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSupervisorNHODAssign,
            this.toolStripSeparator6,
            this.mnuLvReqAOrCancelHR,
            this.toolStripSeparator7,
            this.mnuAttnReqAOrCancelHR});
            this.mnuHR.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuHR.Name = "mnuHR";
            this.mnuHR.Size = new System.Drawing.Size(40, 20);
            this.mnuHR.Text = "HR";
            this.mnuHR.Visible = false;
            // 
            // mnuSupervisorNHODAssign
            // 
            this.mnuSupervisorNHODAssign.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuSupervisorNHODAssign.ForeColor = System.Drawing.Color.Chocolate;
            this.mnuSupervisorNHODAssign.Name = "mnuSupervisorNHODAssign";
            this.mnuSupervisorNHODAssign.Size = new System.Drawing.Size(354, 22);
            this.mnuSupervisorNHODAssign.Text = "Supervisor and  HOD Assign";
            this.mnuSupervisorNHODAssign.Click += new System.EventHandler(this.mnuSupervisorNHODAssign_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(351, 6);
            // 
            // mnuLvReqAOrCancelHR
            // 
            this.mnuLvReqAOrCancelHR.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLvReqAOrCancelHR.ForeColor = System.Drawing.Color.Firebrick;
            this.mnuLvReqAOrCancelHR.Name = "mnuLvReqAOrCancelHR";
            this.mnuLvReqAOrCancelHR.Size = new System.Drawing.Size(354, 22);
            this.mnuLvReqAOrCancelHR.Text = "Leave Request Approve / Cancel";
            this.mnuLvReqAOrCancelHR.Click += new System.EventHandler(this.mnuLvReqAOrCancelHR_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(351, 6);
            // 
            // mnuAttnReqAOrCancelHR
            // 
            this.mnuAttnReqAOrCancelHR.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAttnReqAOrCancelHR.ForeColor = System.Drawing.Color.DarkGreen;
            this.mnuAttnReqAOrCancelHR.Name = "mnuAttnReqAOrCancelHR";
            this.mnuAttnReqAOrCancelHR.Size = new System.Drawing.Size(354, 22);
            this.mnuAttnReqAOrCancelHR.Text = "Attendance Request Approve / Cancel";
            this.mnuAttnReqAOrCancelHR.Click += new System.EventHandler(this.mnuAttnReqAOrCancelHR_Click);
            // 
            // pnlModuleName
            // 
            this.pnlModuleName.BackColor = System.Drawing.Color.Transparent;
            this.pnlModuleName.Controls.Add(this.lblModuleName);
            this.pnlModuleName.Location = new System.Drawing.Point(273, 123);
            this.pnlModuleName.Name = "pnlModuleName";
            this.pnlModuleName.Size = new System.Drawing.Size(549, 54);
            this.pnlModuleName.TabIndex = 46;
            // 
            // lblModuleName
            // 
            this.lblModuleName.AutoSize = true;
            this.lblModuleName.BackColor = System.Drawing.Color.Transparent;
            this.lblModuleName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblModuleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModuleName.ForeColor = System.Drawing.Color.White;
            this.lblModuleName.Location = new System.Drawing.Point(157, 10);
            this.lblModuleName.Name = "lblModuleName";
            this.lblModuleName.Size = new System.Drawing.Size(229, 33);
            this.lblModuleName.TabIndex = 36;
            this.lblModuleName.Text = "Employee Portal";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1117, 24);
            this.menuStrip2.TabIndex = 47;
            this.menuStrip2.Text = "menuStrip2";
            this.menuStrip2.Visible = false;
            // 
            // btnLeaveRequest
            // 
            this.btnLeaveRequest.BackColor = System.Drawing.Color.Coral;
            this.btnLeaveRequest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnLeaveRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLeaveRequest.FlatAppearance.BorderSize = 0;
            this.btnLeaveRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeaveRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeaveRequest.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLeaveRequest.ImageIndex = 3;
            this.btnLeaveRequest.Location = new System.Drawing.Point(21, 18);
            this.btnLeaveRequest.Name = "btnLeaveRequest";
            this.btnLeaveRequest.Size = new System.Drawing.Size(247, 102);
            this.btnLeaveRequest.TabIndex = 39;
            this.btnLeaveRequest.Text = "Leave Request";
            this.btnLeaveRequest.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLeaveRequest.UseVisualStyleBackColor = false;
            this.btnLeaveRequest.Click += new System.EventHandler(this.btnLeaveRequest_Click);
            // 
            // btnAttnRequest
            // 
            this.btnAttnRequest.BackColor = System.Drawing.Color.Olive;
            this.btnAttnRequest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAttnRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttnRequest.FlatAppearance.BorderSize = 0;
            this.btnAttnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttnRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttnRequest.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAttnRequest.ImageIndex = 6;
            this.btnAttnRequest.Location = new System.Drawing.Point(281, 18);
            this.btnAttnRequest.Name = "btnAttnRequest";
            this.btnAttnRequest.Size = new System.Drawing.Size(247, 102);
            this.btnAttnRequest.TabIndex = 41;
            this.btnAttnRequest.Text = "Attendance Request";
            this.btnAttnRequest.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAttnRequest.UseVisualStyleBackColor = false;
            this.btnAttnRequest.Click += new System.EventHandler(this.btnAttnRequest_Click);
            // 
            // btnLVNAttnReqAccept
            // 
            this.btnLVNAttnReqAccept.BackColor = System.Drawing.Color.Purple;
            this.btnLVNAttnReqAccept.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnLVNAttnReqAccept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLVNAttnReqAccept.FlatAppearance.BorderSize = 0;
            this.btnLVNAttnReqAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLVNAttnReqAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLVNAttnReqAccept.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLVNAttnReqAccept.ImageIndex = 1;
            this.btnLVNAttnReqAccept.Location = new System.Drawing.Point(21, 132);
            this.btnLVNAttnReqAccept.Name = "btnLVNAttnReqAccept";
            this.btnLVNAttnReqAccept.Size = new System.Drawing.Size(247, 102);
            this.btnLVNAttnReqAccept.TabIndex = 42;
            this.btnLVNAttnReqAccept.Text = "Request Approve/ Cancel";
            this.btnLVNAttnReqAccept.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLVNAttnReqAccept.UseVisualStyleBackColor = false;
            this.btnLVNAttnReqAccept.Click += new System.EventHandler(this.btnLVNAttnReqAccept_Click);
            // 
            // frmOnlineLeaveMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(1117, 674);
            this.Controls.Add(this.userWidgetMetro1);
            this.Controls.Add(this.dateWidget1);
            this.Controls.Add(this.pnlPatientRegistration);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.pnlModuleName);
            this.Controls.Add(this.menuStrip2);
            this.Name = "frmOnlineLeaveMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmOnlineLeaveMain_Load);
            this.pnlPatientRegistration.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlModuleName.ResumeLayout(false);
            this.pnlModuleName.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AtiqsControlLibrary.UserWidgetMetro userWidgetMetro1;
        private AtiqsControlLibrary.DateWidget dateWidget1;
        private System.Windows.Forms.Panel pnlPatientRegistration;
        private System.Windows.Forms.Button btnCloseModule;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel pnlModuleName;
        private System.Windows.Forms.Label lblModuleName;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployee;
        private System.Windows.Forms.ToolStripMenuItem mnuLeaveRequest;
        private System.Windows.Forms.ToolStripMenuItem mnuSupervisorNHOD;
        private System.Windows.Forms.ToolStripMenuItem mnuLvReqAOrCancelSupervisor;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem mnuAttnReqAOrCancelSupervisor;
        private System.Windows.Forms.ToolStripMenuItem mnuHR;
        private System.Windows.Forms.ToolStripMenuItem mnuSupervisorNHODAssign;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem mnuLvReqAOrCancelHR;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem mnuAttnReqAOrCancelHR;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem mnuAttendanceRequest;
        private System.Windows.Forms.Button btnLeaveRequest;
        private System.Windows.Forms.Button btnAttnRequest;
        private System.Windows.Forms.Button btnLVNAttnReqAccept;

    }
}