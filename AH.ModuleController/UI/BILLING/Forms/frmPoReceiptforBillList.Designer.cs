namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmPoReceiptforBillList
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
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.btnShow = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dteToDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dteFdate = new System.Windows.Forms.DateTimePicker();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Size = new System.Drawing.Size(192, 33);
            this.frmLabel.Text = "PO Receipt List";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.dteToDate);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.dteFdate);
            this.pnlMain.Controls.Add(this.radPhramacy);
            this.pnlMain.Controls.Add(this.radInventory);
            this.pnlMain.Controls.Add(this.DG);
            // 
            // btnEdit
            // 
            this.btnEdit.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // DG
            // 
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(5, 187);
            this.DG.Name = "DG";
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(849, 433);
            this.DG.TabIndex = 4;
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.ForeColor = System.Drawing.Color.Blue;
            this.radPhramacy.Location = new System.Drawing.Point(145, 152);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 324;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            this.radPhramacy.Click += new System.EventHandler(this.radPhramacy_Click);
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.ForeColor = System.Drawing.Color.Blue;
            this.radInventory.Location = new System.Drawing.Point(16, 152);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 323;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.Click += new System.EventHandler(this.radInventory_Click);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(720, 157);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(52, 23);
            this.btnShow.TabIndex = 329;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(509, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 14);
            this.label4.TabIndex = 328;
            this.label4.Text = "To Date:";
            // 
            // dteToDate
            // 
            this.dteToDate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteToDate.Location = new System.Drawing.Point(573, 159);
            this.dteToDate.Name = "dteToDate";
            this.dteToDate.Size = new System.Drawing.Size(143, 22);
            this.dteToDate.TabIndex = 327;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(300, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 14);
            this.label3.TabIndex = 326;
            this.label3.Text = "From Date:";
            // 
            // dteFdate
            // 
            this.dteFdate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dteFdate.Location = new System.Drawing.Point(379, 159);
            this.dteFdate.Name = "dteFdate";
            this.dteFdate.Size = new System.Drawing.Size(123, 22);
            this.dteFdate.TabIndex = 325;
            // 
            // frmPoReceiptforBillList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(864, 623);
            this.isEnterTabAllow = true;
            this.Name = "frmPoReceiptforBillList";
            this.Load += new System.EventHandler(this.frmPoReceiptforBillList_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dteToDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dteFdate;
    }
}
