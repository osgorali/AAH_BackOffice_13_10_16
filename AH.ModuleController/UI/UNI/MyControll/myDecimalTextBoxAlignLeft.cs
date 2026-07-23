// Decompiled with JetBrains decompiler
// Type: System.Windows.Form.myDecimalTextBoxAlignLeft
// Assembly: System.Windows.Form, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 0844B66E-0BB0-40CD-BF5B-EB86130A1460
// Assembly location: C:\Users\aloke\Desktop\System.Windows.Form.dll

using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;


  public class myDecimalTextBoxAlignLeft : TextBox
  {
    private static int WM_PAINT = 15;
    private Color _borderColor = Color.Black;
    private ButtonBorderStyle _borderStyle = ButtonBorderStyle.Solid;
    private bool allowSpace = false;

    protected override void OnKeyDown(KeyEventArgs e)
    {
      base.OnKeyDown(e);
      if (e.KeyData != Keys.Return)
        return;
      this.ProcessDialogKey(Keys.Tab);
    }

    protected override void InitLayout()
    {
      base.InitLayout();
      this.TextAlign = HorizontalAlignment.Left;
      this.Text = "0.00";
    }

    protected override void OnClick(EventArgs e)
    {
      base.OnClick(e);
      this.Select(0, this.Text.Length);
    }

    protected override void OnEnter(EventArgs e)
    {
      base.OnEnter(e);
      this.Select(0, this.Text.Length);
    }

    protected override void OnLeave(EventArgs e)
    {
      base.OnLeave(e);
      if (string.IsNullOrEmpty(this.Text))
      {
        this.Text = "0.00";
      }
      else
      {
        if (string.IsNullOrEmpty(this.Text))
          return;
        this.Text = string.Format("{0:f}", (object) Convert.ToDouble(this.Text));
      }
    }

    protected override void OnTextChanged(EventArgs e)
    {
      base.OnTextChanged(e);
      if (string.IsNullOrEmpty(this.Text) || !(this.Text.Substring(0, 1) == "."))
        return;
      this.Text = "0.";
      this.SelectionStart = 2;
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData == (Keys.Control | Keys.C)) || (keyData == (Keys.Control | Keys.V)) || (keyData == (Keys.Control | Keys.X)))
        {

            return true;
        }


        return base.ProcessCmdKey(ref msg, keyData);
    }
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      base.OnKeyPress(e);
      NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
      string decimalSeparator = numberFormat.NumberDecimalSeparator;
      string numberGroupSeparator = numberFormat.NumberGroupSeparator;
      string negativeSign = numberFormat.NegativeSign;
      string str = e.KeyChar.ToString();
      if (char.IsDigit(e.KeyChar))
        return;
      if (str.Equals(decimalSeparator) || str.Equals(negativeSign))
      {
        if (this.Text.IndexOf('.') <= -1)
          return;
        e.Handled = true;
      }
      else
      {
        if (e.KeyChar == '\b' || this.allowSpace && e.KeyChar == ' ')
          return;
        e.Handled = true;
      }
    }

    public int IntValue
    {
      get
      {
        return int.Parse(this.Text);
      }
    }

    public Decimal DecimalValue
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

    //protected override void WndProc(ref Message m)
    //{
    //  base.WndProc(ref m);
    //  if (m.Msg != myDecimalTextBoxAlignLeft.WM_PAINT)
    //    return;
    //  ControlPaint.DrawBorder(Graphics.FromHwnd(this.Handle), new Rectangle(0, 0, this.Width, this.Height), this._borderColor, this._borderStyle);
    //}

    [Category("Appearance")]
    public Color BorderColor
    {
      get
      {
        return this._borderColor;
      }
      set
      {
        this._borderColor = value;
        this.Invalidate();
      }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0093 /*WM_UAHINITMENU*/ || m.Msg == 0x0117 /*WM_INITMENUPOPUP*/ || m.Msg == 0x0116 /*WM_INITMENU*/)
        {
            IntPtr menuHandle = m.Msg == 0x0093 ? Marshal.ReadIntPtr(m.LParam) : m.WParam;

            // MF_BYPOSITION and MF_GRAYED
            User32.EnableMenuItem(menuHandle, 4, 0x00000400 | 0x00000001);
        }
        ControlPaint.DrawBorder(Graphics.FromHwnd(this.Handle), new Rectangle(0, 0, this.Width, this.Height), this._borderColor, this._borderStyle);
        base.WndProc(ref m);
    }

  }


  public static class User32
  {
      [DllImport("user32.dll")]
      public static extern bool EnableMenuItem(IntPtr hMenu, uint uIDEnableItem, uint uEnable);
  }

