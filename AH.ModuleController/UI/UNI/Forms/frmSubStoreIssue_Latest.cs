using AH.DUtility;
using AH.ModuleController.UI.UNI.Reports.Viewer;
using Newtonsoft.Json;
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
    public partial class frmSubStoreIssue_Latest : Form
    {
        private readonly BackgroundWorker _bw = new BackgroundWorker();
        private static DataTable dt_1 = new DataTable();
        private UUL.ControlFrame.Controls.TabControl bTab;
        private string txtTRID = string.Empty, txtfromPharmacy = string.Empty, txttoPharmacy = string.Empty;
        private bool _flag = false;
        private DataTable dts = new DataTable();
        public delegate void DoWorkDelegate();
        private string emp_id;
        public frmSubStoreIssue_Latest()
        {
            InitializeComponent();
            dts = GenerateTable();
            _flag = false;
            new MyClass().GenerateYear(cmbYear);
            _flag = true;
            dg.Columns["cost"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        public frmSubStoreIssue_Latest(UUL.ControlFrame.Controls.TabControl TB)
        {
            InitializeComponent();
            this.bTab = TB;
            dts = GenerateTable();
            _flag = false;
            new MyClass().GenerateYear(cmbYear);
            _flag = true;
            dg.Columns["cost"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            new VisualFormStyle().CloseForm(bTab, this);
        }

        private void BwRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            // hide the progress bar when the long running process finishes

            if (dt_1.Rows.Count == 0) { MessageBox.Show("No Record found for issue to store", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            try { trList.Nodes.Clear(); }
            catch { }
            
            new MyClass().LoadTreeFromTable(trList, dt_1);


            Application.UseWaitCursor = false;
           
            Cursor.Current = Cursors.Default;
           
        }
        //#######################################

        private void ClearAll()
        {
            try { dg.Rows.Clear(); }
            catch { }
            txt_issue_no.Text = string.Empty;
            dts = GenerateTable();
            txt_issue_no.Text = string.Empty;
            txtReqno.Text = string.Empty;
            txtFromPhar.Text = string.Empty;
            txtToPhar.Text = string.Empty;
            txtTransactionDate.Value = DateTime.Now;
            txtRemarks.Text = string.Empty;
            txtReceivedBy.Text = string.Empty;
            lblInfo.Text = string.Empty;
           
            lb_total.Text = string.Empty;
        }

        private void DoWorkMethod(object sender, DoWorkEventArgs e)
        {
           

           // DataTable dt = new DataTable();
            dt_1 = new DataTable();
            dt_1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "70" }, { "strid","0063" }, { "yr", DateTime.Now.ToString("yyyy") } });
           // dt_1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "70" }, { "strid", _Utility.store_id }, { "yr", DateTime.Now.ToString("yyyy") } });
           
        }

      

        private void frmTransferReceive_Load(object sender, EventArgs e)
        {
          
            Application.UseWaitCursor = true;
            Cursor.Current = Cursors.WaitCursor;
            ClearAll();
            txtTransactionDate.Value = DateTime.Now;
          

            _bw.DoWork += DoWorkMethod;
            _bw.RunWorkerCompleted += BwRunWorkerCompleted;
            // tm.Start();
            //pg.Show();
           // Cursor.Current = Cursors.WaitCursor;
            _bw.RunWorkerAsync();
            
        }





        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }



        private string Total_Cost()
        {
            double d = 0;
            foreach (DataGridViewRow r in dg.Rows)
            {
                try
                {
                    d += double.Parse(r.Cells["cost"].EditedFormattedValue.ToString() == "" ? "0" : r.Cells["cost"].EditedFormattedValue.ToString());
                }
                catch { }
            }
            return (Math.Round(d, 2, MidpointRounding.AwayFromZero)).ToString();
        }

        private void trList_AfterSelect(object sender, TreeViewEventArgs e)
        {



            if (trList.SelectedNode.LastNode != null) { return; }
            if (trList.SelectedNode.Level == 0) { return; }
            string txtTRID = trList.SelectedNode.Text;
                        
            dts = dts.Clone();
            //txtTRID.Text = trList.SelectedNode.Text;



            ClearAll();
            DataTable dt = new DataTable();
         //   dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "24" }, { "strid", _Utility.store_id }, { "trid", txtTRID } });
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "71" }, { "strid", "0063" }, { "trid", txtTRID } });

            if (dt.Rows.Count == 0) { MessageBox.Show("No data found!", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            txtReqno.Text = trList.SelectedNode.Text;
            txtFromPhar.Text = dt.Rows[0]["FROM_WH"].ToString();
            txtToPhar.Text = dt.Rows[0]["TO_WH"].ToString();
            GetHyperLinkStyleForGridCell(dg, "ConsumEmp");
            LoadGrid(dt);



            // btnSave.Enabled = true;

        }
        private DataGridViewCellStyle GetHyperLinkStyleForGridCell(DataGridView dgv, string colname)
        {
            // Set the Font and Uderline into the Content of the grid cell .  
            {
                // DataGridViewCellStyle l_objDGVCS = new DataGridViewCellStyle();
                DataGridViewCellStyle l_objDGVCS = dgv.Columns[colname].DefaultCellStyle;
                System.Drawing.Font l_objFont = new System.Drawing.Font(FontFamily.GenericSansSerif, 8, FontStyle.Underline);
                l_objDGVCS.Font = l_objFont;
                l_objDGVCS.ForeColor = Color.Blue;
                return l_objDGVCS;
            }
        }

        private void LoadGrid(DataTable dt)
        {
            try { dg.Rows.Clear(); }
            catch { }
            int i = 0;
            foreach (DataRow r in dt.Rows)
            {
               // var k = r["did"].ToString();
       //         var k1 = r["DID"].ToString();
                dg.Rows.Add(1);
                dg.Rows[i].Cells["iid"].Value = r["PROD_ID"].ToString();
                dg.Rows[i].Cells["iname"].Value = r["INAME"].ToString();
                dg.Rows[i].Cells["type"].Value = r["TNAME"].ToString();
                dg.Rows[i].Cells["unit"].Value = r["UNAME"].ToString();
                dg.Rows[i].Cells["generic"].Value = r["GNAME"].ToString();
                dg.Rows[i].Cells["curqty"].Value = r["STOCK"].ToString();
                dg.Rows[i].Cells["indqty"].Value = r["RQ_QTY"].ToString();
                dg.Rows[i].Cells["urate"].Value = "";
                dg.Rows[i].Cells["penqty"].Value = r["TRR_QTY"].ToString();

                if (double.Parse(r["TRR_QTY"].ToString()) == 0 || double.Parse(r["STOCK"].ToString()) == 0)
                {
                    dg.Rows[i].Cells["chk"].ReadOnly = true;
                    dg.Rows[i].DefaultCellStyle.BackColor = Color.LightPink;
                }
                dg.Rows[i].Cells["priority"].Value = r["TYPE_TITLE"].ToString();
                dg.Rows[i].Cells["isuueqty"].Value = "";
                dg.Rows[i].Cells["cost"].Value = "";
                dg.Rows[i].Cells["ConsumEmp"].Value = r["Empid"].ToString(); ;
                dg.Rows[i].Cells["chk"].Value = 0;
                dg.Rows[i].Cells["detls"].Value = string.Empty;
                i++;
            }
         //   if (dg.Rows.Count > 0) { _btnSave.Enabled = true; }
        }










        //private void PrintReport(string trrrid)
        //{
        //    //frmReportViewer ofrmreportviewer = new frmReportViewer();
        //    //ofrmreportviewer.selector = ViewerSelector.TRIssueReport;
        //  //  ofrmreportviewer.TRRID = trrrid;
        //  //  ofrmreportviewer.ReportTitle = "Transfer Issue Report";
        //   // ofrmreportviewer.ViewReport();
        //}


        private string GenerateString()
        {
            string s = string.Empty;
            foreach (DataRow r in dts.Rows)
            {
                //d["sl"] = i.ToString();
                //d["itemid"] = itemcode;
                //d["batchid"] = colBatchId;
                //d["batchno"] = colBatchNo;
                //d["expdate"] = ExpDate;
                //d["stkqty"] = stkqty;
                //d["rate"] = rate;
                //d["colQty"] = colQty;
                try
                {
                    if (double.Parse(r["colQty"].ToString() == "" ? "0" : r["colQty"].ToString()) > 0)
                    {
                        s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + "," + r["ConsumEmp"].ToString() + ";";
                    }
                }
                catch { }

            }
            return s;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            if (dts.Rows.Count == 0) { MessageBox.Show("No record found for save", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (txtReceivedBy.Text.Trim() == "") { MessageBox.Show("Please enter valid Employee for receive product", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtReceivedBy.Focus(); return; }
            if (txtRemarks.Text.Trim() == "") { MessageBox.Show("Please enter valid Employee for receive product", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtRemarks.Focus(); return; }

            var s1 = GenerateString();

            string f = "";//new PHRMSWSClient().SaveTRR(txtReqno.Text.Trim(), txtRemarks.Text, txtReceivedBy.Text.Trim(), Utility.UserId, Utility.MachineID, s1);
            string[] k = f.Split('~');
            if (k[0].ToString() != "Success") { MessageBox.Show("Faillure to Save Data " + k[0].ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            MessageBox.Show( k[0].ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearAll();

            try { dg.Rows.Clear(); DG_LOAD.Rows.Clear(); btnNew.PerformClick(); }
            catch { }
            txt_issue_no.Text = k[1].ToString();
           // btn_preview.PerformClick();
            DataTable dt = new DataTable();
          //  dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new PHRMSSR.PHRMSWSClient().Get_TRR_For_Issue_To_Store());
            new MyClass().LoadTreeFromTable(trList, dt);
            return;
            

        }
        //private TransferReceive populateTransferReceive()
        //{
        //    TransferReceive otransfer = new TransferReceive();
        //    otransfer.TrrType = "1";
        //    otransfer.TrrDate = DateTime.Parse(txtTransactionDate.Text);
        //    otransfer.Remarks = txtRemarks.Text;
        //    otransfer.ReceiveBy = txtReceivedBy.Text;

        //    TransferRequisition otr = new TransferRequisition();
        //    otr.ID = txtTRID;
        //    otransfer.TransferRequisition = otr;

        //    PhWarehouse ophr = new PhWarehouse();
        //    ophr.TypeID = txtfromPharmacy;
        //    ophr.ToTypeID = txttoPharmacy;
        //    otransfer.Warehouse = ophr;

        //    MaterialReceive omr = new MaterialReceive();
        //    //omr.MRRID = txtGRN.Text;
        //    omr.ChallanNo = txtReqno.Text;
        //    // omr.ChallanDate = DateTime.Parse(txtChallanDate.Text);
        //    omr.VoucherNo = "1234";
        //    // omr.TransactionType = txtTransNo.Text;

        //    PurchaseOrder opo = new PurchaseOrder();
        //    //opo.ID = txtPO.Text;

        //    PurchaseRequisition opr = new PurchaseRequisition();
        //    //opr.ID = txtPR.Text;
        //    opo.PurchaseRequisition = opr;
        //    omr.PurchaseOrder = opo;
        //    otransfer.MaterialReceive = omr;

        //    EntryParameter ep = new EntryParameter();
        //    ep.CompanyID = Utility.CompanyID;
        //    ep.EntryBy = Utility.UserId;
        //    ep.LocationID = Utility.LocationID;
        //    ep.MachineID = Utility.MachineID;
        //    otransfer.EntryParameter = ep;

        //    string trrstring = "";

        //    //foreach (DataGridViewRow dr in dgvTransferReceive.Rows)
        //    //{
        //    //    trrstring += dr.Cells[1].Value.ToString() + "," + dr.Cells[3].Value.ToString() + "," + dr.Cells[4].Value.ToString() + "," + dr.Cells[5].Value.ToString() + "," + dr.Cells[6].Value.ToString() + "," + dr.Cells[14].Value.ToString() + "," + dr.Cells[15].Value.ToString() + "," + dr.Cells[16].Value.ToString() + "," + dr.Cells[17].Value.ToString() + "," + dr.Cells[12].Value.ToString() + "," + dr.Cells[13].Value.ToString() + "," + dr.Cells[20].Value.ToString() + "," + dr.Cells[19].Value.ToString() ;
        //    //    trrstring += ";";
        //    //}
        //    //otransfer.TrrDetails = trrstring;

        //    return otransfer;
        //}







        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (txt_issue_no.Text.Trim() == "") { return; }
            //PrintReport(txt_issue_no.Text);
        }

        private void txtReceivedBy_Leave(object sender, EventArgs e)
        {
            lblInfo.Visible = true;
            lblInfo.Text = "";
           // HrmEmployeeMaster oEmpMas = new HrmEmployeeMaster();
          //  oEmpMas = new PHRMSWSClient().GetEmpMaster(txtReceivedBy.Text);
            if (txtReceivedBy.Text == "")
            {
                lblInfo.Text = "";
                return;
            }
            if (txtReceivedBy.Text != "")
            {
                DataTable dt = new DataTable();
                dt=new MyClass().GetTable( new Dictionary<string,string>{{"tag","27"},{"empid",txtReceivedBy.Text}});
                if (dt.Rows.Count == 0) { lblInfo.Text = string.Empty; return; }
                try
                {
                    lblInfo.Text = dt.Rows[0]["EMP_NAME_BENG"].ToString();
                }
                catch {  }
                // if (txtReceivedBy.Text == oEmpMas.EmpId)
              //  {

              //      lblInfo.Text = oEmpMas.FirstName;// +Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
                    //lblDept.Text = oEmpMas.Department.DepartmentID;
              //  }

               // else
               // {
               //     MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               //     txtReceivedBy.Select();
               // }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void dg_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }



        private void GridLoad(string itemId, string empid)
        {
            LoadBatchPanel.Visible = true;
             double chkqty = 0;
            int k = 0;
            DG_LOAD.Rows.Clear();
            // string s = new PHRMSWSClient().get_drug_stock_details("0061", itemId);
            DataTable dt1 = new DataTable();
            dt1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "26" }, { "strid", "0063" },{"prodid",itemId} });
            if (dt1.Rows.Count == 0) { return; }
            double stockQty = 0;

            string s = string.Empty;
            string item = string.Empty;
            string batch = string.Empty;
            double qtys = 0;
            //foreach (DataRow r in dts.Rows)
            //{

            //    try
            //    {
            //        if (double.Parse(r["colQty"].ToString() == "" ? "0" : r["colQty"].ToString()) > 0)
            //        {
            //            item = r["itemid"].ToString();
            //            batch = r["batchid"].ToString();
            //            qtys = Convert.ToDouble(r["colQty"].ToString());
                      
            //        }
            //    }
            //    catch { }

            //}

           


            foreach (DataRow r in dt1.Rows)
            {
                
                foreach (DataRow g in dts.Rows)
                {

                    try
                    {
                        if (double.Parse(g["colQty"].ToString() == "" ? "0" : g["colQty"].ToString()) > 0)
                        {
                            item = g["itemid"].ToString();
                            batch = g["batchid"].ToString();
                            qtys = Convert.ToDouble(g["colQty"].ToString());
                          
                            if (item == r["PROD_ID"].ToString() && batch == r["BATCHID"].ToString())
                            {
                                chkqty = chkqty + qtys;
                                
                            }

                        }
                    }
                    catch { }

                }

                if (chkqty >= Convert.ToDouble(r["QTY"]))
                {

                    continue;
                    //return;
                }
                else
                {
                    DG_LOAD.Rows.Add(1);
                    DG_LOAD.Rows[k].Cells["itemid"].Value = r["PROD_ID"].ToString();
                    DG_LOAD.Rows[k].Cells["batchid"].Value = r["BATCHID"].ToString();
                    DG_LOAD.Rows[k].Cells["batchno"].Value = r["BATCH_NO"].ToString();
                    DG_LOAD.Rows[k].Cells["expdate"].Value = r["EXP_DATE"].ToString();
                    DG_LOAD.Rows[k].Cells["stkqty"].Value =Convert.ToString( Convert.ToDouble( r["QTY"] )- Convert.ToDouble( chkqty));
                    DG_LOAD.Rows[k].Cells["rate"].Value = r["ACT_P_COST"].ToString();
                    DG_LOAD.Rows[k].Cells["colQty"].Value = "";
                    stockQty += Convert.ToDouble(r["QTY"].ToString()); ;
                    k++;
                }

               

            }
            double stockQtyCheck = 0;
           // double s =0;
            foreach (DataGridViewRow r in dg.Rows)
            {
                try
                {
                     if (r.Cells["chk"].Value.ToString() == true.ToString()){
                         if (dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString() == r.Cells["iid"].EditedFormattedValue.ToString())
                         {

                             stockQtyCheck = stockQtyCheck + Convert.ToDouble(r.Cells["isuueqty"].EditedFormattedValue == "" ? 0 :r.Cells["isuueqty"].EditedFormattedValue);

                            }
                        
                     }
                     //else
                     //{
                     //    txtStockQty.Text = stockQty.ToString();
                     //}

                    
                   // cost += Math.Round(double.Parse(r.Cells["rate"].EditedFormattedValue.ToString()) * double.Parse(r.Cells["colQty"].EditedFormattedValue.ToString()), 2, MidpointRounding.AwayFromZero);
                }
                catch { }
            }
            if (stockQtyCheck >= stockQty)
            {
                txtStockQty.Text = "0";
            }
            else
            {
                txtStockQty.Text = Convert.ToString(stockQty - stockQtyCheck);
            }

          //  txtStockQty.Text = stockQty.ToString();
            txtEmpId.Text = dg.CurrentRow.Cells["ConsumEmp"].Value.ToString();
            txtQtys.Text = "";
          
            if (Convert.ToDouble(dg.CurrentRow.Cells["curqty"].Value == null || dg.CurrentRow.Cells["curqty"].Value == "" ? "0" : dg.CurrentRow.Cells["curqty"].Value) > Convert.ToDouble(dg.CurrentRow.Cells["penqty"].Value == null || dg.CurrentRow.Cells["penqty"].Value == "" ? "0" : dg.CurrentRow.Cells["penqty"].Value))
            {
                txtQtys.Text = Convert.ToString(dg.CurrentRow.Cells["penqty"].Value);
                //  DGLoadPanelCommon();

            }
            else
            {
                txtQtys.Text = Convert.ToString(dg.CurrentRow.Cells["curqty"].Value);
                //DGLoadPanelCommon();
            }
            if (Convert.ToDouble(txtStockQty.Text) <= Convert.ToDouble(txtQtys.Text))
            {
                txtQtys.Text = txtStockQty.Text;
            }

            decimal tqty = 0;
            try { tqty = decimal.Parse(txtQtys.Text); }
            catch { }
            SetQtyToGrid(tqty);

            txtQtys.Focus();
            if (Convert.ToDouble(txtQtys.Text) <= 0)
            {
                txtQtys.ReadOnly = true;
            }
            else
            {
                txtQtys.ReadOnly = false;

            }


        }

        private void SetQtyToGrid(decimal rqty)
        {
            decimal d = 0, f = rqty;
            decimal c = 0;
            //int i = 0;
            foreach (DataGridViewRow r in DG_LOAD.Rows)
            {
                r.Cells["colQty"].Value = "";
                c = decimal.Parse((r.Cells["stkqty"].EditedFormattedValue == null ||
                    r.Cells["stkqty"].EditedFormattedValue == "" ? "0" : r.Cells["stkqty"].EditedFormattedValue).ToString());

                if (f != 0)
                {
                    if (c >= f)
                    {
                        r.Cells["colQty"].Value = f;
                        // DG_LOAD.Rows[i].Cells["colQty"].Value = f.ToString();
                        f = f - f;
                    }
                    else
                    {
                        r.Cells["colQty"].Value = (c);
                        // DG_LOAD.Rows[i].Cells["colQty"].Value = c.ToString();
                        f = f - c;
                    }

                }

                //  i++;


            }

        }

        private void dg_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dg.IsCurrentCellDirty)
            {
                dg.CommitEdit(DataGridViewDataErrorContexts.Commit); return;
            }
            if (dg.CurrentRow.Index <= -1) { return; }
            string itemID = dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString();
            if (dg.CurrentRow.Cells["chk"].Value.ToString() == true.ToString())
            {

                double available = double.Parse(dg.CurrentRow.Cells["curqty"].EditedFormattedValue.ToString());
                double pending = double.Parse(dg.CurrentRow.Cells["penqty"].EditedFormattedValue.ToString());
                if (available == 0 || pending == 0) { dg.CurrentRow.Cells["chk"].Value = 0; dg.Refresh(); return; }

                dg.Enabled = false;
              



                GridLoad(dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString(), dg.CurrentRow.Cells["ConsumEmp"].EditedFormattedValue.ToString());




            }
            else
            {
                string EMP_ID = dg.CurrentRow.Cells["ConsumEmp"].EditedFormattedValue.ToString();
                //  DG_LOAD.Rows.Clear();
                // TableFilup(DG_LOAD, DG.CurrentRow.Cells["col_itemID"].EditedFormattedValue.ToString(), false);

                //  DG_LOAD.Rows.Clear();

                dg.CurrentRow.Cells["isuueqty"].Value = "";
                dg.CurrentRow.Cells["cost"].Value = "";
                dg.CurrentRow.Cells["detls"].Value = "";

                lb_total.Text = Total_Cost();

                TableFilup(DG_LOAD, itemID,EMP_ID, false);


                //LoadBatchPanel.Visible = false;
                //  DG.CurrentRow.Cells["col_chk"].Value.

                //CalTotal();


            }


        }

        private void TableFilup(DataGridView ddg, string itemcode,string Emp_ID ,bool IsAdd)
        {
            DataRow[] dr = dts.Select("[itemid] <> '" + itemcode + "' or  [ConsumEmp] <> '" + Emp_ID + "' ");
           // DataRow[] dr = dts.Select("itemid <>'" + itemcode + "' and  ConsumEmp <>'" + Emp_ID + "' ");
           // DataRow[] dr = dts.Select();
            dts = new DataTable();
            dts = GenerateTable();
            foreach (DataRow rr in dr)
            {
                dts.ImportRow(rr);
                dts.AcceptChanges();
            }
            if (IsAdd)
            {
                int i = 1;
                foreach (DataGridViewRow r in ddg.Rows)
                {
                    string colQty = ((r.Cells["colQty"].EditedFormattedValue == null || r.Cells["colQty"].EditedFormattedValue == "") ? "0" : r.Cells["colQty"].EditedFormattedValue).ToString();
                    if (double.Parse(colQty.ToString()) == 0)
                        continue;
                    string colBatchId = r.Cells["batchid"].EditedFormattedValue.ToString();
                    string colBatchNo = r.Cells["batchno"].EditedFormattedValue.ToString();
                    string ExpDate = r.Cells["expdate"].EditedFormattedValue.ToString();
                    string stkqty = r.Cells["stkqty"].EditedFormattedValue.ToString();
                    string rate = r.Cells["rate"].EditedFormattedValue.ToString();
                    emp_id = txtEmpId.Text;
                   // string colQty = r.Cells["colQty"].EditedFormattedValue.ToString();
                  //  string ConsumEmp = r.Cells["ConsumEmp"].EditedFormattedValue.ToString();

                    DataRow d = dts.NewRow();
                    d["sl"] = i.ToString();
                    d["itemid"] = itemcode;
                    d["batchid"] = colBatchId;
                    d["batchno"] = colBatchNo;
                    d["expdate"] = ExpDate;
                    d["stkqty"] = stkqty;
                    d["rate"] = rate;
                    d["colQty"] = colQty;
                    
                    d["ConsumEmp"] = emp_id;
                    dts.Rows.Add(d);
                    dts.AcceptChanges();

                }
            }
            //_btnSave.Enabled = false;
            //if (dts.Rows.Count > 0) { _btnSave.Enabled = true; }
        }



        private DataTable GenerateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("sl"));
            dt.Columns.Add(new DataColumn("itemid"));
            dt.Columns.Add(new DataColumn("batchid"));
            dt.Columns.Add(new DataColumn("batchno"));
            dt.Columns.Add(new DataColumn("expdate"));
            dt.Columns.Add(new DataColumn("stkqty"));
            dt.Columns.Add(new DataColumn("rate"));
            dt.Columns.Add(new DataColumn("colQty"));
           dt.Columns.Add(new DataColumn("ConsumEmp"));
            return dt;
        }




        private void pictureBox1_Click(object sender, EventArgs e)
        {


            double cost = 0;
            foreach (DataGridViewRow r in DG_LOAD.Rows)
            {
                try
                {
                    cost += Math.Round(double.Parse(r.Cells["rate"].EditedFormattedValue.ToString()) * double.Parse(r.Cells["colQty"].EditedFormattedValue.ToString()), 2, MidpointRounding.AwayFromZero);
                }
                catch { }
            }
            if (Convert.ToDouble(txtQtys.Text.Trim()) <= 0)
            {
                dg.CurrentRow.Cells["chk"].Value = false;
                dg.Enabled = true;
            }
            else
            {
                string itemcode = dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString();
                string EMP_ID = dg.CurrentRow.Cells["ConsumEmp"].EditedFormattedValue.ToString();

                TableFilup(DG_LOAD, itemcode, EMP_ID, true);

                dg.CurrentRow.Cells["isuueqty"].Value = txtQtys.Text.Trim();
                dg.CurrentRow.Cells["cost"].Value = cost.ToString("f2");
                dg.CurrentRow.Cells["detls"].Value = "View";
                emp_id = txtEmpId.Text;

                txtStockQty.Text = "0";
                txtQtys.Text = "0";

                //foreach (DataGridViewRow r in DG_LOAD.Rows)
                //{
                //    var k = r.Cells["colQty"].Value.ToString();
                //}


               
                dg.Enabled = true;
                lb_total.Text = Total_Cost();
            }
            LoadBatchPanel.Visible = false;
           


            //foreach (DataGridViewRow r in DG_LOAD.Rows)
            //{
            //    var k = r.Cells["colQty"].Value.ToString();
            //}


        }

        private void txtQtys_TextChanged(object sender, EventArgs e)
        {
            double qty = 0, pending = 0, available = 0, aqty = 0;
            try { qty = double.Parse(txtQtys.Text.Trim()); }
            catch { }
            try { pending = double.Parse(dg.CurrentRow.Cells["penqty"].EditedFormattedValue.ToString()); }
            catch { }
            try { available = double.Parse(dg.CurrentRow.Cells["curqty"].EditedFormattedValue.ToString()); }
            catch { }
            aqty = pending;
            if (pending > available) { aqty = available; }
            if (qty > aqty) { txtQtys.Text = aqty.ToString(); qty = aqty; }

            SetQtyToGrid(decimal.Parse(qty.ToString()));

        }

        private void DG_LOAD_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            DG_LOAD.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtQtys_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                pictureBox1_Click(sender, e);
            }
        }

        private void btnNew_Click_1(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { trList.Nodes.Clear(); }
            catch { }
            if (!_flag) { return; }
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                dt_1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "70" }, { "strid", "0063" }, { "yr", cmbYear.Text } });
                if (dt_1.Rows.Count == 0) { MessageBox.Show("No Record found for issue to store", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                new MyClass().LoadTreeFromTable(trList, dt_1);
            }
            catch { }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtReceivedBy_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            //string trrstring = "";

            //foreach (DataGridViewRow dr in dg.Rows)
            //{
            //    trrstring += dr.Cells[1].Value.ToString() + "," +        //ItemID
            //                 dr.Cells[3].Value.ToString() + "," +        //TypeID
            //                 dr.Cells[4].Value.ToString() + "," +        //UnitID
            //                 dr.Cells[5].Value.ToString() + "," +        //GroupID
            //                 dr.Cells[6].Value.ToString() + "," +        //CompanyID
            //                 dr.Cells[7].Value.ToString() + "," +        //BrandID
            //                 dr.Cells[8].Value.ToString() + "," +        //ModelID
            //                 dr.Cells[9].Value.ToString() + "," +        //StoreTypeID
            //                 dr.Cells[10].Value.ToString() + "," +       //MajorGroupID
            //                 dr.Cells[18].Value.ToString() + "," +       //Rate
            //                 dr.Cells[19].Value.ToString() + "," +       //SlRate
            //                 dr.Cells[20].Value.ToString() + "," +       //Vat
            //                 dr.Cells[21].Value.ToString() + "," +       //Disc
            //                 dr.Cells[16].Value.ToString() + "," +       //ReqQty
            //                 dr.Cells[17].Value.ToString() + "," +       //TrrQty
            //                 dr.Cells[24].Value.ToString() + "," +       //ExpDate
            //                 dr.Cells[23].Value.ToString() + "," +       //BatchID
            //                 dr.Cells["ConsumEmp"].Value.ToString();     //Emp_ID
            //    trrstring += ";";
            //}

            string itemstr = GenerateString();
            if (itemstr == "") { MessageBox.Show("No Item found for issue to substore", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (lblInfo.Text == string.Empty) { MessageBox.Show("Please enter valid receiving employee id", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);return ;}
            if (txtReceivedBy.Text == string.Empty) { MessageBox.Show("Please enter valid receiving employee id", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtReceivedBy.Focus(); return; }
           
            string ReqNo = txtReqno.Text;

            var k = new MyClass().GetStatus(new UNISR.WUNIClient().set(new MyClass().MakeJson(
                new Dictionary<string, string> { { "tag", "75" }, { "p_tr_id", ReqNo }, { "p_remarks", txtRemarks.Text.Trim() }, { "p_receive_by", txtReceivedBy.Text }, { "p_item_string", itemstr }, { "p_entry_by",DUtility.Utility.UserId},{"p_mac_id",Utility.MachineID} }))
                );

            if (k == string.Empty) { return; }
            ClearAll();
            txt_issue_no.Text = k;
           PrintReport(k);
           // btnPrint.PerformClick();
            // report part


//            SAVE_TRAN_REQ_RECEIVE
//(
//    p_status_msg out varchar2,
//    p_tr_id in varchar2,
//    p_remarks in varchar2,
//    p_receive_by in varchar2,
//    p_item_string varchar2,
//    p_entry_by in VARCHAR2,
//    p_mac_id in varchar2
//)


        }
        private void PrintReport(string trrrid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.TRIssueReport;
            ofrmreportviewer.TRRID = trrrid;
            ofrmreportviewer.ReportTitle = "Transfer Issue Report Uniform";
            ofrmreportviewer.ViewReport();
        }
        private void dg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GetHyperLinkStyleForGridCell(dg, "ConsumEmp");
            if (dg.Columns[e.ColumnIndex].Name == "ConsumEmp")
            {
                pnlConsumEmpInfo.Visible = true;
                lblEmpID.Text = dg.CurrentRow.Cells["ConsumEmp"].Value.ToString();
                EmpInfo();

                //==========================================================================================
            }
            else
            {
                pnlConsumEmpInfo.Visible = false;
            }
        }
        private void EmpInfo()
        {
            if (lblEmpID.Text.Length == 4)
            {
                lblEmpInfo.Visible = true;
                lblEmpInfo.Text = "";

                DataTable dt1 = new DataTable();
                dt1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "73" }, { "p_id", lblEmpID.Text } });
                if (dt1.Rows.Count == 0) { return; }
                double stockQty = 0;
                foreach (DataRow r in dt1.Rows)
                {
                    lblEmpInfo.Text = r["EmployeeName"].ToString() + ' ' + ',' + ' ' + r["dept_title"].ToString() + ',' +
                   Environment.NewLine + r["Unit"].ToString() + ',' + r["Designation"].ToString();


                   
               

                }
                int k = 0;
                DataTable dt1s = new DataTable();
                dt1s = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "74" }, { "p_id", lblEmpID.Text } });
                if (dt1s.Rows.Count == 0) { return; }
               // double stockQty = 0;
                dgvEmpConsumpInfo.DataSource = dt1s;
                //foreach (DataRow r in dt1s.Rows)
                //{
                //    po.TR_ID = (string)rdr["TR_ID"];
                //    po.TRR_ID = (string)rdr["TRR_ID"];
                //    po.PROD_NAME = (string)rdr["PROD_NAME"];
                //    po.ISSUED_QUANTITY = (string)rdr["ISSUED_QUANTITY"].ToString();
                //    po.ISSUE_DATE = (string)rdr["ISSUE_DATE"].ToString();
                //    po.IS_REC_BY_EMP = (string)rdr["IS_REC_BY_EMP"].ToString();
                //    po.IS_CONSUMED = (string)rdr["IS_CONSUMED"].ToString();



                //    dgvEmpConsumpInfo.Rows.Add(1);
                //    dgvEmpConsumpInfo.Rows[k].Cells["itemid"].Value = r["PROD_ID"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["batchid"].Value = r["BATCHID"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["batchno"].Value = r["BATCH_NO"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["expdate"].Value = r["EXP_DATE"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["stkqty"].Value = r["QTY"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["rate"].Value = r["ACT_P_COST"].ToString();
                //    dgvEmpConsumpInfo.Rows[k].Cells["colQty"].Value = "";
                //   // stockQty += Convert.ToDouble(r["QTY"].ToString()); ;
                //    k++;

                //}





                //var data = invSr.GetConsumerEmpInfoUNI(lblEmpID.Text).ToList();
                //var dt = (from f in data select new { Requisition = f.TR_ID, Reciept = f.TRR_ID, Item = f.PROD_NAME, Quantity = f.ISSUED_QUANTITY, Date = f.ISSUE_DATE, Is_consumed = f.IS_CONSUMED, Is_Emp_Rec = f.IS_REC_BY_EMP }).ToList();
                //dgvEmpConsumpInfo.DataSource = dt.ToList();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlConsumEmpInfo.Visible = false;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport(txt_issue_no.Text);
        }

        private void txtStockQty_TextChanged(object sender, EventArgs e)
        {
          
            

            //        string pp=Convert.ToDouble(txtStockQty.Text)==null||txtStockQty.Text.ToString()==""?"0": txtStockQty.Text.ToString();

            //        if (Convert.ToDouble(pp) >= 0 )
            //{
            //    txtQtys.ReadOnly = false;
            //}
            //else
            //{
            //    txtQtys.ReadOnly = true;
            //}
        }
        //private void PrintReport(string trrrid)
        //{
        //    frmReportViewer_Latest ofrmreportviewer = new frmReportViewer_Latest();
        //    ofrmreportviewer.selector = ViewerSelector.TRIssueReport;
        //    ofrmreportviewer.TRRID = trrrid;
        //    ofrmreportviewer.ReportTitle = "Transfer Issue Report";
        //    ofrmreportviewer.ViewReport();
        //}

        //private void btnPrint_Click(object sender, EventArgs e)
        //{
          
        //    PrintReport(txt_issue_no.Text);
        //}

       

    }
}


