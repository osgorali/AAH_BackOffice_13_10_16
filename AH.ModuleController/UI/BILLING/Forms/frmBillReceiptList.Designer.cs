namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmBillReceiptList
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
            this.DG = new System.Windows.Forms.DataGridView();
            this.txtSerach = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dteFdate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dteToDate = new System.Windows.Forms.DateTimePicker();
            this.btnShow = new System.Windows.Forms.Button();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.radPharmacy = new System.Windows.Forms.RadioButton();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(328, 8);
            this.frmLabel.Size = new System.Drawing.Size(192, 33);
            this.frmLabel.Text = "Bill Receipt List";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.dteToDate);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.dteFdate);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.txtSerach);
            this.pnlMain.Controls.Add(this.DG);
            this.pnlMain.Size = new System.Drawing.Size(863, 668);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.radPharmacy);
            this.pnlTop.Controls.Add(this.radInventory);
            this.pnlTop.Controls.SetChildIndex(this.frmLabel, 0);
            this.pnlTop.Controls.SetChildIndex(this.btnTopClose, 0);
            this.pnlTop.Controls.SetChildIndex(this.radInventory, 0);
            this.pnlTop.Controls.SetChildIndex(this.radPharmacy, 0);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(412, 586);
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(299, 586);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(525, 586);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(186, 586);
            this.btnNew.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(747, 586);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(636, 586);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 625);
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(4, 177);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(853, 483);
            this.DG.TabIndex = 301;
            this.DG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellContentClick);
            // 
            // txtSerach
            // 
            this.txtSerach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSerach.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerach.Location = new System.Drawing.Point(70, 151);
            this.txtSerach.Name = "txtSerach";
            this.txtSerach.Size = new System.Drawing.Size(201, 22);
            this.txtSerach.TabIndex = 302;
            this.txtSerach.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSerach_KeyUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 14);
            this.label1.TabIndex = 303;
            this.label1.Text = "Serach:";
            // 
            // dteFdate
            // 
            this.dteFdate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteFdate.Location = new System.Drawing.Point(453, 151);
            this.dteFdate.Name = "dteFdate";
            this.dteFdate.Size = new System.Drawing.Size(123, 22);
            this.dteFdate.TabIndex = 304;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(374, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 14);
            this.label3.TabIndex = 305;
            this.label3.Text = "From Date:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(583, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 14);
            this.label4.TabIndex = 307;
            this.label4.Text = "To Date:";
            // 
            // dteToDate
            // 
            this.dteToDate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteToDate.Location = new System.Drawing.Point(647, 151);
            this.dteToDate.Name = "dteToDate";
            this.dteToDate.Size = new System.Drawing.Size(143, 22);
            this.dteToDate.TabIndex = 306;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(796, 150);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(52, 23);
            this.btnShow.TabIndex = 308;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.ForeColor = System.Drawing.Color.Yellow;
            this.radInventory.Location = new System.Drawing.Point(13, 23);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(98, 20);
            this.radInventory.TabIndex = 15;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.Click += new System.EventHandler(this.radInventory_Click);
            // 
            // radPharmacy
            // 
            this.radPharmacy.AutoSize = true;
            this.radPharmacy.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPharmacy.ForeColor = System.Drawing.Color.Yellow;
            this.radPharmacy.Location = new System.Drawing.Point(139, 24);
            this.radPharmacy.Name = "radPharmacy";
            this.radPharmacy.Size = new System.Drawing.Size(99, 20);
            this.radPharmacy.TabIndex = 16;
            this.radPharmacy.Text = "Pharmacy";
            this.radPharmacy.UseVisualStyleBackColor = true;
            this.radPharmacy.Click += new System.EventHandler(this.radPharmacy_Click);
            // 
            // frmBillReceiptList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(864, 650);
            this.isEnterTabAllow = true;
            this.Name = "frmBillReceiptList";
            this.Load += new System.EventHandler(this.frmBillReceiptList_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dteToDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dteFdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSerach;
        private System.Windows.Forms.RadioButton radPharmacy;
        private System.Windows.Forms.RadioButton radInventory;
    }
}
