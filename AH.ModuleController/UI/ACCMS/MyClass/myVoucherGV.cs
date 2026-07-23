using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace AH.ModuleController.UI.ACCMS
{
    class MyGrid : DataGridView
    {
        public int colPosition { get; set; }
        private Color _borderColor = Color.Black;
        private ButtonBorderStyle _borderStyle = ButtonBorderStyle.Solid;
        private static int WM_PAINT = 0x000F;

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Return && this.EndEdit())
            {
                this.AllowUserToAddRows = false;
                try
                {
                    if (this.CurrentCell.ColumnIndex < 5)
                    {
                        this.CurrentCell = this[this.CurrentCell.ColumnIndex + 1, this.CurrentCell.RowIndex];
                       
                        this.BeginEdit(true);
                    }
                    else if (this.CurrentCell.ColumnIndex == 6)
                    {
                        if (this.Rows.Count - 1 == this.CurrentCell.RowIndex && decimal.Parse(this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim() == "" ? "0" : this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim()) > 0)
                        {
                            this.Rows.Add(1);
                            this.CurrentCell = this[0, this.CurrentCell.RowIndex + 1];
                        }
                        else
                        {
                            if (this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim() == "")
                            {
                                this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells["Amount"];
                            }
                            else if (decimal.Parse(this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim()) == 0)
                            {
                                this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells["Amount"];
                            }
                            else
                            {
                                this.CurrentCell = this[0, this.CurrentCell.RowIndex + 1];
                            }
                        }
                        this.BeginEdit(true);
                    }

                }
                catch { }
                return true;
            }
            return base.ProcessDialogKey(keyData);

        }


        private bool IsExist_GL_In_GV(string gl_Code)
        {
            foreach (DataGridViewRow dr in this.Rows)
            {
                try
                {
                    if (this.CurrentCell.RowIndex != dr.Cells[0].RowIndex)
                        if (dr.Cells[1].Value.ToString().Trim() == gl_Code.ToString().Trim())
                        {
                            return true;
                            //break;
                        }
                }
                catch { }
            }
            return false;
        }


        protected override bool ProcessDataGridViewKey(KeyEventArgs e)
        {
            if (e.KeyData == Keys.Return && this.EndEdit())
            {
                try
                {
                    if (this.CurrentCell.ColumnIndex < 6)
                    {
                        this.CurrentCell = this[this.CurrentCell.ColumnIndex + 1, this.CurrentCell.RowIndex];
                        this.BeginEdit(true);
                    }
                    else if (this.CurrentCell.ColumnIndex == 6)
                    {
                        if (this.Rows.Count - 1 == this.CurrentCell.RowIndex && decimal.Parse(this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim() == "" ? "0" : this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim()) > 0)
                        {
                            this.Rows.Add(1);
                            this.CurrentCell = this[0, this.CurrentCell.RowIndex + 1];
                        }
                        else
                        {
                            if (this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim() == "")
                            {
                                this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells["Amount"];
                            }
                            else if (decimal.Parse(this.Rows[this.CurrentCell.RowIndex].Cells["Amount"].EditedFormattedValue.ToString().Trim()) == 0)
                            {
                                this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells["Amount"];
                            }
                            else
                            {
                                this.CurrentCell = this[0, this.CurrentCell.RowIndex + 1];
                            }
                        }
                        this.BeginEdit(true);
                    }
                }
                catch { }
                return true;
            }
            return base.ProcessDataGridViewKey(e);
        }



        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_PAINT)
            {
                Graphics g = Graphics.FromHwnd(Handle);
                Rectangle bounds = new Rectangle(0, 0, Width, Height);
                ControlPaint.DrawBorder(g, bounds, _borderColor, _borderStyle);
            }
        }
        protected override void OnEditingControlShowing(DataGridViewEditingControlShowingEventArgs e)
        {
            base.OnEditingControlShowing(e);
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;
                ((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
                ((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            }
        }
        protected override void OnCellEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellEnter(e);
            this.BeginEdit(true);
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                _borderColor = value;
                Invalidate(); // causes control to be redrawn
            }
        }

        [Category("Appearance")]
        public ButtonBorderStyle BorderStyle
        {
            get { return _borderStyle; }
            set
            {
                _borderStyle = value;
                Invalidate();
            }
        }

    }

}
