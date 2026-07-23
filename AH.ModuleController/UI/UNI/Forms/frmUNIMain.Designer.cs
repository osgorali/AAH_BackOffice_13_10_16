namespace AH.ModuleController.UI.UNI.Forms
{
    partial class frmUNIMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUNIMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFileUni = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUnifrmReq = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUniformConsumtionOld = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUniConsump = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSubstoreUniformStock = new System.Windows.Forms.ToolStripMenuItem();
            this.mmuEmpAlotmentTime = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUniformAlotmentTimeConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.mmuUniReplacement = new System.Windows.Forms.ToolStripMenuItem();
            this.supplyChainToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRequestReceive = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsumpEmp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUtilityUni = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPasswordChange = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlPatientRegistration = new System.Windows.Forms.Panel();
            this.btnUniReq = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnCloseModule = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnReqReceive = new System.Windows.Forms.Button();
            this.userWidgetMetro1 = new AtiqsControlLibrary.UserWidgetMetro();
            this.dateWidget1 = new AtiqsControlLibrary.DateWidget();
            this.pnlModuleName = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.mnuUniIssueReturn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.pnlPatientRegistration.SuspendLayout();
            this.pnlModuleName.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileUni,
            this.supplyChainToolStripMenuItem,
            this.mnuUtilityUni});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1089, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuFileUni
            // 
            this.mnuFileUni.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuUnifrmReq,
            this.mnuUniformConsumtionOld,
            this.mnuUniConsump,
            this.mnuSubstoreUniformStock,
            this.mmuEmpAlotmentTime,
            this.mnuUniformAlotmentTimeConfig,
            this.mmuUniReplacement});
            this.mnuFileUni.Name = "mnuFileUni";
            this.mnuFileUni.Size = new System.Drawing.Size(38, 20);
            this.mnuFileUni.Text = "File";
            // 
            // mnuUnifrmReq
            // 
            this.mnuUnifrmReq.Name = "mnuUnifrmReq";
            this.mnuUnifrmReq.Size = new System.Drawing.Size(326, 22);
            this.mnuUnifrmReq.Text = "Uniform Request";
            this.mnuUnifrmReq.Click += new System.EventHandler(this.mnuUnifrmReq_Click);
            // 
            // mnuUniformConsumtionOld
            // 
            this.mnuUniformConsumtionOld.Name = "mnuUniformConsumtionOld";
            this.mnuUniformConsumtionOld.Size = new System.Drawing.Size(326, 22);
            this.mnuUniformConsumtionOld.Text = "Uniform Consumtion (Old)";
            this.mnuUniformConsumtionOld.Click += new System.EventHandler(this.mnuUniformConsumtionOld_Click);
            // 
            // mnuUniConsump
            // 
            this.mnuUniConsump.Name = "mnuUniConsump";
            this.mnuUniConsump.Size = new System.Drawing.Size(326, 22);
            this.mnuUniConsump.Text = "Uniform Consumption (New)";
            this.mnuUniConsump.Click += new System.EventHandler(this.mnuUniConsump_Click);
            // 
            // mnuSubstoreUniformStock
            // 
            this.mnuSubstoreUniformStock.Name = "mnuSubstoreUniformStock";
            this.mnuSubstoreUniformStock.Size = new System.Drawing.Size(326, 22);
            this.mnuSubstoreUniformStock.Text = "Substore Uniform Stock";
            this.mnuSubstoreUniformStock.Click += new System.EventHandler(this.mnuSubstoreUniformStock_Click);
            // 
            // mmuEmpAlotmentTime
            // 
            this.mmuEmpAlotmentTime.Name = "mmuEmpAlotmentTime";
            this.mmuEmpAlotmentTime.Size = new System.Drawing.Size(326, 22);
            this.mmuEmpAlotmentTime.Text = "Uniform Employee Alotement Time Setup";
            this.mmuEmpAlotmentTime.Click += new System.EventHandler(this.mmuEmpAlotmentTime_Click);
            // 
            // mnuUniformAlotmentTimeConfig
            // 
            this.mnuUniformAlotmentTimeConfig.Name = "mnuUniformAlotmentTimeConfig";
            this.mnuUniformAlotmentTimeConfig.Size = new System.Drawing.Size(326, 22);
            this.mnuUniformAlotmentTimeConfig.Text = "Uniform Allotment Time Config ";
            this.mnuUniformAlotmentTimeConfig.Click += new System.EventHandler(this.mnuUniformAlotmentTimeConfig_Click);
            // 
            // mmuUniReplacement
            // 
            this.mmuUniReplacement.Name = "mmuUniReplacement";
            this.mmuUniReplacement.Size = new System.Drawing.Size(326, 22);
            this.mmuUniReplacement.Text = "Uniform Replacement";
            this.mmuUniReplacement.Click += new System.EventHandler(this.mmuUniReplacement_Click);
            // 
            // supplyChainToolStripMenuItem
            // 
            this.supplyChainToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRequestReceive,
            this.mnuConsumpEmp,
            this.mnuUniIssueReturn});
            this.supplyChainToolStripMenuItem.Name = "supplyChainToolStripMenuItem";
            this.supplyChainToolStripMenuItem.Size = new System.Drawing.Size(99, 20);
            this.supplyChainToolStripMenuItem.Text = "Supply Chain";
            // 
            // mnuRequestReceive
            // 
            this.mnuRequestReceive.Name = "mnuRequestReceive";
            this.mnuRequestReceive.Size = new System.Drawing.Size(261, 22);
            this.mnuRequestReceive.Text = "Request Receive";
            this.mnuRequestReceive.Click += new System.EventHandler(this.mnuRequestReceive_Click);
            // 
            // mnuConsumpEmp
            // 
            this.mnuConsumpEmp.Name = "mnuConsumpEmp";
            this.mnuConsumpEmp.Size = new System.Drawing.Size(261, 22);
            this.mnuConsumpEmp.Text = "Consump. Record of Employee";
            this.mnuConsumpEmp.Click += new System.EventHandler(this.mnuConsumpEmp_Click);
            // 
            // mnuUtilityUni
            // 
            this.mnuUtilityUni.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPasswordChange});
            this.mnuUtilityUni.Name = "mnuUtilityUni";
            this.mnuUtilityUni.Size = new System.Drawing.Size(55, 20);
            this.mnuUtilityUni.Text = "Utility";
            // 
            // mnuPasswordChange
            // 
            this.mnuPasswordChange.Name = "mnuPasswordChange";
            this.mnuPasswordChange.Size = new System.Drawing.Size(183, 22);
            this.mnuPasswordChange.Text = "Password Change";
            this.mnuPasswordChange.Click += new System.EventHandler(this.mnuPasswordChange_Click);
            // 
            // pnlPatientRegistration
            // 
            this.pnlPatientRegistration.BackColor = System.Drawing.Color.Transparent;
            this.pnlPatientRegistration.Controls.Add(this.btnUniReq);
            this.pnlPatientRegistration.Controls.Add(this.btnCloseModule);
            this.pnlPatientRegistration.Controls.Add(this.btnReports);
            this.pnlPatientRegistration.Controls.Add(this.btnReqReceive);
            this.pnlPatientRegistration.Location = new System.Drawing.Point(122, 181);
            this.pnlPatientRegistration.Name = "pnlPatientRegistration";
            this.pnlPatientRegistration.Size = new System.Drawing.Size(714, 343);
            this.pnlPatientRegistration.TabIndex = 1;
            this.pnlPatientRegistration.Visible = false;
            // 
            // btnUniReq
            // 
            this.btnUniReq.BackColor = System.Drawing.Color.Cyan;
            this.btnUniReq.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnUniReq.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUniReq.FlatAppearance.BorderSize = 0;
            this.btnUniReq.FlatAppearance.CheckedBackColor = System.Drawing.Color.Olive;
            this.btnUniReq.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnUniReq.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUniReq.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUniReq.ForeColor = System.Drawing.Color.Black;
            this.btnUniReq.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnUniReq.ImageIndex = 1;
            this.btnUniReq.ImageList = this.imageList1;
            this.btnUniReq.Location = new System.Drawing.Point(34, 15);
            this.btnUniReq.Name = "btnUniReq";
            this.btnUniReq.Size = new System.Drawing.Size(308, 101);
            this.btnUniReq.TabIndex = 45;
            this.btnUniReq.Text = "Uniform Request";
            this.btnUniReq.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnUniReq.UseVisualStyleBackColor = false;
            this.btnUniReq.Click += new System.EventHandler(this.btnUniReq_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "UniReq.jpg");
            this.imageList1.Images.SetKeyName(1, "icon-tie.png");
            this.imageList1.Images.SetKeyName(2, "med-groups-icon.png");
            this.imageList1.Images.SetKeyName(3, "Uniform-Guidance1.png");
            this.imageList1.Images.SetKeyName(4, "Picture1.png");
            // 
            // btnCloseModule
            // 
            this.btnCloseModule.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnCloseModule.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCloseModule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseModule.FlatAppearance.BorderSize = 0;
            this.btnCloseModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseModule.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseModule.ForeColor = System.Drawing.Color.Red;
            this.btnCloseModule.ImageIndex = 4;
            this.btnCloseModule.ImageList = this.imageList1;
            this.btnCloseModule.Location = new System.Drawing.Point(359, 134);
            this.btnCloseModule.Name = "btnCloseModule";
            this.btnCloseModule.Size = new System.Drawing.Size(308, 101);
            this.btnCloseModule.TabIndex = 44;
            this.btnCloseModule.Text = "Close Module";
            this.btnCloseModule.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCloseModule.UseVisualStyleBackColor = false;
            this.btnCloseModule.Click += new System.EventHandler(this.btnCloseModule_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.CheckedBackColor = System.Drawing.Color.Olive;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.Black;
            this.btnReports.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReports.ImageIndex = 3;
            this.btnReports.ImageList = this.imageList1;
            this.btnReports.Location = new System.Drawing.Point(34, 134);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(308, 101);
            this.btnReports.TabIndex = 39;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnReqReceive
            // 
            this.btnReqReceive.BackColor = System.Drawing.Color.White;
            this.btnReqReceive.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnReqReceive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReqReceive.FlatAppearance.BorderSize = 0;
            this.btnReqReceive.FlatAppearance.CheckedBackColor = System.Drawing.Color.Olive;
            this.btnReqReceive.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnReqReceive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReqReceive.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReqReceive.ForeColor = System.Drawing.Color.Black;
            this.btnReqReceive.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReqReceive.ImageIndex = 2;
            this.btnReqReceive.ImageList = this.imageList1;
            this.btnReqReceive.Location = new System.Drawing.Point(359, 15);
            this.btnReqReceive.Name = "btnReqReceive";
            this.btnReqReceive.Size = new System.Drawing.Size(308, 101);
            this.btnReqReceive.TabIndex = 38;
            this.btnReqReceive.Text = "Uniform Request Receive";
            this.btnReqReceive.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReqReceive.UseVisualStyleBackColor = false;
            this.btnReqReceive.Click += new System.EventHandler(this.btnReqReceive_Click);
            // 
            // userWidgetMetro1
            // 
            this.userWidgetMetro1.BackColor = System.Drawing.Color.Transparent;
            this.userWidgetMetro1.Location = new System.Drawing.Point(642, 25);
            this.userWidgetMetro1.Name = "userWidgetMetro1";
            this.userWidgetMetro1.Size = new System.Drawing.Size(425, 121);
            this.userWidgetMetro1.TabIndex = 2;
            this.userWidgetMetro1.btnLogout_Clicked += new AtiqsControlLibrary.UserWidgetMetro.LogoutButtonClickHandler(this.userWidgetMetro1_btnLogout_Clicked);
            this.userWidgetMetro1.Load += new System.EventHandler(this.userWidgetMetro1_Load);
            // 
            // dateWidget1
            // 
            this.dateWidget1.BackColor = System.Drawing.Color.Transparent;
            this.dateWidget1.Location = new System.Drawing.Point(616, 725);
            this.dateWidget1.Name = "dateWidget1";
            this.dateWidget1.Size = new System.Drawing.Size(436, 108);
            this.dateWidget1.TabIndex = 3;
            // 
            // pnlModuleName
            // 
            this.pnlModuleName.BackColor = System.Drawing.Color.Transparent;
            this.pnlModuleName.Controls.Add(this.label1);
            this.pnlModuleName.Location = new System.Drawing.Point(122, 120);
            this.pnlModuleName.Name = "pnlModuleName";
            this.pnlModuleName.Size = new System.Drawing.Size(714, 54);
            this.pnlModuleName.TabIndex = 45;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Tahoma", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(215, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(299, 42);
            this.label1.TabIndex = 36;
            this.label1.Text = "Uniform Module";
            // 
            // mnuUniIssueReturn
            // 
            this.mnuUniIssueReturn.Name = "mnuUniIssueReturn";
            this.mnuUniIssueReturn.Size = new System.Drawing.Size(261, 22);
            this.mnuUniIssueReturn.Text = "Uniform Issue Return";
            this.mnuUniIssueReturn.Click += new System.EventHandler(this.mnuUniIssueReturn_Click);
            // 
            // frmUNIMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.ClientSize = new System.Drawing.Size(1089, 846);
            this.Controls.Add(this.pnlModuleName);
            this.Controls.Add(this.dateWidget1);
            this.Controls.Add(this.userWidgetMetro1);
            this.Controls.Add(this.pnlPatientRegistration);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmUNIMain";
            this.Opacity = 0.96D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmUNIMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlPatientRegistration.ResumeLayout(false);
            this.pnlModuleName.ResumeLayout(false);
            this.pnlModuleName.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel pnlPatientRegistration;
        private AtiqsControlLibrary.UserWidgetMetro userWidgetMetro1;
        private AtiqsControlLibrary.DateWidget dateWidget1;
        private System.Windows.Forms.Panel pnlModuleName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnReqReceive;
        private System.Windows.Forms.Button btnCloseModule;
        private System.Windows.Forms.Button btnUniReq;
        private System.Windows.Forms.ToolStripMenuItem mnuFileUni;
        private System.Windows.Forms.ToolStripMenuItem mnuUnifrmReq;
        private System.Windows.Forms.ToolStripMenuItem mnuUniConsump;
        private System.Windows.Forms.ToolStripMenuItem mnuSubstoreUniformStock;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem supplyChainToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuRequestReceive;
        private System.Windows.Forms.ToolStripMenuItem mnuUtilityUni;
        private System.Windows.Forms.ToolStripMenuItem mnuPasswordChange;
        private System.Windows.Forms.ToolStripMenuItem mnuUniformConsumtionOld;
        private System.Windows.Forms.ToolStripMenuItem mnuConsumpEmp;
        private System.Windows.Forms.ToolStripMenuItem mmuEmpAlotmentTime;
        private System.Windows.Forms.ToolStripMenuItem mnuUniformAlotmentTimeConfig;
        private System.Windows.Forms.ToolStripMenuItem mmuUniReplacement;
        private System.Windows.Forms.ToolStripMenuItem mnuUniIssueReturn;
    }
}