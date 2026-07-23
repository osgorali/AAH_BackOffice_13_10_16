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
namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmCheckPrint : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmCheckPrint()
        {
            InitializeComponent();
        }


        int search_col_index = 0;
        DataTable dt_emp = new DataTable();

     

      
     

        private void dg_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

       

        private void dg_SelectionChanged(object sender, EventArgs e)
        {

            if (dg.CurrentRow.Index > -1)
            {
                if (dg.CurrentRow.Index < dg.Rows.Count - 1)
                {
                    dg.DefaultCellStyle.SelectionBackColor = dg.DefaultCellStyle.BackColor;
                    dg.DefaultCellStyle.SelectionForeColor = dg.DefaultCellStyle.ForeColor;
                }
                else
                {
                    dg.DefaultCellStyle.SelectionBackColor = Color.Black;
                    dg.DefaultCellStyle.SelectionForeColor = Color.White;

                }
            }
        }

        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                if (dg.Columns[e.ColumnIndex].Name == "delete")
                {
                    //DialogResult dr = MessageBox.Show("Are you sure for delete voucher?", "warning", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
                    //if (dr == System.Windows.Forms.DialogResult.No) { return; }
                    //var vno = dg.Rows[e.RowIndex].Cells["vno"].EditedFormattedValue.ToString();
                    //var s = accmSc.Delete_Rev_Journal(vno, 2);
                    //if (s.Trim() == "Success")
                    //{
                    //    MessageBox.Show(s, "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //   // button1.PerformClick();
                    //}
                    //else
                    //{
                    //    MessageBox.Show(s, "Faillure!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    return;
                    //}

                }
                else if (dg.Columns[e.ColumnIndex].Name == "Print")
                {

                    //var vno = dg.Rows[e.RowIndex].Cells["vno"].EditedFormattedValue.ToString();
                    //if (vno == "") { return; }
                    //var IsPosted = (dg.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "Not Posted" ? "N" : "Y").ToString();
                    //var date = dg.Rows[e.RowIndex].Cells["date"].EditedFormattedValue.ToString();
                    //frmReportViewer frm = new frmReportViewer();
                    //frm.selector = ViewerSelector.Pvoucher;
                    //frm.intVoucherType = 2;
                    //frm.WhereCondition = vno;
                    //frm.Where2 = IsPosted;
                    //frm.strFromDate = date;
                    //frm.strToDate = date;
                    //frm.strBranchID = "0001";
                    //frm.strControls = "IndividualRevenue";
                    //frm.ShowDialog(); 

                    try
                    {
                        string C_Amount = dg.Rows[e.RowIndex].Cells[4].Value.ToString();
                        string C_CheqNo = dg.Rows[e.RowIndex].Cells[5].Value.ToString();
                        string C_Bank_Name = dg.Rows[e.RowIndex].Cells[7].Value.ToString();
                        string C_Payment_Type = dg.Rows[e.RowIndex].Cells[8].Value.ToString();
                        //AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                        //ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.leaveReport;
                        //ofrmReportViewerHR.strEmpID = Emp_ID;
                        //ofrmReportViewerHR.strYear = Year;
                        //ofrmReportViewerHR.ViewReport();



                        frmReportViewer frm = new frmReportViewer();
                        frm.selector = ViewerSelector.ChequePrintLebel;
                        frm.C_Amount = C_Amount;
                        frm.C_CheqNo = C_CheqNo;//lvwVoucherDetails.FocusedItem.SubItems[0].Text.ToString();
                        frm.C_Bank_Name = C_Bank_Name;
                        frm.C_Payment_Type = C_Payment_Type;
                        frm.ShowDialog();


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }


                }

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          frmProcessjournalCreate fr=  new frmProcessjournalCreate();
            fr.ShowDialog();
            if (fr.flag)
            {
               // button1.PerformClick();
            }

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog opd = new OpenFileDialog();
                opd.Title = "Open Excel File";
                opd.FilterIndex = 2;
                //opd.Filter = "Excel Files| *.xls";
                opd.Filter = "Excel Files (*.xls)|*.xlsx|All files (*.*)|*.*";
                if (opd.ShowDialog() == DialogResult.OK)
                {
                    txtFileName.Text = opd.FileName.ToString();
                }
            }
            catch { }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            DataSet ds = new Cheque().Load_Excel_File_To_GrideView(txtFileName.Text.ToString().Trim());

            if (ds.Tables.Count > 0)
            {
                int oldRowNo = 0;
                DataTable dt_new = ds.Tables[0];

                if (dt_new.Rows.Count > 0)
                {
                    DataTable dt_filtered = new DataTable();

                    load_grid_Excel(dt_new);

                }
                else
                {
                    new Cheque().Show_NotFound_Message("No Record Found.");
                }
            }
            else
            {
                new Cheque().Show_NotFound_Message("You didn't upload any file or There is no record in uploaded file.");

            }
        }

        private void load_grid_Excel(DataTable dt)
        {
            try { dg.Rows.Clear(); }
            catch { }
            //int i = 0;

            DataTable dtName = new DataTable();

            DataTable distinctTable = RemoveDuplicateRows(dt, "Cheque_No");

            String s = string.Empty;

            foreach (DataRow r in distinctTable.Rows)
            {
                s += r["SL"].ToString() + "," + r["Chdate"].ToString() + "," + r["Payee"].ToString() + "," + r["Cheque_Amount"].ToString() + "," + r["Cheque_No"].ToString() + "," + r["Taka"].ToString() + "," + r["Bank_Name"].ToString() + "," + r["Payment_Type"].ToString() + "," + r["Print_Status"].ToString() + ";";
            }
            if (s == string.Empty)
            {
            }
            else
            {

                DataTable dt11 = distinctTable.Copy();

                //dg.ReadOnly = false;
                //dtName = new MyClass.MyClass().GetTable(new Dictionary<string, string> { { "tag", "3" }, { "p_Cheque_No", s.ToString() } });
                //var JoinResult = (from p in distinctTable.AsEnumerable()
                //                  join t in dtName.AsEnumerable()
                //                  on p.Field<dynamic>("Cheque_No").ToString() equals t.Field<string>("Cheque_No")
                //                  select new
                //                  {
                //                      SL = t.Field<dynamic>("SL").ToString(),
                //                      Chdate = p.Field<dynamic>("Chdate").ToString("dd/MM/yyyy"),

                //                      Payee = t.Field<string>("Payee"),
                //                      Cheque_Amount = t.Field<string>("Cheque_Amount"),
                //                      Cheque_No = t.Field<dynamic>("Cheque_No").ToString(),
                //                      Taka = p.Field<dynamic>("Taka").ToString(),
                //                      Bank_Name = t.Field<string>("Bank_Name").ToString(),
                //                      Payment_Type = t.Field<string>("Payment_Type"),
                //                      Print_Status = t.Field<string>("Print_Status"),





                //                  }).ToList();

                //int i = 0;
                //foreach (var item in JoinResult)
                //{
                //    dg.Rows.Add();
                //    dg.Rows[i].Cells["SL"].Value = item.SL;
                //    dg.Rows[i].Cells["Chdate"].Value = item.Chdate;
                //    dg.Rows[i].Cells["Payee"].Value = item.Payee;
                //    dg.Rows[i].Cells["Cheque_Amount"].Value = item.Cheque_Amount;
                //    dg.Rows[i].Cells["Cheque_No"].Value = item.Cheque_No;
                //    dg.Rows[i].Cells["Taka"].Value = item.Taka;
                //    dg.Rows[i].Cells["Bank_Name"].Value = item.Bank_Name;
                //    dg.Rows[i].Cells["Payment_Type"].Value = item.Payment_Type;
                //    //   dg.Rows[i].Cells["Net_Amount"].Value = Convert.ToDecimal(item.Gross) + Convert.ToDecimal(item.Inc_Amt);
                //    dg.Rows[i].Cells["Print_Status"].Value = item.Print_Status == "1" ? "YES" : "NO";



                //    //if (item.Print_Status.ToString() == "1")
                //    //{
                //    //    dg.Rows[i].Cells["Inc_Amt"].ReadOnly = true;
                //    //    dg.Rows[i].Cells["Net_Amount"].ReadOnly = true;
                //    //}
                //    //else
                //    //{
                //    //    dg.Rows[i].Cells["Inc_Amt"].ReadOnly = false;
                //    //    dg.Rows[i].Cells["Net_Amount"].ReadOnly = false;
                //    //}
                //    i++;
                //    //

                //}





                //short i = accmsc.SaveChequePrint(s);
                //if (i == 0)
                //{
                //    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}
                //else if (i > 0)
                //{
                //    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //   // btnNew.PerformClick();
                //   // txtRevHdName.Focus();
                //   // RefreshGrid();
                //}


                if (dt11.Rows.Count > 0)
                {
                    dg.Rows.Clear();
                    dg.Rows.Add(dt11.Rows.Count);
                    int i = 0;
                    foreach (DataRow drow in dt11.Rows)
                    {
                        //dgrdReciver.Rows[i].Cells["SerialNo"].Value = j;
                        dg.Rows[i].Cells["SL"].Value = drow["SL"];
                        dg.Rows[i].Cells["ChDate"].Value = drow["ChDate"];
                        dg.Rows[i].Cells["Payee"].Value = drow["Payee"];
                        dg.Rows[i].Cells["Cheque_Amount"].Value = drow["Cheque_Amount"];
                        dg.Rows[i].Cells["Cheque_No"].Value = drow["Cheque_No"];
                        dg.Rows[i].Cells["Taka"].Value = drow["Taka"];
                        dg.Rows[i].Cells["Bank_Name"].Value = drow["Bank_Name"];
                        dg.Rows[i].Cells["Payment_Type"].Value = drow["Payment_Type"];
                        dg.Rows[i].Cells["Print_Status"].Value = drow["Print_Status"];
                        dg.Rows[i].Cells["Print"].Value = "Print";
                        dg.Rows[i].Cells["delete"].Value = "Delete";
                        i++;
                    }

                }




            }



        }
        public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
        {
            Hashtable hTable = new Hashtable();
            ArrayList duplicateList = new ArrayList();

            //Add list of all the unique item value to hashtable, which stores combination of key, value pair.
            //And add duplicate item value in arraylist.
            foreach (DataRow drow in dTable.Rows)
            {
                if (hTable.Contains(drow[colName]))
                    duplicateList.Add(drow);
                else
                    hTable.Add(drow[colName], string.Empty);
            }

            //Removing a list of duplicate items from datatable.
            foreach (DataRow dRow in duplicateList)
                dTable.Rows.Remove(dRow);

            //Datatable which contains unique records will be return as output.
            return dTable;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            string s = GenerateString();
            //if (s.Length > 32000)
            //{
            //    MessageBox.Show("Too Many Amount Change not possible at a time", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            //}



            //var k = new Bll().GetStatus(new payroll_bll().set(new MyClass.MyClass().MakeJson(new Dictionary<string, string> { { "tag", "15" }, { "p_increment", s } })));
            new BLL().GetStatus(new BLL().set(new MyClass.MyClass().MakeJson(new Dictionary<string, string> { { "tag", "3" }, { "p_Cheque_No", s.ToString() } })));

            //   new Bll().GetStatus(new payroll_bll().set(new MyClass.MyClass().MakeJson(new Dictionary<string, string> { { "tag", "99" }, { "p_increment", s } })));




            //if (k.Trim() != "Success")
            //{ MessageBox.Show(k, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            //MessageBox.Show(k, "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // btnNew.Enabled = true;


            dg.DataSource = null;
            dg.Rows.Clear();
        }

        private string GenerateString()
        {
            string s = string.Empty;
            foreach (DataGridViewRow r in dg.Rows)
            {
                if (r.Cells["CHK"].EditedFormattedValue.ToString() != null)
                {

                    //    Convert.ToDateTime(r["tDate"]).ToString("dd/MM/yyyy")

                    // effectDate=Convert.ToDateTime( r.Cells["EffectiveDate"]).ToString("dd/MM/yyyy");

                    //  DateTime date = Convert.ToDateTime( r.Cells["EffectiveDate"]);
                    //      effectDate.Value.ToString("dd/MM/yyyy");







                    s += r.Cells["SL"].EditedFormattedValue.ToString() + ","
                    + r.Cells["ChDate"].EditedFormattedValue.ToString().Trim() + ","
                    + r.Cells["Payee"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Cheque_Amount"].EditedFormattedValue.ToString() + ","

                    + r.Cells["Cheque_No"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Taka"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Bank_Name"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Payment_Type"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Print_Status"].EditedFormattedValue.ToString() + ","
                    + r.Cells["Cheque_Amount"].EditedFormattedValue.ToString() + ";";
                }

            }
            return s;
        }

        private void ckh_all_CheckedChanged(object sender, EventArgs e)
        {
            bool b = ckh_all.Checked;
            for (int i = 0; i < dg.Rows.Count; i++)
            {
                dg.Rows[i].Cells["CHK"].Value = b;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string txt = txtSearch.Text.Trim().ToUpper();
                if (txt.Length <= 0)
                {
                    dg.CurrentCell = null;
                    return;
                }
                for (int i = 0; i < dg.Rows.Count; i++)
                {

                    if (dg.Rows[i].Cells[search_col_index].EditedFormattedValue.ToString().ToUpper().Contains(txt))
                    {
                        dg.FirstDisplayedScrollingRowIndex = i;
                        dg.CurrentCell = dg.Rows[i].Cells[search_col_index];
                        return;
                    }
                }

            }
            catch { }
        }

        private void chk_Printed_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Printed.Checked == true)
            {

                Chk_not_Printed.Checked = false;

            }



            else
            {

            }
        }

        private void Chk_not_Printed_CheckedChanged(object sender, EventArgs e)
        {
            if (Chk_not_Printed.Checked == true)
            {

                chk_Printed.Checked = false;

            }



            else
            {

            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {


            var Print = "";


            Cursor.Current = Cursors.Default;


            //========================================= ALIM

            Cursor.Current = Cursors.WaitCursor;


            if (Chk_not_Printed.Checked)
            {
                Print = "0";
            }

            if (chk_Printed.Checked)
            {
                Print = "1";
            }




            dt_emp = new MyClass.MyClass().GetTable(new Dictionary<string, string> { { "tag", "4" }, { "p_Print", Print } });




            load_grid(dt_emp);




            Cursor.Current = Cursors.Default;
        }

        private void load_grid(DataTable dt)
        {
            try { dg.Rows.Clear(); }
            catch { }

            dg.AllowUserToAddRows = false;

            int i = 0;
            foreach (DataRow r in dt.Rows)
            {
                dg.Rows.Add(1);


                dg.Rows[i].Cells["SL"].Value = r["SL"];

                dg.Rows[i].Cells["ChDate"].Value = r["ChDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["ChDate"]).ToString("dd/MM/yyyy").ToString();
                dg.Rows[i].Cells["Payee"].Value = r["Payee"];
                dg.Rows[i].Cells["Cheque_Amount"].Value = r["Cheque_Amount"];
                dg.Rows[i].Cells["Cheque_No"].Value = r["Cheque_No"];
                dg.Rows[i].Cells["Taka"].Value = r["Taka"];
                dg.Rows[i].Cells["Bank_Name"].Value = r["Bank_Name"];
                dg.Rows[i].Cells["Payment_Type"].Value = r["Payment_Type"];
                dg.Rows[i].Cells["Print_Status"].Value = r["Print_Status"];
                dg.Rows[i].Cells["Print"].Value = "Print";
                dg.Rows[i].Cells["delete"].Value = "Delete";








                i++;
            }
            // getTotalAmount();
        }


    }
}
