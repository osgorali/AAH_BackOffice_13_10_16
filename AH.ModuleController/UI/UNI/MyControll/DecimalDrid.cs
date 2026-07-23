using System;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;

namespace AH.ModuleController.UI
{
    


  
        /// <summary>
        /// </summary>

        #region Numeric3EditField

        class DecimalGridCell : DecimalGridCellTextBox  /* TNumEditBox */, IDataGridViewEditingControl
        {
            private DataGridView dataGridView;  // grid owning this editing control
            private bool valueChanged;


            //private IContainer components;  // editing control's value has changed or not
            private int rowIndex;  //  row index in which the editing control resides

            public DecimalGridCell()
            {
                this.TabStop = false;  // control must not be part of the tabbing loop
            }

            public virtual DataGridView EditingControlDataGridView
            {
                get { return this.dataGridView; }
                set { this.dataGridView = value; }
            }

            public virtual object EditingControlFormattedValue
            {
                get
                {
                    return GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
                }
                set
                {
                    this.Text = (string)value;
                }
            }



            public virtual int EditingControlRowIndex
            {
                get { return this.rowIndex; }
                set { this.rowIndex = value; }
            }

            public virtual bool EditingControlValueChanged
            {
                get { return this.valueChanged; }
                set { this.valueChanged = value; }
            }

            /// <summary>
            /// Property which determines which cursor must be used for the editing panel,
            /// i.e. the parent of the editing control.
            /// </summary>
            public virtual Cursor EditingPanelCursor
            {
                get { return Cursors.Default; }
            }

            /// <summary>
            /// Property which indicates whether the editing control needs to be repositioned 
            /// when its value changes.
            /// </summary>
            public virtual bool RepositionEditingControlOnValueChange
            {
                get { return false; }
            }

            /// <summary>
            /// Method called by the grid before the editing control is shown so it can adapt to the 
            /// provided cell style.
            /// </summary>
            public virtual void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
            {
                this.Font = dataGridViewCellStyle.Font;
                if (dataGridViewCellStyle.BackColor.A < 255)
                {
                    // The NumericUpDown control does not support transparent back colors
                    Color opaqueBackColor = Color.FromArgb(255, dataGridViewCellStyle.BackColor);
                    this.BackColor = opaqueBackColor;
                    this.dataGridView.EditingPanel.BackColor = opaqueBackColor;
                }
                else
                {
                    this.BackColor = dataGridViewCellStyle.BackColor;
                }
                this.ForeColor = dataGridViewCellStyle.ForeColor;

            }

            /// <summary>
            /// Method called by the grid on keystrokes to determine if the editing control is
            /// interested in the key or not.
            /// </summary>
            public virtual bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
            {
                switch (keyData & Keys.KeyCode)
                {
                    case Keys.Right:
                    case Keys.Left:
                    case Keys.Down:
                    case Keys.Up:
                    case Keys.Home:
                    case Keys.End:
                    case Keys.Delete:
                        return true;
                }
                return !dataGridViewWantsInputKey;
            }

            /// <summary>
            /// Returns the current value of the editing control.
            /// </summary>
            public virtual object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
            {
                return this.Text;
            }

            /// <summary>
            /// Called by the grid to give the editing control a chance to prepare itself for
            /// the editing session.
            /// </summary>
            /// 

            public virtual void PrepareEditingControlForEdit(bool selectAll)
            {
                if (selectAll)
                {
                    this.SelectAll();
                }
                else
                {
                    this.SelectionStart = this.Text.Length;
                }
            }



            // End of the IDataGridViewEditingControl interface implementation

            /// <summary>
            /// Small utility function that updates the local dirty state and 
            /// notifies the grid of the value change.
            /// </summary>
            private void NotifyDataGridViewOfValueChange()
            {
                if (!this.valueChanged)
                {
                    this.valueChanged = true;
                    this.dataGridView.NotifyCurrentCellDirty(true);
                }
            }


            /// <summary>
            /// Listen to the KeyPress notification to know when the value changed, and 
            /// notify the grid of the change.
            /// </summary>
            protected override void OnKeyPress(KeyPressEventArgs e)
            {
                base.OnKeyPress(e);


                // The value changes when a digit, the decimal separator or the negative sign is pressed.
                bool notifyValueChange = false;

                if (char.IsDigit(e.KeyChar))
                {
                    notifyValueChange = true;
                }
                else
                {
                    System.Globalization.NumberFormatInfo numberFormatInfo = System.Globalization.CultureInfo.CurrentCulture.NumberFormat;
                    string decimalSeparatorStr = numberFormatInfo.NumberDecimalSeparator;
                    string groupSeparatorStr = numberFormatInfo.NumberGroupSeparator;
                    string negativeSignStr = numberFormatInfo.NegativeSign;
                    if (!string.IsNullOrEmpty(decimalSeparatorStr) && decimalSeparatorStr.Length == 1)
                    {
                        notifyValueChange = decimalSeparatorStr[0] == e.KeyChar;
                    }
                    if (!notifyValueChange && !string.IsNullOrEmpty(groupSeparatorStr) && groupSeparatorStr.Length == 1)
                    {
                        notifyValueChange = groupSeparatorStr[0] == e.KeyChar;
                    }
                    if (!notifyValueChange && !string.IsNullOrEmpty(negativeSignStr) && negativeSignStr.Length == 1)
                    {
                        notifyValueChange = negativeSignStr[0] == e.KeyChar;
                    }
                }

                if (notifyValueChange)
                {
                    // Let the DataGridView know about the value change
                    NotifyDataGridViewOfValueChange();
                }
            }

            /// <summary>
            /// Listen to the ValueChanged notification to forward the change to the grid.
            /// </summary>
            protected override void OnTextChanged(EventArgs e)
            {
                base.OnTextChanged(e);

                if (this.Focused)
                {
                    // Let the DataGridView know about the value change
                    NotifyDataGridViewOfValueChange();
                }
            }




            private void InitializeComponent()
            {
                this.SuspendLayout();
                this.ResumeLayout(false);

            }



        }

        //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@




        #endregion

        #region TNumEditDataGridViewColumn
        public class DecimalGridColumn : DataGridViewTextBoxColumn
        {
            private const int m_allowMaxDecimalLength = 6;

            public DecimalGridColumn()
            {
                NumericCell cell = new NumericCell();
                //DecimalGridCell cell = new DecimalGridCell();
                base.CellTemplate = cell;

                base.SortMode = DataGridViewColumnSortMode.Automatic;
                base.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                //base.DefaultCellStyle.Format = "{0:0.000}" + this.DecimalLength.ToString();

            }

            //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@




            private NumericCell NumEditCellTemplate
            {
                get
                {
                    NumericCell cell = this.CellTemplate as NumericCell;
                    if (cell == null)
                    {
                        throw new InvalidOperationException("TNumEditDataGridViewColumn does not have a CellTemplate.");
                    }
                    return cell;
                }
            }

            [
                Browsable(false),
                DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)
            ]
            public override DataGridViewCell CellTemplate
            {
                get { return base.CellTemplate; }
                set
                {
                    NumericCell cell = value as NumericCell;
                    if (value != null && cell == null)
                    {
                        throw new InvalidCastException("Value provided for CellTemplate must be of type TEditNumDataGridViewCell or derive from it.");
                    }
                    base.CellTemplate = value;
                }
            }

            [
                Category("Appearance"),
                DefaultValue(0),
                Description("The decimal length of cell value.")
            ]
            public int DecimalLength
            {
                get { return this.NumEditCellTemplate.DecimalLength; }
                set
                {
                    if (value < 0 || value > m_allowMaxDecimalLength)
                    {
                        throw new ArgumentOutOfRangeException("The DecimalLength must be between 0 and " + m_allowMaxDecimalLength.ToString() + ".");
                    }

                    base.DefaultCellStyle.Format = "F" + value.ToString();

                    this.NumEditCellTemplate.DecimalLength = value;
                    if (this.DataGridView != null)
                    {
                        // Update all the existing DataGridViewNumericUpDownCell cells in the column accordingly.
                        DataGridViewRowCollection dataGridViewRows = this.DataGridView.Rows;
                        int rowCount = dataGridViewRows.Count;
                        for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                        {
                            // Be careful not to unshare rows unnecessarily. 
                            // This could have severe performance repercussions.
                            DataGridViewRow dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                            NumericCell dataGridViewCell = dataGridViewRow.Cells[this.Index] as NumericCell;
                            if (dataGridViewCell != null)
                            {
                                // Call the internal SetDecimalPlaces method instead of the property to avoid invalidation 
                                // of each cell. The whole column is invalidated later in a single operation for better performance.
                                dataGridViewCell.SetDecimalLength(rowIndex, value);
                            }
                        }
                        this.DataGridView.InvalidateColumn(this.Index);
                        // TODO: Call the grid's autosizing methods to autosize the column, rows, column headers / row headers as needed.
                    }
                }
            }

            [
                Category("Appearance"),
                DefaultValue(true),
                Description("Whether negative sign is allowed or not.")
            ]
            public bool AllowNegative
            {
                get { return this.NumEditCellTemplate.AllowNegative; }
                set
                {
                    this.NumEditCellTemplate.AllowNegative = value;
                    if (this.DataGridView != null)
                    {
                        DataGridViewRowCollection dataGridViewRows = this.DataGridView.Rows;
                        int rowCount = dataGridViewRows.Count;
                        for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                        {
                            DataGridViewRow dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                            NumericCell dataGridViewCell = dataGridViewRow.Cells[this.Index] as NumericCell;
                            if (dataGridViewCell != null)
                            {
                                dataGridViewCell.EnableNegative(rowIndex, value);
                            }
                        }
                    }
                }
            }

            [
                Category("Appearance"),
                DefaultValue(false),
                Description("Whether show null when value is zero or not.")
            ]
            public bool ShowNullWhenZero
            {
                get { return this.NumEditCellTemplate.ShowNullWhenZero; }
                set
                {
                    this.NumEditCellTemplate.ShowNullWhenZero = value;
                    if (this.DataGridView != null)
                    {
                        DataGridViewRowCollection dataGridViewRows = this.DataGridView.Rows;
                        int rowCount = dataGridViewRows.Count;
                        for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                        {
                            DataGridViewRow dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                            NumericCell dataGridViewCell = dataGridViewRow.Cells[this.Index] as NumericCell;
                            if (dataGridViewCell != null)
                            {
                                dataGridViewCell.EnableShowNullWhenZero(rowIndex, value);
                            }
                        }
                        this.DataGridView.InvalidateColumn(this.Index);
                    }
                }
            }


            public override string ToString()
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder(100);
                sb.Append("TNumEditDataGridViewColumn { Name=");
                sb.Append(this.Name);
                sb.Append(", Index=");
                sb.Append(this.Index.ToString(CultureInfo.CurrentCulture));
                sb.Append(" }");
                return sb.ToString();
            }
        }

        #endregion

        #region TNumEditDataGridViewCell

        public class NumericCell : DataGridViewTextBoxCell
        {
            //@@@@@@@@@@@@@@@


            private bool m_showNullWhenZero = false;
            private bool m_allowNegative = true;
            private int m_decimalLength = 2;

            private static Type defaultEditType = typeof(DecimalGridCell);
            private static Type defaultValueType = typeof(System.Decimal);

            public NumericCell() { }

            [DefaultValue(0)]
            public int DecimalLength
            {
                get { return m_decimalLength; }
                set
                {
                    if (m_decimalLength != value)
                    {
                        SetDecimalLength(this.RowIndex, value);
                        OnCommonChange();  // Assure that the cell/column gets repainted and autosized if needed
                    }
                }
            }

            [DefaultValue(true)]
            public bool AllowNegative
            {
                get { return m_allowNegative; }
                set
                {
                    if (m_allowNegative != value)
                    {
                        EnableNegative(this.RowIndex, value);
                    }
                }
            }

            [DefaultValue(false)]
            public bool ShowNullWhenZero
            {
                get { return m_showNullWhenZero; }
                set
                {
                    if (m_showNullWhenZero != value)
                    {
                        EnableShowNullWhenZero(this.RowIndex, value);
                        OnCommonChange();
                    }
                }
            }

            private DecimalGridCell EditingTNumEditBox
            {
                get
                {
                    return this.DataGridView.EditingControl as DecimalGridCell;
                }
            }

            public override Type EditType
            {
                get { return defaultEditType; }
            }

            public override Type ValueType
            {
                get
                {
                    Type valueType = base.ValueType;
                    if (valueType != null)
                    {
                        return valueType;
                    }
                    return defaultValueType;
                }
            }

            /// <summary>
            /// If set 0/1.23 to two cells, it will throw Exception when sort by clicking column header.
            /// Override this method to ensure the type of value.
            /// </summary>
            /// 
            // @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@ 
            protected override bool SetValue(int rowIndex, object value)
            {
                string val = "";
                try
                {

                    val = string.Format("{0:0.00}", Convert.ToDecimal(value));  //Convert.ToString(value); //Math.Round(System.Convert.ToDecimal(value), m_decimalLength);

                }
                catch { }
                return base.SetValue(rowIndex, val);  // if set 0 and 1.23, it will throw exception when sort
            }

            [EditorBrowsable(EditorBrowsableState.Advanced)]
            public override void DetachEditingControl()
            {
                DataGridView dataGridView = this.DataGridView;
                if (dataGridView == null || dataGridView.EditingControl == null)
                {
                    throw new InvalidOperationException("Cell is detached or its grid has no editing control.");
                }
                base.DetachEditingControl();
            }

            /// <summary>
            /// Consider the decimal in the formatted representation of the cell value.
            /// </summary>
            protected override object GetFormattedValue(object value,
                                                        int rowIndex,
                                                        ref DataGridViewCellStyle cellStyle,
                                                        TypeConverter valueTypeConverter,
                                                        TypeConverter formattedValueTypeConverter,
                                                        DataGridViewDataErrorContexts context)
            {
                object baseFormattedValue = base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
                string formattedText = baseFormattedValue as string;

                if (value == null || string.IsNullOrEmpty(formattedText))
                {
                    return baseFormattedValue;
                }
                string unformattedDecimal = System.Convert.ToString(value); // 123.1 to "123.1"
                string formattedDecimal = System.Convert.ToString(formattedText); // 123.1 to "123.12" if DecimalLength is 2

                if (unformattedDecimal == "0.0m" && m_showNullWhenZero)
                {
                    return base.GetFormattedValue(null, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
                }

                if (unformattedDecimal == formattedDecimal)
                {
                    return value; //formattedDecimal.ToString("F" + m_decimalLength.ToString());
                }
                return formattedText;
            }

            private void OnCommonChange()
            {
                if (this.DataGridView != null && !this.DataGridView.IsDisposed && !this.DataGridView.Disposing)
                {
                    if (this.RowIndex == -1)
                    {
                        this.DataGridView.InvalidateColumn(this.ColumnIndex);
                    }
                    else
                    {
                        this.DataGridView.UpdateCellValue(this.ColumnIndex, this.RowIndex);
                    }
                }
            }

            private bool OwnsEditingControl(int rowIndex)
            {
                if (rowIndex == -1 || this.DataGridView == null)
                {
                    return false;
                }
                DecimalGridCell editingControl = this.DataGridView.EditingControl as DecimalGridCell;
                return editingControl != null && rowIndex == ((IDataGridViewEditingControl)editingControl).EditingControlRowIndex;
            }

            internal void SetDecimalLength(int rowIndex, int value)
            {
                m_decimalLength = value;
                if (OwnsEditingControl(rowIndex))
                {

                    // this.EditingTNumEditBox.DecimalLength = value;
                }
            }

            internal void EnableNegative(int rowIndex, bool value)
            {
                m_allowNegative = value;
                if (OwnsEditingControl(rowIndex))
                {
                    //  this.EditingTNumEditBox.AllowNegative = value;
                }
            }

            internal void EnableShowNullWhenZero(int rowIndex, bool value)
            {
                m_showNullWhenZero = value;
            }

            public override string ToString()
            {
                return "TNumEditDataGridViewCell { ColIndex=" + ColumnIndex.ToString(CultureInfo.CurrentCulture) +
                    ", RowIndex=" + RowIndex.ToString(CultureInfo.CurrentCulture) + " }";
            }


        }

        #endregion

        #region Used for Numeric Text Box
        public class DecimalGridCellTextBox : System.Windows.Forms.TextBox
        {
            bool allowSpace = false;
            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (e.KeyData == Keys.Enter)
                {
                    this.ProcessDialogKey(Keys.Tab);
                }
            }
            protected override void InitLayout()
            {
                base.InitLayout();
                this.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
                this.Text = "0.0";
            }



            // Restricts the entry of characters to digits (including hex), the negative sign,
            // the decimal point, and editing keystrokes (backspace).
            protected override void OnClick(EventArgs e)
            {
                base.OnClick(e);
                int i = this.Text.Length;
                this.Select(0, i);
            }

            protected override void OnEnter(EventArgs e)
            {
                base.OnEnter(e);
                int i = this.Text.Length;
                this.Select(0, i);
                //  this.BackColor = System.Drawing.Color.LightSkyBlue;


            }



            // Get . point
            // Not Used
            //private int GetDCpoint()
            //{
            //    string st = this.Text;
            //    for (int i = 0; i < st.Length; i++)
            //    {
            //        if (st[i].ToString() == ".")
            //        {
            //            //return ReverseString(sb.ToString());
            //            //sb.Append(st[i]);
            //            return 1;
            //        }

            //    }
            //    return 0;

            //}


            protected override void OnLeave(EventArgs e)
            {
                base.OnLeave(e);
                //int i=this.Text.Length;


                if (string.IsNullOrEmpty(this.Text) == true)
                {
                    this.Text = "0.0";

                }
                else if (string.IsNullOrEmpty(this.Text) != true)
                {
                    this.Text = string.Format("{0:0.0}", Convert.ToDouble(this.Text));
                }
                this.BackColor = System.Drawing.Color.White;

            }


            protected override void OnTextChanged(EventArgs e)
            {
                base.OnTextChanged(e);

                if (!string.IsNullOrEmpty(this.Text))
                {
                    if (this.Text.Substring(0, 1) == ".")
                    {
                        this.Text = "0.";
                        this.SelectionStart = 2;
                    }
                }
            }


            protected override void OnKeyPress(System.Windows.Forms.KeyPressEventArgs e)
            {
                base.OnKeyPress(e);

                System.Globalization.NumberFormatInfo numberFormatInfo = System.Globalization.CultureInfo.CurrentCulture.NumberFormat;
                string decimalSeparator = numberFormatInfo.NumberDecimalSeparator;
                string groupSeparator = numberFormatInfo.NumberGroupSeparator;
                string negativeSign = numberFormatInfo.NegativeSign;


                string keyInput = e.KeyChar.ToString();

                if (Char.IsDigit(e.KeyChar))
                {
                    // Digits are OK
                }
                else if (keyInput.Equals(decimalSeparator))
                {
                    if (this.Text.IndexOf('.') > -1)
                    {
                        e.Handled = true;
                    }

                    // Decimal separator is OK
                }

                //region for negative
                //else if (keyInput.Equals(negativeSign) && this.Text.IndexOf(negativeSign)==0)
                //{
                //   // e.Handled = false;
                //}

                else if (e.KeyChar == '\b')
                {
                    // Backspace key is OK
                }
                else if (this.allowSpace && e.KeyChar == ' ')
                {

                }
                else if (e.KeyChar == 13)
                {
                    if (string.IsNullOrEmpty(this.Text) == true)
                    {
                        this.Text = "0.0";
                    }
                    else if (string.IsNullOrEmpty(this.Text) != true)
                    {
                        this.Text = string.Format("{0:0.0}", Convert.ToDouble(this.Text));
                    }
                    //this.BackColor = System.Drawing.Color.White;
                }

                else
                {
                    // Swallow this invalid key and beep
                    e.Handled = true;
                    //    MessageBeep();
                }
            }

            public int IntValue
            {
                get
                {
                    return Int32.Parse(this.Text);
                }
            }

            public decimal DecimalValue
            {
                get
                {
                    return Decimal.Parse(this.Text);
                }
            }

            public bool AllowSpace
            {
                set
                {
                    this.allowSpace = value;
                }

                get
                {
                    return this.allowSpace;
                }
            }
            //public bool AllowNegative
            //{
            //    set
            //    {
            //        this.AllowNegative = value;
            //    }
            //    get
            //    {
            //        return this.AllowNegative;
            //    }
            //}       

        }

        #endregion

        #region used for Button
        public partial class MyButton : System.Windows.Forms.Button
        {
            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (e.KeyData == Keys.Enter)
                {
                    this.ProcessDialogKey(Keys.Tab);
                }
            }

            protected override void OnEnter(EventArgs e)
            {
                base.OnEnter(e);
                this.BackColor = System.Drawing.Color.LightSkyBlue;
            }

            protected override void OnLeave(EventArgs e)
            {
                base.OnLeave(e);

                this.BackColor = System.Drawing.Color.LightGray;
            }

        }
        #endregion



    }

