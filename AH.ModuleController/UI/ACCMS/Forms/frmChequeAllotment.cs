using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AH.ModuleController.UI.ACCMS.Reports.Viewer;
using AH.DUtility;
using System.Collections;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Net;
using AH.ModuleController.UI.ACCMS.MyClass;
using AH.ModuleController.AccountsMSSR;
using System.Text.RegularExpressions;
using Newtonsoft.Json;


namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmChequeAllotment : Form
    {
        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();
        public frmChequeAllotment()
        {
            InitializeComponent();

            txtAmount.KeyPress += new KeyPressEventHandler(txtAmount_KeyPress);

         
        }

      //  public delegate void AddAllClick(List<ChequePrint> items, object sender, EventArgs e);
     //   public AddAllClick onAddAllButtonClicked;

        public string strSelection { get; set; }
        List<LedgerRO> objldr;
        int search_col_index = 0;
        DataTable dt_emp = new DataTable();

        List<ChequePrint> objCheq;

        int cur_coll_index = 0;
        DataView _dv = new DataView();

        DataView _dv_serach = new DataView();


        public void Search_In_GridViewSelf(DataGridView DGLedger, DataView _dv_serach, int SrcColIndex, string SearchString, bool IsLikeSearch)
        {
            try
            {

                DataView dv1 = new DataView(_dv_serach.Table);
                if (IsLikeSearch)
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '%" + SearchString + "%'";
                }
                else
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '" + SearchString + "%'";
                }
                DGLedger.DataSource = dv1;
                if (DGLedger.Rows.Count == 0) 
                { 
                    DGLedger.CurrentCell = null; 
                }
                else 
                {
                    DGLedger.CurrentCell = DGLedger.Rows[0].Cells[SrcColIndex]; 
                }
            }
            catch { }
        }

        private void GetLedgerInformation(string strControl)
        {
           
            DGLedger.Rows.Clear();

          var ldgr= accmsc.GetLedgerInformationGridByGroupCodeLL(strControl).ToList();// objldr = accmsc.GetLedgerInformationGridByGroupCodeLL(strControl).ToList();

          string json = Newtonsoft.Json.JsonConvert.SerializeObject(ldgr);
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(json);


            //int i = objldr.Count();
            //int j = 0;
            //if (i > 0)
            //{
            //    foreach (LedgerRO ldr in objldr)
            //    {
            //        DGLedger.Rows.Add(1);
            //        DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
            //        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
            //        DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
            //        j = j + 1;
            //    }
            //    DGLedger.AllowUserToAddRows = false;
            //}


       //  DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new PHRMSSR.PHRMSWSClient().Get_Available_Drug_List(cboSubstore.SelectedValue.ToString()));

          //  DataTable dt = new DataTable();
           
           // dt.Load(objldr.;


            _dv_serach = new DataView(dt);
            Load_GridLdg(_dv_serach);




        }

        private void Load_GridLdg(DataView _dv_serach)
        {
            try { DGLedger.Rows.Clear(); DGLedger.Columns.Clear(); }
            catch { }
            //int i = 0;

            DGLedger.DataSource = _dv_serach;

            for (int i = 0; i < DGLedger.Columns.Count; i++)
            {

                if (DGLedger.Columns[i].Name.ToUpper() == "codeAllocation") { DGLedger.Columns[i].Visible = true; DGLedger.Columns[i].HeaderText = "codeAllocation"; DGLedger.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (DGLedger.Columns[i].Name.ToUpper() == "strLedgerCode") { DGLedger.Columns[i].Visible = true; DGLedger.Columns[i].HeaderText = "strLedgerCode"; DGLedger.Columns[i].Width = 180; continue; }
                if (DGLedger.Columns[i].Name.ToUpper() == "strLedgerName") { DGLedger.Columns[i].Visible = true; DGLedger.Columns[i].HeaderText = "strLedgerName"; DGLedger.Columns[i].Width = 60; continue; }

           

            }
        }

      
      


            
    

        

        private void GetChequeInformation(string strControl)
        {

            DGCheque.Rows.Clear();
            objCheq = accmsc.GetChequeInformation(strControl).ToList();
            int i = objCheq.Count();
            int j = 0;
            if (i > 0)
            {
                foreach (ChequePrint Cqdr in objCheq)
                {
                    DGCheque.Rows.Add(1);
                    DGCheque.Rows[j].Cells[0].Value = Cqdr.Bank_Name;
                   // DGCheque.Rows[j].Cells[1].Value = Cqdr.ACC_NO;
                    DGCheque.Rows[j].Cells[1].Value = Cqdr.Cheque_No;
                    j = j + 1;
                }
                DGCheque.AllowUserToAddRows = false;
            }



        }

        private void txtLName_KeyDown(object sender, KeyEventArgs e)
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

        //private void txtLName_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == (char)Keys.Return)
        //    {
        //        if (txtLCodeAllocation.Text != "")
        //        {
        //            DGLedger.Focus();
        //        }
        //        else
        //        {
        //            DGLedger.Visible = false;
        //           // dtStartDate.Focus();

        //        }
        //    }
        //}

        //private void txtLName_KeyUp(object sender, KeyEventArgs e)
        //{

         

        //    long result;
        //    int intCheck;
        //    if (long.TryParse(txtLCodeAllocation.Text, out result))
        //    {
        //        intCheck = 0;
        //    }
        //    else
        //    {
        //        intCheck = 1;
        //    }

        //    SearchListView(objldr, intCheck, txtLCodeAllocation.Text);
        //}

        //private void DGLedger_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    try
        //    {
        //        if (e.KeyChar == (char)Keys.Return)
        //        {
        //            int i = Convert.ToInt32(DGLedger.CurrentRow.Index.ToString());

        //            txtLCode.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
        //            txtLcodeAllocationAssignValue.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
        //            txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();
        //            //   dtStartDate.Focus();
        //              DGLedger.Visible = false;
        //        }

        //    }
        //    catch (Exception ex)
        //    { 
            
        //    }

          
        //}

        //private void SearchListView(IEnumerable<LedgerRO> tests, int intcheck, string searchString = "")
        //{
        //    IEnumerable<LedgerRO> query ;
        //    if (!(searchString.Length > 0))
        //    {
        //        query = tests;
        //    }
        //    else
        //    {
               
        //            if (intcheck == 1)
        //            {
        //                //try
        //                //{
        //                    query = (from test in tests
        //                             where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
        //                             select test);
        //                //}
        //                //catch { }
        //            }
        //            else
        //            {
        //                //try
        //                //{
        //                    query = (from test in tests
        //                             where test.codeAllocation.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
        //                             select test);
        //                //}
        //                //catch { }
        //            }
                
        //    }

        //    DGLedger.Rows.Clear();
        //    try
        //    {
        //        int i = query.Count();
        //        int j = 0;
        //        if (i > 0)
        //        {
        //            DGLedger.Rows.Add(i);
        //            foreach (LedgerRO ldr in query)
        //            {
        //                //lstLedger.Items.Add(ldr.strLedgerName);
        //                DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
        //                DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
        //                DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
        //                j = j + 1;
        //            }
        //            DGLedger.AllowUserToAddRows = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}

        private void frmChequeAllotment_Load(object sender, EventArgs e)
        {

          
            //GetLedgerInformation("Ledger");

            //GetChequeInformation("CheqNo");

            //LoadGridView();
          //  dg.ReadOnly = true;

            GetLedgerInformation("Ledger");

            GetChequeInformation("CheqNo");

            LoadGridView();

        }


        private void LoadGridView()
        {

            var Print = "";


            Cursor.Current = Cursors.Default;


            //========================================= ALIM

            Cursor.Current = Cursors.WaitCursor;


            //if (Chk_not_Printed.Checked)
            //{
            //    Print = "0";
            //}

            //if (chk_Printed.Checked)
            //{
            //    Print = "1";
            //}




            dt_emp = new MyClass.MyClass().GetTable(new Dictionary<string, string> { { "tag", "7" }, { "p_Print", Print } });


            _dv = new DataView(dt_emp);

            load_grid(dt_emp);




            Cursor.Current = Cursors.Default;

        }


        //private void load_grid(DataTable dt)
        //{
        //    try { dg.Rows.Clear(); }
        //    catch { }

        //    dg.AllowUserToAddRows = false;

        //    int i = 0;
        //    foreach (DataRow r in dt.Rows)
        //    {
        //        dg.Rows.Add(1);

        //        dg.Rows[i].Cells["SL"].Value = r["SL"];
        //        dg.Rows[i].Cells["LEDGERNO"].Value = r["LEDGERNO"];
        //        dg.Rows[i].Cells["PARTY_NAME"].Value = r["PARTY_NAME"]; //== DBNull.Value ? "" : Convert.ToDateTime(r["ChDate"]).ToString("dd/MM/yyyy").ToString();
        //        dg.Rows[i].Cells["CHEQ_NO"].Value = r["CHEQ_NO"];
        //        dg.Rows[i].Cells["CHEQ_DATE"].Value = r["CHEQ_DATE"] == DBNull.Value ? "" : Convert.ToDateTime(r["CHEQ_DATE"]).ToString("dd/MM/yyyy").ToString();          
        //        dg.Rows[i].Cells["CHEQ_AMOUNT"].Value = r["CHEQ_AMOUNT"];
        //        dg.Rows[i].Cells["SIGNBY"].Value = r["SIGNBY"];
        //        dg.Rows[i].Cells["ALLOTMENTBY"].Value = r["ALLOTMENTBY"];
        //        dg.Rows[i].Cells["VALIDTILL"].Value = r["VALIDTILL"] == DBNull.Value ? "" : Convert.ToDateTime(r["VALIDTILL"]).ToString("dd/MM/yyyy").ToString();
        //        dg.Rows[i].Cells["REMARKS"].Value = r["REMARKS"];
        //        dg.Rows[i].Cells["PAYMENTTYPE"].Value = r["PAYMENTTYPE"];
        //        dg.Rows[i].Cells["entry_Date"].Value = r["entry_Date"] == DBNull.Value ? "" : Convert.ToDateTime(r["entry_Date"]).ToString("dd/MM/yyyy").ToString();
        //        dg.Rows[i].Cells["trnsNo"].Value = r["trnsNo"];
        //        dg.Rows[i].Cells["Tns_Type"].Value = r["Tns_Type"];
        //        dg.Rows[i].Cells["trns_Date"].Value = r["trns_Date"] == DBNull.Value ? "" : Convert.ToDateTime(r["trns_Date"]).ToString("dd/MM/yyyy").ToString();

        //        dg.Rows[i].Cells["Bank_Name_Ch"].Value = r["BANK_NAME"];
        //        dg.Rows[i].Cells["Note"].Value = r["Note"];
        //        dg.Rows[i].Cells["Print"].Value = "Print";
        //        dg.Rows[i].Cells["Print"].Value = "Print";
        //        dg.Rows[i].Cells["AddNote"].Value = "AddNote";
        //        dg.Rows[i].Cells["AddNote"].Value = "AddNote";
        //      //  dg.Rows[i].Cells["Check"].Value = "Check";



        //        i++;
        //    }
        //    // getTotalAmount();
        //}

        private void load_grid(DataTable dt)
        {
            dg.SuspendLayout();
           // dg.BeginUpdate();

            try
            {
                dg.Rows.Clear();
                dg.AllowUserToAddRows = false;

                // More efficient way to add rows
                int rowCount = dt.Rows.Count;
                dg.Rows.Add(rowCount); // Add all rows at once

                for (int i = 0; i < rowCount; i++)
                {
                    DataRow r = dt.Rows[i];
                    DataGridViewRow row = dg.Rows[i]; // Get the row directly

                    row.Cells["SL"].Value = r["SL"];
                    row.Cells["LEDGERNO"].Value = r["LEDGERNO"];
                    row.Cells["PARTY_NAME"].Value = r["PARTY_NAME"];
                    row.Cells["CHEQ_NO"].Value = r["CHEQ_NO"];
                    row.Cells["CHEQ_DATE"].Value = r["CHEQ_DATE"] == DBNull.Value ? "" : Convert.ToDateTime(r["CHEQ_DATE"]).ToString("dd/MM/yyyy");
                    row.Cells["CHEQ_AMOUNT"].Value = r["CHEQ_AMOUNT"];
                    row.Cells["SIGNBY"].Value = r["SIGNBY"];
                    row.Cells["ALLOTMENTBY"].Value = r["ALLOTMENTBY"];
                    row.Cells["VALIDTILL"].Value = r["VALIDTILL"] == DBNull.Value ? "" : Convert.ToDateTime(r["VALIDTILL"]).ToString("dd/MM/yyyy");
                    row.Cells["REMARKS"].Value = r["REMARKS"];
                    row.Cells["PAYMENTTYPE"].Value = r["PAYMENTTYPE"];
                    row.Cells["entry_Date"].Value = r["entry_Date"] == DBNull.Value ? "" : Convert.ToDateTime(r["entry_Date"]).ToString("dd/MM/yyyy");
                    row.Cells["trnsNo"].Value = r["trnsNo"];
                    row.Cells["Tns_Type"].Value = r["Tns_Type"];
                    row.Cells["trns_Date"].Value = r["trns_Date"] == DBNull.Value ? "" : Convert.ToDateTime(r["trns_Date"]).ToString("dd/MM/yyyy");
                    row.Cells["Bank_Name_Ch"].Value = r["BANK_NAME"];
                    row.Cells["Note"].Value = r["Note"];
                    row.Cells["Print"].Value = "Print";
                    row.Cells["AddNote"].Value = "AddNote";
                }
            }
            finally
            {
                //dg.EndUpdate();
                dg.ResumeLayout(false);
            }

            // getTotalAmount();
        }
       
        private void DGLedger_DoubleClick(object sender, EventArgs e)
        {
            int i = -1;
            if (DGLedger.SelectedRows.Count > 0)
            {
                 i = Convert.ToInt32(DGLedger.CurrentRow.Index.ToString());
                 int colIndex = DGLedger.ColumnCount;
              
               
               DGLedger.Visible = false;
              
                
     
              //  DataGridViewRow row = (DataGridViewRow)DGLedger.SelectedRows[0];

              
                    DataGridViewRow row = (DataGridViewRow)DGLedger.Rows[i];

                    txtLcodeAllocationAssignValue.Text = row.Cells[0].Value.ToString();
                    txtLCode.Text = row.Cells[1].Value.ToString();
                    txtLName.Text = row.Cells[2].Value.ToString();
                    txtLCodeAllocation.Text = "";



                    //i = Convert.ToInt32(DGCheque.CurrentRow.Index.ToString());
                    //int colIndex = DGCheque.ColumnCount;
                    //DGCheque.Visible = false;
                    //DataGridViewRow row = (DataGridViewRow)DGCheque.Rows[i];

                    //txtCheq_No.Text = row.Cells[1].Value.ToString();
                    //txtCheq_No_Code.Text = "";

                 
                
            }



        }

        //private void txtCodeAllocation_TextChanged(object sender, EventArgs e)
        //{
        //    //long result;
        //    //int intCheck;
        //    //if (long.TryParse(txtCodeAllocation.Text, out result))
        //    //{
        //    //    intCheck = 0;
        //    //}
        //    //else
        //    //{
        //    //    intCheck = 1;
        //    //}

        //    //SearchListView(objldr, intCheck, txtCodeAllocation.Text);
        //}

        private void txtCheq_No_KeyDown(object sender, KeyEventArgs e)
        {
            DGCheque.Visible = true;
           
           // txtCheq_No_Code.Text = "";
            if (e.KeyCode == Keys.Up)
            {
                DGCheque.Focus();
            }
            if (e.KeyCode == Keys.Down)
            {
                DGCheque.Focus();
            }

        }

        private void txtCheq_No_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtCheq_No_Code.Text != "")
                {
                    DGCheque.Focus();
                }
                else
                {
                    DGCheque.Visible = false;
                    //dtStartDate.Focus();

                }
            }
        }

        private void txtCheq_No_KeyUp(object sender, KeyEventArgs e)
        {
            long re;
            int intC;
            if (long.TryParse(txtCheq_No_Code.Text, out re))
            {
                intC = 0;
            }
            else
            {
                intC = 1;
            }

            SearchListViewCheque(objCheq, intC, txtCheq_No_Code.Text);
        }

        private void txtCheq_No_TextChanged(object sender, EventArgs e)
        {
            long res;
            int intC;
            if (long.TryParse(txtCheq_No_Code.Text, out res))
            {
                intC = 0;
            }
            else
            {
                intC = 1;
            }

            SearchListViewCheque(objCheq, intC, txtCheq_No_Code.Text);
        }

        private void DGCheque_DoubleClick(object sender, EventArgs e)
        {
            int i = -1;
            if (DGCheque.SelectedRows.Count > 0)
            {
                i = Convert.ToInt32(DGCheque.CurrentRow.Index.ToString());
                int colIndex = DGCheque.ColumnCount;
                DGCheque.Visible = false;
                DataGridViewRow row = (DataGridViewRow)DGCheque.Rows[i];
             
                txtCheq_No.Text = row.Cells[1].Value.ToString();
                txtCheq_No_Code.Text = "";


            }
        }

        private void DGCheque_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                int i = Convert.ToInt32(DGCheque.CurrentRow.Index.ToString());

                txtCheq_No.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
              //  txtCodeAllocation.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
               // txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();
              
                DGCheque.Visible = false;
                txtCheq_No_Code.Text = "";
            }

        }


        private void SearchListViewCheque(IEnumerable<ChequePrint> tests, int intC, string searchString = "")
        {
            IEnumerable<ChequePrint> qu;
            if (!(searchString.Length > 0))
            {
                qu = tests;
            }
            else
            {

                if (intC == 1)
                {
                    //try
                    //{
                    qu = (from test in tests
                             where test.Cheque_No.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                    //}
                    //catch { }
                }
                else
                {
                    //try
                    //{
                    qu = (from test in tests
                             where test.Cheque_No.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                    //}
                    //catch { }
                }

            }

            DGCheque.Rows.Clear();
            try
            {
                int i = qu.Count();
                int j = 0;
                if (i > 0)
                {
                    DGCheque.Rows.Add(i);
                    foreach (ChequePrint ldr in qu)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DGCheque.Rows[j].Cells[0].Value = ldr.Bank_Name;
                        DGCheque.Rows[j].Cells[1].Value = ldr.Cheque_No;
                     //   DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGCheque.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            Cursor.Current = Cursors.Default;


            //========================================= ALIM

            Cursor.Current = Cursors.WaitCursor;

            if (ValidateFields() == false)
            {
                return;
            }

            try
            {
            var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (strResponse == DialogResult.Yes)
            {

                string LCode = "";
                string Lname = "";
                string ChqNo = "";
                string Amount = "";
                string Chqdate = "";
                string ValidDate = "";
                string Remarks = "";
                string Payment_Type = "";

                if (Ck_chq_ACC_Pay.Checked)
                {
                    Payment_Type = "A/C Pay Cheque";
                }
                if (Ck_Chq_Cash.Checked)
                {
                    Payment_Type = "Cash Cheque";
                }

                LCode = txtLcodeAllocationAssignValue.Text.ToString().Trim();
                Lname = txtLName.Text.ToString().Trim();
                ChqNo = txtCheq_No.Text.ToString().Trim();
                Amount = txtAmount.Text.ToString().Trim();
                Chqdate = txtCheqdate.Text.ToString().Trim();
                ValidDate = txtValidtill.Text.ToString().Trim();
                Remarks = txtRemarks.Text.ToString().Trim();


                EntryParameter ep = new EntryParameter();
                ep.EntryBy = Utility.UserId;
                ep.CompanyID = Utility.CompanyID;
                ep.LocationID = Utility.LocationID;
                ep.MachineID = Utility.MachineID;



                short i = accmsc.SaveChequeAllotment(LCode, Lname, ChqNo, Amount, Chqdate, ValidDate, Remarks, Payment_Type, ep.EntryBy, ep.CompanyID, ep.LocationID, ep.MachineID);
                if (i == 0)
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (i > 0)
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //txtFromCheq.Text = "";
                    //txtToCheq.Text = "";
                    //txtFromCheq.Focus();
                    //txtToCheq.Focus();
                    //LoadGridView();



                    txtCheq_No.Text = "";
                    txtCheq_No_Code.Text = "";
                    txtAmount.Text = "";
                    //txtCodeAllocation.Text = "";
                    txtLName.Text = "";
                    txtLCode.Text = "";
                    txtRemarks.Text = "";

                    //txtCodeAllocation.Focus();
                    //txtLName.Focus();
                    //txtCheq_No.Focus();
                    //txtAmount.Focus();
                    //txtCheqdate.Focus();
                    //txtValidtill.Focus();
                    //txtRemarks.Focus();

                    txtLcodeAllocationAssignValue.Text = "";
                  
                 //   LoadGridView();
                //    GetChequeInformation("CheqNo");
                  //  GetLedgerInformation("Ledger");

                }
            }
             }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Cursor.Current = Cursors.Default;
        }


        private bool ValidateFields()
        {
            List<string> vf = new List<string>() { "txtFromCheq", "txtToCheq" };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return false;
            }

            if (txtLName.Text == "")
            {
                MessageBox.Show(Utility.getFMS(txtLName.Name), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLName.Focus();
                return false;
            }
          

            if (txtCheqdate.Text == "")
            {
                MessageBox.Show(Utility.getFMS(txtCheqdate.Name), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCheqdate.Focus();
                return false;
            }

            if (txtCheq_No.Text == "")
            {
                MessageBox.Show(Utility.getFMS(txtCheq_No.Name), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCheq_No.Focus();
                return false;
            }

            if (txtAmount.Text == "")
            {
                MessageBox.Show(Utility.getFMS(txtAmount.Name), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLName.Focus();
                return false;
            }
            if (txtValidtill.Text == "")
            {
                MessageBox.Show(Utility.getFMS(txtValidtill.Name), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValidtill.Focus();
                return false;
            }

            return true;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Hide();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtCheq_No.Text = "";
            txtCheq_No_Code.Text = "";
            txtAmount.Text = "";
          //  txtCodeAllocation.Text = "";
            txtLName.Text = "";
            txtLCode.Text = "";
          //  GetLedgerInformation("Ledger");
            GetChequeInformation("CheqNo");
            LoadGridView();
        }

        private void Ck_chq_ACC_Pay_CheckedChanged(object sender, EventArgs e)
        {
            if (Ck_chq_ACC_Pay.Checked == true)
            {

                Ck_Chq_Cash.Checked = false;

            }


            else
            {

            }
        }

        private void Ck_Chq_Cash_CheckedChanged(object sender, EventArgs e)
        {
            if (Ck_Chq_Cash.Checked == true)
            {

                Ck_chq_ACC_Pay.Checked = false;

            }



            else
            {

            }

        }

        private void txtCheqdate_ValueChanged(object sender, EventArgs e)
        {

            txtCheqdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            DateTime Current = Convert.ToDateTime((txtCheqdate.Text)); //Convert.ToDateTime("10/12/2012");
            DateTime newDate = Current.AddDays(180);
            txtValidtill.Text = newDate.ToString("dd-MMM-yyyy");


        }

        private void btnShow_Click(object sender, EventArgs e)
        {

            var Print = "";
            string P_Cheq_No = "";

            Cursor.Current = Cursors.Default;


            //========================================= ALIM

            Cursor.Current = Cursors.WaitCursor;



            P_Cheq_No = txtSearch.Text.ToString();


            dt_emp = new MyClass.MyClass().GetTable(new Dictionary<string, string> { { "tag", "8" }, { "p_Print", Print }, { "P_Cheq_No", P_Cheq_No } });

            load_grid(dt_emp);

            Cursor.Current = Cursors.Default;
        }

     

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar >= '0' && e.KeyChar <= '9') //The  character represents a backspace
            //{
            //    e.Handled = false; //Do not reject the input
            //}

            //else if (e.KeyChar >= '.' && e.KeyChar <= '1') //The  character represents a backspace
            //{
            //    e.Handled = false; //Do not reject the input
            //}
        
            //else
            //{
            //    e.Handled = true; //Reject the input
            //}

            if (!(e.KeyChar == 8 || (e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 46))
            {
                e.Handled = true;
            } 
          

        }

      


        private void dg_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dg.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                dg.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void dg_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dg.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.BlueViolet;
                dg.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
            }
        }

        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.ColumnIndex == 2)
            //{
            //    //Write here your code...
            //}

            //int clind = e.ColumnIndex;
            //int rind = e.RowIndex;

           

            //if (clind == 15)
            //{

            //    string LEDGERNO = dg.Rows[e.RowIndex].Cells["LEDGERNO"].Value.ToString();
            //    string PARTY_NAME = dg.Rows[e.RowIndex].Cells["PARTY_NAME"].Value.ToString();
            //    string CHEQ_NO = dg.Rows[e.RowIndex].Cells["CHEQ_NO"].Value.ToString();
            //    string CHEQ_DATE = dg.Rows[e.RowIndex].Cells["CHEQ_DATE"].Value.ToString();
            //    string CHEQ_AMOUNT = dg.Rows[e.RowIndex].Cells["CHEQ_AMOUNT"].Value.ToString();
            //    string END_DATE = dg.Rows[e.RowIndex].Cells["END_DATE"].Value.ToString();
            //    string SIGNBY = dg.Rows[e.RowIndex].Cells["SIGNBY"].Value.ToString();
            //    string ALLOTMENTBY = dg.Rows[e.RowIndex].Cells["ALLOTMENTBY"].Value.ToString();
            //    string VALIDTILL = dg.Rows[e.RowIndex].Cells["VALIDTILL"].Value.ToString();
            //    string REMARKS = dg.Rows[e.RowIndex].Cells["REMARKS"].Value.ToString();
            //    string PAYMENTTYPE = dg.Rows[e.RowIndex].Cells["PAYMENTTYPE"].Value.ToString();
            //    string entry_Date = dg.Rows[e.RowIndex].Cells["entry_Date"].Value.ToString();
            //    string trnsNo = dg.Rows[e.RowIndex].Cells["trnsNo"].Value.ToString();
            //    string Tns_Type = dg.Rows[e.RowIndex].Cells["Tns_Type"].Value.ToString();
            //    string trns_Date = dg.Rows[e.RowIndex].Cells["trns_Date"].Value.ToString();



            //}



            if (e.RowIndex > -1)
            {
              
                 if (dg.Columns[e.ColumnIndex].Name == "Print")
                {

                    

                    try
                    {
     
                        string cp_LedgerNo = dg.Rows[e.RowIndex].Cells[1].Value.ToString();
                        string cp_Party_Name = dg.Rows[e.RowIndex].Cells[2].Value.ToString();
                        string cp_ChequeNo = dg.Rows[e.RowIndex].Cells[3].Value.ToString();
                        string cp_ChequeDate = dg.Rows[e.RowIndex].Cells[4].Value.ToString();
                        string cp_Amount = dg.Rows[e.RowIndex].Cells[5].Value.ToString();
                        string cp_Entrydate = dg.Rows[e.RowIndex].Cells[6].Value.ToString();
                        string cp_SignBy = dg.Rows[e.RowIndex].Cells[7].Value.ToString();
                        string cp_AllotmentBy = dg.Rows[e.RowIndex].Cells[8].Value.ToString();
                        string cp_ValidTill = dg.Rows[e.RowIndex].Cells[9].Value.ToString();
                        string cp_Remarks = dg.Rows[e.RowIndex].Cells[10].Value.ToString();
                        string cp_Payment_Type = dg.Rows[e.RowIndex].Cells[11].Value.ToString();
                        string cp_trnsNo = dg.Rows[e.RowIndex].Cells[12].Value.ToString();
                        string cp_Tns_Type = dg.Rows[e.RowIndex].Cells[13].Value.ToString();
                        string cp_trns_Date = dg.Rows[e.RowIndex].Cells[14].Value.ToString();
                 
                    
                        //    string trns_Date = dg.Rows[e.RowIndex].Cells["trns_Date"].Value.ToString();
                        



                        frmReportViewer frm = new frmReportViewer();
                        frm.selector = ViewerSelector.ChequePrintLebel;
                       // frm.cp_LedgerNo = cp_LedgerNo;
                      //  frm.cp_Party_Name = cp_Party_Name;
                        frm.cp_ChequeNo = cp_ChequeNo;
                       // frm.cp_ChequeDate = Convert.ToDateTime(cp_ChequeDate);
                       // frm.cp_Amount =Convert.ToInt32(cp_Amount);
                      //  frm.cp_Entrydate =  Convert.ToDateTime(cp_Entrydate);
                        //frm.cp_SignBy = cp_SignBy;
                        //frm.cp_AllotmentBy =cp_AllotmentBy;
                        //frm.cp_ValidTill = Convert.ToDateTime(cp_ValidTill);
                        //frm.cp_Remarks = cp_Remarks;
                        //frm.cp_Payment_Type = cp_Payment_Type;
                        //frm.cp_trnsNo = cp_trnsNo;
                        //frm.cp_Tns_Type = cp_Tns_Type;
                        //frm.cp_trns_Date = Convert.ToDateTime(cp_trns_Date);
                  

                      
                        frm.ShowDialog();


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }


                }

                 if (dg.Columns[e.ColumnIndex].Name == "AddNote")
                 {



                     try
                     {

                         string cp_LedgerNo = dg.Rows[e.RowIndex].Cells[1].Value.ToString();
                         string cp_Party_Name = dg.Rows[e.RowIndex].Cells[2].Value.ToString();
                         string cp_ChequeNo = dg.Rows[e.RowIndex].Cells[3].Value.ToString();



                         frmNoteAdd objfrm = new frmNoteAdd();

                         objfrm.AddOwnedForm(cp_ChequeNo);
                     
                         objfrm.ShowDialog();

                       //  frm.ShowDialog();

                         LoadGridView();

                     }
                     catch (Exception ex)
                     {
                         MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                     }


                 }

            }

        }

        private void txtLCodeAllocation_TextChanged(object sender, EventArgs e)
        {
            if (txtLCodeAllocation.Text.Trim().Length > 0)
            {
                // new MyClass().Search_String_In_GridView(dg_search, _dv, 5, 6, textBox2.Text.Trim(), false);


                Search_In_GridViewSelf(DGLedger, _dv_serach, 2, txtLCodeAllocation.Text.Trim(), true);
              // if (!p_product.Visible) { p_product.Visible = true; }
            }
        }

        private void btnGoChequeGenerate_Click(object sender, EventArgs e)
        {
            frmCheckGenerator frm = new frmCheckGenerator();
            frm.Show();
        }

        private void btn_export_Click(object sender, EventArgs e)
        {
            if (dg.Rows.Count > 0)
            {
                new MyClass.MyClass().Export_DataGridView_ToExcel(dg, 1);
            }
        }


        private string GenerateProcessString()
        {
            string s = string.Empty;
            foreach (DataGridViewRow r in dg.Rows)
            {



                DataGridViewCheckBoxCell chkchecking = r.Cells["Check"] as DataGridViewCheckBoxCell;

                string strComma = ",";

                if (Convert.ToBoolean(chkchecking.Value) == true)
                {


                    s += r.Cells["CHEQ_NO"].EditedFormattedValue.ToString() + strComma;
                    
                }
            }
         //   s.Remove(s.Length - 2);
            var output = s.Remove(s.Length - 1);


            return output;

        }
        private void btnBankAdvice_Click(object sender, EventArgs e)
        {
            string cp_ChequeNo = "";

            string s = GenerateProcessString();
            if (s != "")
            {
                cp_ChequeNo = s;
            }
            frmReportViewer frm = new frmReportViewer();
            frm.selector = ViewerSelector.PaymentBankAdvice;
            frm.cp_ChequeNo = cp_ChequeNo;
            frm.ShowDialog();




        }

    

   

     
       

      

     

       

     


    }
}
