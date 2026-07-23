namespace AH.ModuleController.UI.BILLING.Forms
{
    partial class frmSupplierUpdate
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
            this.DGLeft = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.DGRight = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSupplierNameBangle = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSupplierTypeBangla = new System.Windows.Forms.TextBox();
            this.btnList = new System.Windows.Forms.Button();
            this.radcontartcor = new System.Windows.Forms.RadioButton();
            this.radPhramacy = new System.Windows.Forms.RadioButton();
            this.radInventory = new System.Windows.Forms.RadioButton();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGRight)).BeginInit();
            this.SuspendLayout();
            // 
            // frmLabel
            // 
            this.frmLabel.Location = new System.Drawing.Point(411, 9);
            this.frmLabel.Size = new System.Drawing.Size(283, 33);
            this.frmLabel.Text = "Supplier Bangla Config";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.radcontartcor);
            this.pnlMain.Controls.Add(this.radPhramacy);
            this.pnlMain.Controls.Add(this.radInventory);
            this.pnlMain.Controls.Add(this.btnList);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.txtSupplierTypeBangla);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.txtSupplierNameBangle);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.DGRight);
            this.pnlMain.Controls.Add(this.DGLeft);
            this.pnlMain.Controls.Add(this.textBox1);
            this.pnlMain.Size = new System.Drawing.Size(1141, 636);
            // 
            // pnlTop
            // 
            this.pnlTop.Size = new System.Drawing.Size(1144, 58);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(910, 555);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(576, 555);
            this.btnSave.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(249, 553);
            this.btnDelete.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(796, 555);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1024, 555);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(360, 553);
            this.btnPrint.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Size = new System.Drawing.Size(1144, 25);
            // 
            // DGLeft
            // 
            this.DGLeft.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.DGLeft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGLeft.Location = new System.Drawing.Point(11, 229);
            this.DGLeft.Name = "DGLeft";
            this.DGLeft.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGLeft.Size = new System.Drawing.Size(402, 352);
            this.DGLeft.TabIndex = 171;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(11, 196);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(402, 27);
            this.textBox1.TabIndex = 170;
            this.textBox1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyUp);
            // 
            // DGRight
            // 
            this.DGRight.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.DGRight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGRight.Location = new System.Drawing.Point(754, 198);
            this.DGRight.Name = "DGRight";
            this.DGRight.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGRight.Size = new System.Drawing.Size(377, 352);
            this.DGRight.TabIndex = 172;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAdd.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(754, 165);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(53, 31);
            this.btnAdd.TabIndex = 173;
            this.btnAdd.Text = ">>";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(429, 225);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 18);
            this.label3.TabIndex = 175;
            this.label3.Text = "Supplier Bangla Name";
            // 
            // txtSupplierNameBangle
            // 
            this.txtSupplierNameBangle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierNameBangle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtSupplierNameBangle.Location = new System.Drawing.Point(429, 255);
            this.txtSupplierNameBangle.Name = "txtSupplierNameBangle";
            this.txtSupplierNameBangle.Size = new System.Drawing.Size(319, 26);
            this.txtSupplierNameBangle.TabIndex = 174;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(429, 305);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 18);
            this.label1.TabIndex = 177;
            this.label1.Text = "Sypplier Type(Bangla)";
            // 
            // txtSupplierTypeBangla
            // 
            this.txtSupplierTypeBangla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierTypeBangla.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtSupplierTypeBangla.Location = new System.Drawing.Point(429, 335);
            this.txtSupplierTypeBangla.Name = "txtSupplierTypeBangla";
            this.txtSupplierTypeBangla.Size = new System.Drawing.Size(319, 26);
            this.txtSupplierTypeBangla.TabIndex = 176;
            // 
            // btnList
            // 
            this.btnList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnList.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnList.ForeColor = System.Drawing.Color.Black;
            this.btnList.Location = new System.Drawing.Point(813, 165);
            this.btnList.Name = "btnList";
            this.btnList.Size = new System.Drawing.Size(53, 31);
            this.btnList.TabIndex = 178;
            this.btnList.Text = "List";
            this.btnList.UseVisualStyleBackColor = false;
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // radcontartcor
            // 
            this.radcontartcor.AutoSize = true;
            this.radcontartcor.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radcontartcor.Location = new System.Drawing.Point(312, 165);
            this.radcontartcor.Name = "radcontartcor";
            this.radcontartcor.Size = new System.Drawing.Size(92, 18);
            this.radcontartcor.TabIndex = 185;
            this.radcontartcor.Text = "Contractor";
            this.radcontartcor.UseVisualStyleBackColor = true;
            this.radcontartcor.CheckedChanged += new System.EventHandler(this.radcontartcor_CheckedChanged);
            // 
            // radPhramacy
            // 
            this.radPhramacy.AutoSize = true;
            this.radPhramacy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPhramacy.Location = new System.Drawing.Point(145, 165);
            this.radPhramacy.Name = "radPhramacy";
            this.radPhramacy.Size = new System.Drawing.Size(86, 18);
            this.radPhramacy.TabIndex = 184;
            this.radPhramacy.Text = "Pharmacy";
            this.radPhramacy.UseVisualStyleBackColor = true;
            this.radPhramacy.CheckedChanged += new System.EventHandler(this.radPhramacy_CheckedChanged);
            // 
            // radInventory
            // 
            this.radInventory.AutoSize = true;
            this.radInventory.Checked = true;
            this.radInventory.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radInventory.Location = new System.Drawing.Point(16, 165);
            this.radInventory.Name = "radInventory";
            this.radInventory.Size = new System.Drawing.Size(86, 18);
            this.radInventory.TabIndex = 183;
            this.radInventory.TabStop = true;
            this.radInventory.Text = "Inventory";
            this.radInventory.UseVisualStyleBackColor = true;
            this.radInventory.CheckedChanged += new System.EventHandler(this.radInventory_CheckedChanged);
            // 
            // frmSupplierUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1144, 623);
            this.isEnterTabAllow = true;
            this.Name = "frmSupplierUpdate";
            this.Load += new System.EventHandler(this.frmSupplierUpdate_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGRight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGLeft;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView DGRight;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSupplierTypeBangla;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSupplierNameBangle;
        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.RadioButton radcontartcor;
        private System.Windows.Forms.RadioButton radPhramacy;
        private System.Windows.Forms.RadioButton radInventory;
    }
}
