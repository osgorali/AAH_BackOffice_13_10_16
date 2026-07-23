namespace AH.ModuleController.UI.INVMS.Forms
{
    partial class frmParientSearch_Latest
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dg = new System.Windows.Forms.DataGridView();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.lb = new System.Windows.Forms.Label();
            this.p = new System.Windows.Forms.Panel();
            this.btn_find = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tdt = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.fdt = new System.Windows.Forms.DateTimePicker();
            this.m = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.changeBrandToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.p.SuspendLayout();
            this.m.SuspendLayout();
            this.SuspendLayout();
            // 
            // dg
            // 
            this.dg.AllowUserToAddRows = false;
            this.dg.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dg.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dg.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.DefaultCellStyle = dataGridViewCellStyle3;
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(0, 29);
            this.dg.MultiSelect = false;
            this.dg.Name = "dg";
            this.dg.ReadOnly = true;
            this.dg.RowHeadersVisible = false;
            this.dg.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dg.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dg.Size = new System.Drawing.Size(995, 495);
            this.dg.TabIndex = 4;
            this.dg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellClick);
            this.dg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellContentClick);
            this.dg.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_CellDoubleClick);
            this.dg.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dg_CellMouseClick);
            this.dg.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dg_MouseClick);
            // 
            // txt_search
            // 
            this.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(98, 3);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(378, 21);
            this.txt_search.TabIndex = 356;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Location = new System.Drawing.Point(3, 6);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(56, 13);
            this.lb.TabIndex = 355;
            this.lb.Text = "Search By";
            // 
            // p
            // 
            this.p.Controls.Add(this.btn_find);
            this.p.Controls.Add(this.label2);
            this.p.Controls.Add(this.tdt);
            this.p.Controls.Add(this.label1);
            this.p.Controls.Add(this.fdt);
            this.p.Location = new System.Drawing.Point(485, 2);
            this.p.Name = "p";
            this.p.Size = new System.Drawing.Size(510, 23);
            this.p.TabIndex = 357;
            // 
            // btn_find
            // 
            this.btn_find.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_find.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btn_find.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_find.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_find.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_find.ForeColor = System.Drawing.Color.White;
            this.btn_find.Location = new System.Drawing.Point(245, -1);
            this.btn_find.Name = "btn_find";
            this.btn_find.Size = new System.Drawing.Size(64, 25);
            this.btn_find.TabIndex = 329;
            this.btn_find.Text = "Show";
            this.btn_find.UseVisualStyleBackColor = false;
            this.btn_find.Click += new System.EventHandler(this.btn_find_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(127, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "To";
            // 
            // tdt
            // 
            this.tdt.CustomFormat = "dd/MM/yyyy";
            this.tdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tdt.Location = new System.Drawing.Point(151, 2);
            this.tdt.Name = "tdt";
            this.tdt.Size = new System.Drawing.Size(79, 20);
            this.tdt.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "From";
            // 
            // fdt
            // 
            this.fdt.CustomFormat = "dd/MM/yyyy";
            this.fdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fdt.Location = new System.Drawing.Point(44, 2);
            this.fdt.Name = "fdt";
            this.fdt.Size = new System.Drawing.Size(79, 20);
            this.fdt.TabIndex = 9;
            // 
            // m
            // 
            this.m.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changeBrandToolStripMenuItem});
            this.m.Name = "m";
            this.m.Size = new System.Drawing.Size(170, 26);
            // 
            // changeBrandToolStripMenuItem
            // 
            this.changeBrandToolStripMenuItem.Name = "changeBrandToolStripMenuItem";
            this.changeBrandToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.changeBrandToolStripMenuItem.Text = "Print Indent Invoice";
            this.changeBrandToolStripMenuItem.Click += new System.EventHandler(this.changeBrandToolStripMenuItem_Click);
            // 
            // frmParientSearch_Latest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(994, 524);
            this.Controls.Add(this.p);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.lb);
            this.Controls.Add(this.dg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmParientSearch_Latest";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient Search::";
            this.Load += new System.EventHandler(this.frmParientSearch_Latest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.p.ResumeLayout(false);
            this.p.PerformLayout();
            this.m.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dg;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Panel p;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker tdt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker fdt;
        private System.Windows.Forms.Button btn_find;
        private System.Windows.Forms.ContextMenuStrip m;
        private System.Windows.Forms.ToolStripMenuItem changeBrandToolStripMenuItem;
    }
}