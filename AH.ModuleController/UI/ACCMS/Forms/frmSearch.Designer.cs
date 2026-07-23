namespace AH.ModuleController.UI.ACCMS.Forms
{
    partial class frmSearch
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
            this.lvwVoucherDetails = new AtiqsControlLibrary.SmartListViewDetails();
            this.chkVoucheNo = new System.Windows.Forms.CheckBox();
            this.chkAmount = new System.Windows.Forms.CheckBox();
            this.chkEntryby = new System.Windows.Forms.CheckBox();
            this.txtSerach = new System.Windows.Forms.TextBox();
            this.chkPost = new System.Windows.Forms.CheckBox();
            this.chkDate = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dtEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtStartDate = new System.Windows.Forms.DateTimePicker();
            this.lvlStartDate = new AtiqsControlLibrary.SmartLabel();
            this.lvlEndDate = new AtiqsControlLibrary.SmartLabel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTopClose
            // 
            this.btnTopClose.Location = new System.Drawing.Point(595, 6);
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(350, 4);
            this.frmLabel.Size = new System.Drawing.Size(119, 33);
            this.frmLabel.Text = "   Serach";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.chkDate);
            this.pnlMain.Controls.Add(this.chkPost);
            this.pnlMain.Controls.Add(this.txtSerach);
            this.pnlMain.Controls.Add(this.chkEntryby);
            this.pnlMain.Controls.Add(this.chkAmount);
            this.pnlMain.Controls.Add(this.chkVoucheNo);
            this.pnlMain.Controls.Add(this.lvwVoucherDetails);
            this.pnlMain.Location = new System.Drawing.Point(0, 51);
            this.pnlMain.Size = new System.Drawing.Size(865, 578);
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(868, 51);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(516, 583);
            this.btnEdit.Text = "Post";
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(284, 463);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(510, 463);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(171, 463);
            this.btnNew.Size = new System.Drawing.Size(110, 39);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(740, 583);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(629, 583);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 630);
            this.groupBox1.Size = new System.Drawing.Size(868, 25);
            // 
            // lvwVoucherDetails
            // 
            this.lvwVoucherDetails.BackColor = System.Drawing.Color.LemonChiffon;
            this.lvwVoucherDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvwVoucherDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvwVoucherDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvwVoucherDetails.FullRowSelect = true;
            this.lvwVoucherDetails.GridLines = true;
            this.lvwVoucherDetails.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwVoucherDetails.Location = new System.Drawing.Point(5, 90);
            this.lvwVoucherDetails.Name = "lvwVoucherDetails";
            this.lvwVoucherDetails.Size = new System.Drawing.Size(853, 438);
            this.lvwVoucherDetails.TabIndex = 0;
            this.lvwVoucherDetails.UseCompatibleStateImageBehavior = false;
            this.lvwVoucherDetails.View = System.Windows.Forms.View.Details;
            this.lvwVoucherDetails.DoubleClick += new System.EventHandler(this.lvwVoucherDetails_DoubleClick);
            // 
            // chkVoucheNo
            // 
            this.chkVoucheNo.AutoSize = true;
            this.chkVoucheNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkVoucheNo.Location = new System.Drawing.Point(30, 5);
            this.chkVoucheNo.Name = "chkVoucheNo";
            this.chkVoucheNo.Size = new System.Drawing.Size(80, 17);
            this.chkVoucheNo.TabIndex = 1;
            this.chkVoucheNo.Text = "Voucher No";
            this.chkVoucheNo.UseVisualStyleBackColor = true;
            this.chkVoucheNo.CheckedChanged += new System.EventHandler(this.chkVoucheNo_CheckedChanged);
            // 
            // chkAmount
            // 
            this.chkAmount.AutoSize = true;
            this.chkAmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkAmount.Location = new System.Drawing.Point(30, 28);
            this.chkAmount.Name = "chkAmount";
            this.chkAmount.Size = new System.Drawing.Size(59, 17);
            this.chkAmount.TabIndex = 2;
            this.chkAmount.Text = "Amount";
            this.chkAmount.UseVisualStyleBackColor = true;
            this.chkAmount.CheckedChanged += new System.EventHandler(this.chkAmount_CheckedChanged);
            // 
            // chkEntryby
            // 
            this.chkEntryby.AutoSize = true;
            this.chkEntryby.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkEntryby.Location = new System.Drawing.Point(30, 51);
            this.chkEntryby.Name = "chkEntryby";
            this.chkEntryby.Size = new System.Drawing.Size(62, 17);
            this.chkEntryby.TabIndex = 3;
            this.chkEntryby.Text = "Entry By";
            this.chkEntryby.UseVisualStyleBackColor = true;
            this.chkEntryby.CheckedChanged += new System.EventHandler(this.chkEntryby_CheckedChanged);
            // 
            // txtSerach
            // 
            this.txtSerach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSerach.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerach.Location = new System.Drawing.Point(161, 29);
            this.txtSerach.Name = "txtSerach";
            this.txtSerach.Size = new System.Drawing.Size(341, 33);
            this.txtSerach.TabIndex = 4;
            this.txtSerach.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSerach_KeyUp);
            // 
            // chkPost
            // 
            this.chkPost.AutoSize = true;
            this.chkPost.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPost.Location = new System.Drawing.Point(12, 540);
            this.chkPost.Name = "chkPost";
            this.chkPost.Size = new System.Drawing.Size(86, 18);
            this.chkPost.TabIndex = 5;
            this.chkPost.Text = "All(Post)";
            this.chkPost.UseVisualStyleBackColor = true;
            this.chkPost.CheckedChanged += new System.EventHandler(this.chkPost_CheckedChanged);
            // 
            // chkDate
            // 
            this.chkDate.AutoSize = true;
            this.chkDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDate.Location = new System.Drawing.Point(29, 72);
            this.chkDate.Name = "chkDate";
            this.chkDate.Size = new System.Drawing.Size(46, 17);
            this.chkDate.TabIndex = 6;
            this.chkDate.Text = "Date";
            this.chkDate.UseVisualStyleBackColor = true;
            this.chkDate.Click += new System.EventHandler(this.chkDate_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnShow);
            this.groupBox2.Controls.Add(this.dtEndDate);
            this.groupBox2.Controls.Add(this.dtStartDate);
            this.groupBox2.Controls.Add(this.lvlStartDate);
            this.groupBox2.Controls.Add(this.lvlEndDate);
            this.groupBox2.Location = new System.Drawing.Point(520, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(335, 86);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Visible = false;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(275, 20);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(56, 50);
            this.btnShow.TabIndex = 23;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dtEndDate
            // 
            this.dtEndDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.Location = new System.Drawing.Point(92, 51);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(184, 26);
            this.dtEndDate.TabIndex = 22;
            // 
            // dtStartDate
            // 
            this.dtStartDate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.Location = new System.Drawing.Point(92, 19);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(184, 26);
            this.dtStartDate.TabIndex = 21;
            // 
            // lvlStartDate
            // 
            this.lvlStartDate.AutoSize = true;
            this.lvlStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlStartDate.Location = new System.Drawing.Point(12, 24);
            this.lvlStartDate.Name = "lvlStartDate";
            this.lvlStartDate.Size = new System.Drawing.Size(81, 16);
            this.lvlStartDate.TabIndex = 19;
            this.lvlStartDate.Text = "Start Date:";
            // 
            // lvlEndDate
            // 
            this.lvlEndDate.AutoSize = true;
            this.lvlEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lvlEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lvlEndDate.Location = new System.Drawing.Point(16, 55);
            this.lvlEndDate.Name = "lvlEndDate";
            this.lvlEndDate.Size = new System.Drawing.Size(76, 16);
            this.lvlEndDate.TabIndex = 20;
            this.lvlEndDate.Text = "End Date:";
            // 
            // frmSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(868, 655);
            this.isEnterTabAllow = true;
            this.Name = "frmSearch";
            this.Load += new System.EventHandler(this.frmSearch_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AtiqsControlLibrary.SmartListViewDetails lvwVoucherDetails;
        private System.Windows.Forms.TextBox txtSerach;
        private System.Windows.Forms.CheckBox chkEntryby;
        private System.Windows.Forms.CheckBox chkAmount;
        private System.Windows.Forms.CheckBox chkVoucheNo;
        private System.Windows.Forms.CheckBox chkPost;
        private System.Windows.Forms.CheckBox chkDate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DateTimePicker dtEndDate;
        private System.Windows.Forms.DateTimePicker dtStartDate;
        private AtiqsControlLibrary.SmartLabel lvlStartDate;
        private AtiqsControlLibrary.SmartLabel lvlEndDate;

    }
}
