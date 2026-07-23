
using AH.ModuleController.AccountsMSSR;
using AH.ModuleController.UI.BILLING.Reports.Viewer;
//using AH.ModuleController.UI.DOC_ACCOUNTING.Reports.Viewer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.INVMS.Forms
{
    public partial class frmManualBillLatest_Latest : Form
    {
        List<LedgerRO> objldr;
        private int ColIndex = 0;
        public string HCN = string.Empty;
        public string IndentNo=string.Empty;
        public string _StoreID = string.Empty;
        public bool IsPrescription = false;
        private DataView dv = new DataView();
        public DataTable _row = new DataTable();

        public string type = string.Empty;
        public string Caption = "Ageing Report";
        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();

        public frmManualBillLatest_Latest()
        {
            InitializeComponent();
        }
        private void GetStoreType()
        {
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "372" } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));






         //   cboStoreType.ValueMember = "STR_TYPE_ID";
           // cboStoreType.DisplayMember = "WH_NAME";


           // cboStoreType.DataSource = new BindingSource(dt, null);

        }
        private void frmParientSearch_Latest_Load(object sender, EventArgs e)
        {
            IndentNo = string.Empty;
            fdt.Value = (DateTime.Now.AddDays(-7));
           // tdt.Value = DateTime.Now;
            this.Text = Caption;
            GetLedgerInformation("Ledger");
            Load_Admited_Patient();
          //  cboVoucherMode.Text = "--Select--";
            GetStoreType();
            
        }


        private void Load_Admited_Patient()
        {
            try { dg.DataSource = null; }
            catch { }
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "360" }});
            if (dt.Rows.Count == 0) { return; }
            dv = new DataView(dt);
            dg.DataSource = dv;
          //  DGLedger.DataSource = dv;
           // b.emp_id l_code, b.FIRST_NAME||' '|| b.MIDDLE_NAME|| ' '|| b.LAST_NAME l_name, b.emp_id codeallocation
            for (int i = 0; i < dt.Columns.Count; i++)
            {

                if (dg.Columns[i].Name.ToUpper() == "L_CODE") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Id"; dg.Columns[i].Width = 90; continue; }

                if (dg.Columns[i].Name.ToUpper() == "L_NAME") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Name"; dg.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (dg.Columns[i].Name.ToUpper() == "CODEALLOCATION") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Id"; dg.Columns[i].Visible = false; dg.Columns[i].Width = 90; continue; }
             // codeallocation
              
            }

          
        }


      
       



        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            ColIndex = e.ColumnIndex;
            lb.Text = dg.Columns[e.ColumnIndex].HeaderText.ToString();

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            new MyClass().Search_String_In_GridView(dg, dv, ColIndex, txt_search.Text, true);
        }

        private void dg_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            IndentNo = dg.Rows[e.RowIndex].Cells[0].EditedFormattedValue.ToString();
            this.Dispose();
        }

        private void dg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            ColIndex = e.ColumnIndex;
            lb.Text = dg.Columns[e.ColumnIndex].HeaderText.ToString();
        }

        private void btn_find_Click(object sender, EventArgs e)
        {
            int sel = 0;// cboVoucherMode.SelectedIndex;
            if (sel == 0)
            {
                if (txtCodeAllocation.Text.ToString() != "")
                {
                    frmReportViewer objfrm = new frmReportViewer();
                    objfrm.selector = ViewerSelector.AgeingReportVendorWise;
                    objfrm.vendor_id = txtCodeAllocation.Text.ToString();
                    objfrm.strFromDate = fdt.Text;
                   // objfrm.strToDate = tdt.Text;
                    objfrm.ShowDialog();
                }
                else
                {
                    frmReportViewer objfrm = new frmReportViewer();
                    objfrm.selector = ViewerSelector.AgeingReport;
                    objfrm.strFromDate = fdt.Text;
                   // objfrm.strToDate = tdt.Text;
                    objfrm.ShowDialog();
                }
            }
            else
            {
              
                    if (txtCodeAllocation.Text.ToString() != "")
                    {
                        frmReportViewer objfrm = new frmReportViewer();
                        objfrm.selector = ViewerSelector.AgeingPayModeVendWise;
                        objfrm.vendor_id = txtCodeAllocation.Text.ToString();
                        if (sel == 1)
                        {
                            objfrm.pay_mode = "1";
                        }
                        else if (sel == 2)
                        { objfrm.pay_mode = "2"; }
                        else if (sel == 3)
                        { objfrm.pay_mode = "3"; }
                        else if (sel == 4)
                        { objfrm.pay_mode = "4"; }
                        else if (sel == 5)
                        { objfrm.pay_mode = "5"; }
                        else if (sel == 6)
                        { objfrm.pay_mode = "6"; }
                        else if (sel == 7)
                        { objfrm.pay_mode = "7"; }
                        objfrm.strFromDate = fdt.Text;
                       // objfrm.strToDate = tdt.Text;
                        objfrm.ShowDialog();
                    }
                    else
                    {
                        frmReportViewer objfrm = new frmReportViewer();
                        objfrm.selector = ViewerSelector.AgeingPayModeReport;
                        if (sel == 1)
                        {
                            objfrm.pay_mode ="1";
                        }
                        else if (sel == 2)
                        { objfrm.pay_mode = "2"; }
                        else if (sel == 3)
                        { objfrm.pay_mode = "3"; }
                        else if (sel == 4)
                        { objfrm.pay_mode = "4"; }
                        else if (sel == 5)
                        { objfrm.pay_mode = "5"; }
                        else if (sel == 6)
                        { objfrm.pay_mode = "6"; }
                        else if (sel == 7)
                        { objfrm.pay_mode = "7"; }
                        objfrm.strFromDate = fdt.Text;
                       // objfrm.strToDate = tdt.Text;
                        objfrm.ShowDialog();
                    }
             
              
               
               
               
            }
           


           
           // frmReportViewer ofrmReportViewer = new frmReportViewer();
           // ofrmReportViewer.selector = ViewerSelector.AgeingReport;
           // //ofrmReportViewer.StoreType = cboParam4.SelectedValue.ToString();
           // ofrmReportViewer.StartDate = Convert.ToDateTime(fdt.Text);
           // ofrmReportViewer.EndDate = Convert.ToDateTime(tdt.Text);
           // ofrmReportViewer.doc_id = txtCodeAllocation.Text.ToString();
           // ofrmReportViewer.ReportTitle = "Doctor's Payment Details Report";
           //ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
           //ofrmReportViewer.ParamDateFrom = Convert.ToString(fdt.Text);
           //ofrmReportViewer.ParamDateTo = Convert.ToString(tdt.Text);
           // ofrmReportViewer.ViewReport();
   
        }

        private void dg_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void dg_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            
                if (dg.SelectedRows == null) { return; }
                if (e.Button == MouseButtons.Right)
                {

                    if (e.RowIndex == -1) { return; }

                    var pos = ((DataGridView)sender).GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
                    pos.X += e.X;
                    pos.Y += e.Y;
                    IndentNo = dg.CurrentRow.Cells[0].EditedFormattedValue.ToString();
                    m.Show((DataGridView)sender, pos);
                   

                }
            
        }

        private void changeBrandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IndentNo == string.Empty) { return; }
     
        }

        private void txtCodeAllocation_KeyDown(object sender, KeyEventArgs e)
        {
            DGLedger.Visible = true;
            txtLName.Text = "";
            txtLCode.Text = "";
            if (e.KeyCode == Keys.Up)
            {
                DGLedger.Focus();
            }
            if (e.KeyCode == Keys.Down)
            {
                DGLedger.Focus();
            }
        }

        private void txtCodeAllocation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtCodeAllocation.Text != "")
                {
                    DGLedger.Focus();
                }
                else
                {
                    DGLedger.Visible = false;
                   // dtStartDate.Focus();

                }
            }
        }

        private void txtCodeAllocation_KeyUp(object sender, KeyEventArgs e)
        {
            long result;
            int intCheck;
            if (long.TryParse(txtCodeAllocation.Text, out result))
            {
                intCheck = 0;
            }
            else
            {
                intCheck = 1;
            }

            SearchListView(objldr, intCheck, txtCodeAllocation.Text);
        }
        private void GetLedgerInformation(string strControl)
        {
            //cboLedgerName.ValueMember = "Key";
            //cboLedgerName.DisplayMember = "Value";
            //cboLedgerName.DataSource = new BindingSource(accmsc.GetLedgerInformation(strControl), null);

            //lstLedgerName.ValueMember = "key";
            //lstLedgerName.DisplayMember = "Value";
            //lstLedgerName.DataSource = new BindingSource(accmsc.GetLedgerInformation(strControl), null);


            DGLedger.Rows.Clear();
            objldr = accmsc.get_vendor_id(strControl).ToList();
            int i = objldr.Count();
            int j = 0;
            if (i > 0)
            {
                foreach (LedgerRO ldr in objldr)
                {
                    DGLedger.Rows.Add(1);
                    DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
                    DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
                    DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                    j = j + 1;
                }
                DGLedger.AllowUserToAddRows = false;
            }



        }
        private void SearchListView(IEnumerable<LedgerRO> tests, int intcheck, string searchString = "")
        {
            IEnumerable<LedgerRO> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.codeAllocation.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
            }

            DGLedger.Rows.Clear();
            try
            {
                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGLedger.Rows.Add(i);
                    foreach (LedgerRO ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
                        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
                        DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGLedger.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void DGLedger_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DGLedger_DoubleClick(object sender, EventArgs e)
        {
            if (DGLedger.SelectedRows.Count > 0)
            {
                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].Value.ToString() != "0")
                //{
                //txtLName.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                //txtLCode.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                //txtCodeAllocation.Text = DGLedger.Rows[i].Cells[2].Value.ToString();

                txtLCode.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                txtCodeAllocation.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();


                DGLedger.Visible = false;
                //GetBankInformation();
               // dtStartDate.Focus();

            }
        }

        private void DGLedger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());

                txtLCode.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                txtCodeAllocation.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();
                //dtStartDate.Focus();
                DGLedger.Visible = false;
            }
        }

        private void btnGrnWise_Click(object sender, EventArgs e)
        {
            //int sel = cboVoucherMode.SelectedIndex;
            //if (sel == 0)
            //{
            //    if (txtCodeAllocation.Text.ToString() != "")
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingReportVendorWiseGrn;
            //        objfrm.vendor_id = txtCodeAllocation.Text.ToString();
            //        objfrm.strFromDate = fdt.Text;
            //      //  objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
            //    else
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingReportGrn;
            //        objfrm.strFromDate = fdt.Text;
            //       // objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
            //}
            //else
            //{
            //    if (txtCodeAllocation.Text.ToString() != "")
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingPayModeGrnVendWise;
            //        objfrm.vendor_id = txtCodeAllocation.Text.ToString();
            //        if (sel == 1)
            //        {
            //            objfrm.pay_mode = "1";
            //        }
            //        else if (sel == 2)
            //        { objfrm.pay_mode = "2"; }
            //        else if (sel == 3)
            //        { objfrm.pay_mode = "3"; }
            //        else if (sel == 4)
            //        { objfrm.pay_mode = "4"; }
            //        else if (sel == 5)
            //        { objfrm.pay_mode = "5"; }
            //        else if (sel == 6)
            //        { objfrm.pay_mode = "6"; }
            //        else if (sel == 7)
            //        { objfrm.pay_mode = "7"; }
            //        else if (sel == 8)
            //        { objfrm.pay_mode = "8"; }
            //        objfrm.strFromDate = fdt.Text;
            //       // objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
            //    else
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingPayModeGrnReport;
            //        if (sel == 1)
            //        {
            //            objfrm.pay_mode = "1";
            //        }
            //        else if (sel == 2)
            //        { objfrm.pay_mode = "2"; }
            //        else if (sel == 3)
            //        { objfrm.pay_mode = "3"; }
            //        else if (sel == 4)
            //        { objfrm.pay_mode = "4"; }
            //        else if (sel == 5)
            //        { objfrm.pay_mode = "5"; }
            //        else if (sel == 6)
            //        { objfrm.pay_mode = "6"; }
            //        else if (sel == 7)
            //        { objfrm.pay_mode = "7"; }
            //        else if (sel == 8)
            //        { objfrm.pay_mode = "8"; }
            //        objfrm.strFromDate = fdt.Text;
            //       // objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
             
            //}
         
        }

        private void btnBillOrGrn_Click(object sender, EventArgs e)
        {

           

            if (txtBillNo.Text.ToString() != "")
            { 
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.AgeingBillWise;
                objfrm.bill_id = txtBillNo.Text.ToString();
               // objfrm.strFromDate = fdt.Text;
               // objfrm.strToDate = tdt.Text;
                objfrm.ShowDialog();
            }
            //if (txtGRNNo.Text.ToString() != "")
            //{
            //    frmReportViewer objfrm = new frmReportViewer();
            //    objfrm.selector = ViewerSelector.AgeingGrnWise;
            //    objfrm.grn_id = txtGRNNo.Text;
            //   // objfrm.strToDate = tdt.Text;
            //    objfrm.ShowDialog();
            //}
        }

        private void btn_store_wise_Click(object sender, EventArgs e)
        {
            //if (cboStoreType.SelectedValue.ToString() != "00")
            //{
            //    int sel = cboVoucherMode.SelectedIndex;
            //    if (sel == 0)
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingReportStoreWise;
            //        objfrm.vendor_id = cboStoreType.SelectedValue.ToString();
            //        objfrm.strFromDate = fdt.Text;
            //        objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
            //    else if(sel > 0)
            //    {
            //        frmReportViewer objfrm = new frmReportViewer();
            //        objfrm.selector = ViewerSelector.AgeingPayModeStoreWise;
            //        objfrm.vendor_id = cboStoreType.SelectedValue.ToString();
            //        if (sel == 1)
            //        {
            //            objfrm.pay_mode = "1";
            //        }
            //        else if (sel == 2)
            //        { objfrm.pay_mode = "2"; }
            //        else if (sel == 3)
            //        { objfrm.pay_mode = "3"; }
            //        else if (sel == 4)
            //        { objfrm.pay_mode = "4"; }
            //        else if (sel == 5)
            //        { objfrm.pay_mode = "5"; }
            //        else if (sel == 6)
            //        { objfrm.pay_mode = "6"; }
            //        else if (sel == 7)
            //        { objfrm.pay_mode = "7"; }
            //        //else if (sel == 8)
            //        //{ objfrm.pay_mode = "8"; }
            //        objfrm.strFromDate = fdt.Text;
            //        objfrm.strToDate = tdt.Text;
            //        objfrm.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Please select store! Try again.");
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Please select bill status! Try again.");
            //}
           
        }


       



       
    }

    
}
