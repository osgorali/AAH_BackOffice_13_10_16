using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Drawing;
namespace AH.ModuleController.INVMS
{
    public partial class MyDateTime : MaskedTextBox 
    {
        private Color _borderColor = Color.Black;
        private ButtonBorderStyle _borderStyle = ButtonBorderStyle.Solid;
        private static int WM_PAINT = 0x000F;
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

        #region Component Designer generated code

        
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        

        private System.Windows.Forms.ErrorProvider errorProvider1;
    

        public MyDateTime()
        {
            InitializeComponent();
            this.Mask = "00/00/0000";
            
        }



        public MyDateTime(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
        #endregion
        protected override void OnEnter(EventArgs e)
        {
           
            base.OnEnter(e);
           // this.BackColor = Color.LightSkyBlue;
            SendKeys.Send("{END}");
            SendKeys.Send("{HOME}");

           
          
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            this.InsertKeyMode = InsertKeyMode.Overwrite;
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyData == Keys.Enter)
            {
                this.ProcessDialogKey(Keys.Tab);
                
            }
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            if (this.Text == @"  /  /")
            {
                errorProvider1.SetError(this, "");
                //this.Focus();
            }
            else
            {
               AutoYear(this.Text);
                Date_RegCheck();
            }

            this.BackColor = Color.White;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            errorProvider1.SetError(this, "");
           
            //RaiseKeyEvent(OnEnter);  
            //this.ProcessDialogKey(Keys.ProcessKey);
        }

        private void  Date_RegCheck()
        {
                      

            if (ValidDate(this.Text) == false)
            {
                errorProvider1.SetError(this, "Invalid Date");
                errorProvider1.BlinkStyle = ErrorBlinkStyle.AlwaysBlink;

                this.Focus();

            }

            else
            {
                
                errorProvider1.SetError(this, "");
            }
            
        
        }

        private void  AutoYear(string dt)
        {
            try
            {
                string[] ar = dt.Split('/');
                if (Convert.ToString(ar[2]).Length == 2)
                {
                    string yr = System.DateTime.Now.Year.ToString().Substring(0, 2); ;
                    string gdt = Convert.ToString(ar[0]) + @"/" + ar[1].ToString() + @"/" + yr + ar[2].ToString();
                    this.Text=gdt;
                }
                else if (Convert.ToString(ar[2]).Length == 0)
                {

                    string gdt = Convert.ToString(ar[0]) + @"/" + ar[1].ToString() + @"/" + DateTime.Now.Year.ToString();
                    this.Text = gdt;
                }
                
            }
            catch (Exception ex)
            {
                string a = ex.Message;
            }
        }

        private bool ValidDate(string dt)
        {
            System.DateTime result;
            if (System.DateTime.TryParseExact(dt, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture,
              System.Globalization.DateTimeStyles.AssumeUniversal, out result))
            {
                return true ;
            }
            else
            {
                
                return false;
            }

        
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

    }
}
