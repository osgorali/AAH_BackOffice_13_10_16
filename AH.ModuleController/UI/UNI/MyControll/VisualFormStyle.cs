
using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.IO;
using System.Text;


   
    class VisualFormStyle
    {
               
        
        public void FillGradient(System.Windows.Forms.PictureBox sender, System.Windows.Forms.PaintEventArgs e, System.Drawing.Color StartColor, System.Drawing.Color EndColor, System.Drawing.Drawing2D.LinearGradientMode Mode)
        {
            System.Drawing.Graphics g = e.Graphics;
            g.Clear(sender.BackColor);
            Rectangle rect = new Rectangle(0, 0, sender.Width, sender.Height);
            LinearGradientBrush lBrush = new LinearGradientBrush(rect, StartColor, EndColor, Mode);
            g.FillRectangle(lBrush, rect);
        }
        public void FillGradient(System.Windows.Forms.PictureBox sender, System.Windows.Forms.PaintEventArgs e, System.Drawing.Color StartColor, System.Drawing.Color EndColor)
        {
            System.Drawing.Graphics g = e.Graphics;
            g.Clear(sender.BackColor);
            Rectangle rect = new Rectangle(0, 0, sender.Width, sender.Height);
            LinearGradientBrush lBrush = new LinearGradientBrush(rect, StartColor, EndColor, LinearGradientMode.ForwardDiagonal);
            g.FillRectangle(lBrush, rect);
        }
        public void FillGradientForm(System.Windows.Forms.Form Frm, System.Drawing.Color StartColor, System.Drawing.Color EndColor, System.Drawing.Drawing2D.LinearGradientMode Mode)
        {
            System.Drawing.Graphics G;
            G = Frm.CreateGraphics();
            G.Clear(Frm.BackColor);
            GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, Frm.Width, Frm.Height));
            LinearGradientBrush lBrush = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(0, 0, Frm.Width, Frm.Height), StartColor, EndColor, Mode);
            G.FillPath(lBrush, path);
        }
        public void FillGradient(System.Windows.Forms.PictureBox Frm, System.Drawing.Color StartColor, System.Drawing.Color EndColor, System.Drawing.Drawing2D.LinearGradientMode Mode)
        {
            System.Drawing.Graphics G;
            G = Frm.CreateGraphics();
            G.Clear(Frm.BackColor);
            GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, Frm.Width, Frm.Height));
            LinearGradientBrush lBrush = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(0, 0, Frm.Width, Frm.Height), StartColor, EndColor, Mode);
            G.FillPath(lBrush, path);
        }
        public void TextGradient(System.Windows.Forms.PictureBox Frm, string Text, int Size)
        {
            System.Drawing.Graphics G;
            G = Frm.CreateGraphics();
            G.Clear(Frm.BackColor);
            G.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            Font largeFont = new Font("Comic Sans MS", Size, FontStyle.Bold, GraphicsUnit.Point);
            PointF gradientStart = new PointF(0, 0);
            String txt = Text;
            SizeF txtSize = new SizeF();
            txtSize = G.MeasureString(txt, largeFont);
            PointF gradientEnd = new PointF();
            gradientEnd.X = 500; //txtSize.Width;
            gradientEnd.Y = txtSize.Height;
            LinearGradientBrush grBrush = new LinearGradientBrush(gradientStart, gradientEnd, Color.Yellow, Color.Blue);
            G.DrawString(txt, largeFont, grBrush, 20, 20);
        }

        public void FormShow(UUL.ControlFrame.Controls.TabControl BaseControl, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {               
                
                UUL.ControlFrame.Controls.TabPage Page;
                Boolean pagefound = false;
                int totpage = BaseControl.TabPages.Count;
                bool IsReport = false;
                
                BaseControl.ShowClose = true;
                
                for (int i = 0; i < totpage; i++)
                {
                    if (BaseControl.TabPages[i].Title == DisplayedForm.Text)
                    {
                        if (IsReport)
                        {
                            BaseControl.TabPages.RemoveAt(i);
                            Page = new UUL.ControlFrame.Controls.TabPage(DisplayedForm.Text, DisplayedForm, DisplayedForm.Icon);
                            BaseControl.TabPages.Insert(i, Page);
                        }
                        BaseControl.TabPages[i].Selected = true;
                        pagefound = true;
                    }

                }
                if (!pagefound)
                {
                    Page = new UUL.ControlFrame.Controls.TabPage(DisplayedForm.Text, DisplayedForm, DisplayedForm.Icon);
                    Page.Selected = true;
                    BaseControl.TabPages.Add(Page);
                }

                //}
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);

            }
        }

        public void FormShow(System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.ShowDialog();
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }

        }
        public void FormShow(System.Windows.Forms.Form MdiForm, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.MdiParent = MdiForm;
                DisplayedForm.Show();
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }

        }

        public void CloseForm(UUL.ControlFrame.Controls.TabControl BaseControl, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                
                DisplayedForm.Close();
                BaseControl.TabPages.Remove(BaseControl.SelectedTab);
                if (BaseControl.TabPages.Count > 0)
                {
                    BaseControl.ShowClose = true;
                }
                else {
                    BaseControl.ShowClose = false;
                }
            }
 
            catch 
            {
                try
                {
                    BaseControl.TabPages.Clear();
                }
                catch {  }
            }
        }
        public void CloseForm(System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.Close();

            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }
        }

        #region default seting properties
        private string[] SetingsRead = new string[20];
        private Color _startcolor = Color.FromArgb(90, 152, 226);
        private Color _endcolor = Color.FromArgb(230, 242, 250);
        private Color _mainbackcolor = Color.FromArgb(230, 242, 250);
        private System.Drawing.Drawing2D.LinearGradientMode _formgradientmode = LinearGradientMode.BackwardDiagonal;
        public Color StartColor
        {
            get
            {
                ReadSttings();
                return Color.FromArgb(Convert.ToInt16(SetingsRead[3]), Convert.ToInt16(SetingsRead[4]), Convert.ToInt16(SetingsRead[5]));
                //return _mainbackcolor; 
            }
            //set { _startcolor = value; }
        }
        public Color EndColor
        {
            get
            {
                ReadSttings();
                return Color.FromArgb(Convert.ToInt16(SetingsRead[6]), Convert.ToInt16(SetingsRead[7]), Convert.ToInt16(SetingsRead[8]));
                //return _mainbackcolor; 
            }
            //set { _endcolor = value; }
        }
        public Color MainBackColor
        {
            get
            {
                ReadSttings();
                return Color.FromArgb(Convert.ToInt16(SetingsRead[0]), Convert.ToInt16(SetingsRead[1]), Convert.ToInt16(SetingsRead[2]));
                //return _mainbackcolor; 
            }
            //set { _mainbackcolor = value; }
        }
        public System.Drawing.Drawing2D.LinearGradientMode FormGradientMode
        {
            get
            {
                return _formgradientmode;
            }
            set
            {
                _formgradientmode = value;
            }
        }
        private string ReadSttings()
        {
            try
            {
                // Create an instance of StreamReader to read from a file.
                // The using statement also closes the StreamReader.
                string AppPath = Application.StartupPath + "\\Settings.cof";
                using (StreamReader sr = new StreamReader(AppPath))
                {
                    String line;
                    int i = 0;
                    // Read and display lines from the file until the end of 
                    // the file is reached.
                    while ((line = sr.ReadLine()) != null)
                    {
                        SetingsRead[i++] = line;
                    }
                    return "(local)";
                }
            }
            catch (Exception e)
            {
                // Let the user know what went wrong.
                MessageBox.Show(e.Message);
                return "The file could not be read:";
            }
        }
        private string WriteSttings(string[] SetingsWrite)
        {
            try
            {
                // Create an instance of StreamReader to read from a file.
                // The using statement also closes the StreamReader.
                string AppPath = Application.StartupPath + "\\Settings.cof";
                using (StreamWriter sr = new StreamWriter(AppPath))
                {

                    //int i = 0;
                    // Read and display lines from the file until the end of 
                    // the file is reached.
                    for (int x = 0; x < 3; x++)
                    {
                        sr.WriteLine(SetingsWrite[x]);
                    }

                    return "";
                }
            }
            catch (Exception e)
            {
                // Let the user know what went wrong.
                MessageBox.Show(e.Message);
                return "The file could not be read:";
            }
        }


    }
        #endregion
    //-----------------------
    // Editing by boishakh_cse@yahoo.com date at 02102011

    public class DisplayObject
    {
        #region ******** Declaration ********

        public static System.Drawing.Color FormBackColor = System.Drawing.Color.FromArgb(234, 232, 231);
        #endregion

        public DisplayObject()
        {

        }

        public void ShowForm(System.Windows.Forms.Form DisplayForm, System.Windows.Forms.Form ContainerForm, FormType DisplayFormType)
        {
            try
            {
                if (DisplayFormType == FormType.Setup)
                {
                    DisplayForm.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                    DisplayForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
                    DisplayForm.MinimizeBox = false;
                    DisplayForm.MaximizeBox = false;
                    DisplayForm.ShowInTaskbar = false;
                    DisplayForm.ShowDialog();
                }

            }
            catch (Exception errorException)
            {
                throw errorException;
            }
        }
        public void FormShow(UUL.ControlFrame.Controls.TabControl BaseControl, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                UUL.ControlFrame.Controls.TabPage Page;
                Boolean pagefound = false;
                int totpage = BaseControl.TabPages.Count;
                if (DisplayedForm.IsMdiContainer)
                {
                    DisplayedForm.IsMdiContainer = false;
                }

                if (totpage == 0)
                {
                    Page = new UUL.ControlFrame.Controls.TabPage(DisplayedForm.Text, DisplayedForm, DisplayedForm.Icon);
                    Page.Selected = true;
                    BaseControl.TabPages.Add(Page);
                }
                else
                {
                    for (int i = 0; i < totpage; i++)
                    {
                        if (BaseControl.TabPages[i].Title == DisplayedForm.Text)
                        {
                            BaseControl.TabPages[i].Selected = true;
                            pagefound = true;
                        }

                    }
                    if (!pagefound)
                    {
                        Page = new UUL.ControlFrame.Controls.TabPage(DisplayedForm.Text, DisplayedForm, DisplayedForm.Icon);
                        Page.Selected = true;
                        BaseControl.TabPages.Add(Page);
                    }

                }
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);

            }
        }
        public void FormShow(System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.ShowDialog();
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }

        }
        public void FormShow(System.Windows.Forms.Form DisplayForm, FormType DisplayFormType)
        {
            try
            {
                if (DisplayFormType == FormType.Setup)
                {
                    DisplayForm.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                    DisplayForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
                    DisplayForm.MinimizeBox = false;
                    DisplayForm.MaximizeBox = false;
                    DisplayForm.ShowInTaskbar = false;
                    DisplayForm.ShowDialog();
                }
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }

        }
        public void FormShow(System.Windows.Forms.Form MdiForm, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.MdiParent = MdiForm;
                DisplayedForm.Show();
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }

        }
        public void CloseForm(UUL.ControlFrame.Controls.TabControl BaseControl, System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.Close();
                BaseControl.TabPages.Remove(BaseControl.SelectedTab);
            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }
        }
        public void CloseForm(System.Windows.Forms.Form DisplayedForm)
        {
            try
            {
                DisplayedForm.Close();

            }
            catch (Exception Err)
            {
                throw new Exception(Err.Message);
            }
        }

        public void FormShow(Form displayForm, FormType DisplayFormType, object checkModuleSecurity)
        {
            try
            {
                if ((DisplayFormType == FormType.Setup) || (DisplayFormType == FormType.Setup))
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                    displayForm.BackColor = FormBackColor;
                }
                else if (DisplayFormType == FormType.Transection)
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                }


            }
            catch (Exception exception)
            {
                throw exception;
            }
        }
        public void FormShow(Form displayForm, FormType DisplayFormType, string checkModuleSecurity)
        {
            try
            {
                if ((DisplayFormType == FormType.Setup) || (DisplayFormType == FormType.Setup))
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                    displayForm.BackColor = FormBackColor;
                }
                else if (DisplayFormType == FormType.Transection)
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                }

                if (checkModuleSecurity.Trim() != "")
                {
                    //  this.securityInformation.setFormWisePermission(checkModuleSecurity, displayForm, displayForm.Text);

                }
                //  displayForm.ShowDialog();

            }
            catch (Exception exception)
            {
                throw exception;
            }
        }
        public void FormShowTabcontrol(Form displayForm, FormType DisplayFormType, string checkModuleSecurity)
        {
            try
            {
                if ((DisplayFormType == FormType.Setup) || (DisplayFormType == FormType.Setup))
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                    displayForm.BackColor = FormBackColor;
                }
                else if (DisplayFormType == FormType.Transection)
                {
                    displayForm.StartPosition = FormStartPosition.CenterScreen;
                    displayForm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    displayForm.ShowInTaskbar = false;
                    displayForm.MaximizeBox = false;
                    displayForm.MinimizeBox = false;
                }
                if (checkModuleSecurity.Trim() != "")
                {
                    // this.securityInformation.setFormWisePermission(checkModuleSecurity, displayForm, displayForm.Text);
                }

                //  displayForm.ShowDialog();
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }

    }

    public enum FormType
    {
        Setup,
        Transection,
        Option,
        SystemForm,
    }




