using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;
namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frmDashBoard_Latest : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmDashBoard_Latest()
        {
            InitializeComponent();
        }
        public string strStoreType { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }
        public string strForm { get; set; }
        List<Billling> objBill;
        private void frmDashBoard_Load(object sender, EventArgs e)
        {
            this.Top = 50;
            this.Left = 0;
            cboStoreType.ValueMember = "stroreType";
            cboStoreType.DisplayMember = "stroreTypeTitle";
            cboStoreType.DataSource = accmSc.GetStrotetYpe();
            rdoGrnDateWise.Checked = true;
            FormatData(DG);
          
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().get_supplier_new());

          

            cboSupplier.DataSource = dt;
            cboSupplier.ValueMember = "suppid";
            cboSupplier.DisplayMember = "suppname";
              
         

          DataTable dtsp = new DataTable();
          dtsp = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetGRN_Status_New());

        cboStatus .ValueMember = "Status";
        cboStatus.DisplayMember = "StatusName";

        cboStatus.DataSource = new BindingSource(dtsp, null);


        if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
          {
              mGetBiiDetails(strStoreType, fdate, tDate, "0", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
          }
            
        }
        private void GridLoadData(DataTable dts)
        {
            if (dts.Rows.Count > 0)
            {

                int i = 0;
                foreach (DataRow r in dts.Rows)
                {

                    DG.Rows.Add(1);
                    DG.Rows[i].Cells[0].Value = r["supp_id"].ToString();
                    DG.Rows[i].Cells[1].Value = r["suppname"].ToString();
                    DG.Rows[i].Cells[2].Value = r["po_id"].ToString();
                    DG.Rows[i].Cells[3].Value = r["PO_DATE"].ToString();
                    DG.Rows[i].Cells[4].Value = r["mrr_id"].ToString();
                    DG.Rows[i].Cells[5].Value = r["MRR_DATE"].ToString();
                    DG.Rows[i].Cells[6].Value = r["billrefno"].ToString();
                    DG.Rows[i].Cells[7].Value = r["receiveddate"].ToString();
                    DG.Rows[i].Cells[8].Value = r["netamnt"].ToString();
                    DG.Rows[i].Cells[9].Value = r["taxamount"].ToString();
                    DG.Rows[i].Cells[10].Value = r["vatamount"].ToString();
                    DG.Rows[i].Cells[11].Value = r["FWTOACC_DATE"].ToString();
                    DG.Rows[i].Cells[12].Value = r["ACC_RECEIVED_DATE"].ToString();
                    DG.Rows[i].Cells[13].Value = r["returndate"].ToString();
                    DG.Rows[i].Cells[14].Value = r["SND_HEAD_OFC_DATE"].ToString();
                    DG.Rows[i].Cells[15].Value = r["PAYMENT_DATE"].ToString();

                    int status = Convert.ToInt32(r["bill_track"]);
                    if (status == 0)
                    {
                        DG.Rows[i].Cells[16].Value = "None";
                    }
                    if (status == 1)
                    {

                      
                       DG.Rows[i].Cells[16].Style.ForeColor = Color.Red;
                        DG.Rows[i].Cells[16].Value = "Forwaded to A/C";
                    }
                    if (status == 2)
                    {
                       
                       DG.Rows[i].Cells[16].Style.ForeColor = Color.Black;
                        DG.Rows[i].Cells[16].Value = "Receipt";
                    }
                    if (status == 3)
                    {
                      
                        DG.Rows[i].Cells[16].Style.ForeColor = Color.Black;
                        DG.Rows[i].Cells[16].Value = "Return";
                    }
                    if (status == 4)
                    {
                    
                        DG.Rows[i].Cells[16].Style.ForeColor = Color.Black;
                        DG.Rows[i].Cells[16].Value = "Payment";
                    }
                    if (status == 7)
                    {
                 
                        DG.Rows[i].Cells[16].Style.ForeColor = Color.Black;
                        DG.Rows[i].Cells[16].Value = "Head Office";
                    }
                    if (status == 8)
                    {
                    
                        DG.Rows[i].Cells[16].Style.ForeColor = Color.Black;
                        DG.Rows[i].Cells[16].Value = "Un-Paid";
                    }

                    i++;
                }
            }
        }
        private void mGetBiiDetails(string strStoreType, string fdate, string tDate, string call,string suppName,string cboStatus)
        {
            if (strStoreType == null)
            {
                strStoreType = "";
           }

            if (suppName == "" && cboStatus == "" && strStoreType == "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_New(strStoreType, fdate, tDate, call));
                DG.Rows.Clear();
                
                GridLoadData(dt);
              
            }
            if (suppName == "" && cboStatus == "" && strStoreType != "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_New(strStoreType, fdate, tDate, call));
                DG.Rows.Clear();

                GridLoadData(dt);

            }
            else if (suppName != "" && cboStatus == "" && strStoreType == "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_Supplier_New(strStoreType, fdate, tDate, call,suppName));
                DG.Rows.Clear();
                GridLoadData(dt);

            }
            else if (suppName == "" && cboStatus != "" && strStoreType == "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName,cboStatus));
                DG.Rows.Clear();
                GridLoadData(dt);

            }
            else if (suppName != "" && strStoreType != "" && cboStatus != "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName, cboStatus));
                DG.Rows.Clear();
                GridLoadData(dt);
            }
            else if (suppName == "" && strStoreType != "" && cboStatus != "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName, cboStatus));
                DG.Rows.Clear();
                GridLoadData(dt);
            }
            else if (suppName != "" && strStoreType != "" && cboStatus == "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName, cboStatus));
                DG.Rows.Clear();
                GridLoadData(dt);
            }
            else if (suppName != "" && strStoreType == "" && cboStatus != "")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName, cboStatus));
                DG.Rows.Clear();
                GridLoadData(dt);
            }
            //else if (suppName == "" && strStoreType != "" && cboStatus != "")
            //{
            //    DataTable dt = new DataTable();
            //    dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBiiList_SuppStatus_New(strStoreType, fdate, tDate, call, suppName, cboStatus));
            //    DG.Rows.Clear();
            //    GridLoadData(dt);
            //}
              

       
          




          

        }
  
        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 400, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("PO Date", "PO Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 200, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Received Date", "Bill Received Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax amount", "Tax Amount", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("VatAmount", "VatAmount", 95, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill Forword To A/C Date", "Bill Forword To A/C Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill A/C Received Date", "Bill A/C Received Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Return Date", "Bill Return Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Send To Head office Date", "Send To Head office Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Payment To Supp Date", "Payment To Supp Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Status", "Status", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            

        }

        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                    DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DataPropertyName = btext;
            col0.DefaultCellStyle.ForeColor = Color.Red;
            col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }
        private DataGridViewTextBoxColumn Create_Grid_Column(string pname, string htext, int cwidth, Boolean true_false, DataGridViewContentAlignment Align,
                                                         Boolean read_only)
        {
            DataGridViewTextBoxColumn col0 = new DataGridViewTextBoxColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.DefaultCellStyle.ForeColor = Color.Black;
            col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {

        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text == "--Select--" && cboStatus.Text == "--Select--")
            {
             
                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "1", cboSupplier.SelectedValue.ToString(),cboStatus.SelectedValue.ToString());
              
            }
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "1", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text == "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "2", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text == "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "3", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.DataSource != null && cboSupplier.DataSource!=null && cboStatus.DataSource != null )
            {
                if (cboStoreType.Text == "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
                {

                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "4", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

                }
              if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
               {
                 mGetBiiDetails(strStoreType, fdate, tDate, "0", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
               }
            
        


            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            if (grpBillReceivedSearch.Text == "Bill Received Wise Search")
            {
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "2", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "11", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "12", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "15", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "14", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "13", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "16", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "17", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
           
           
            
            }
            if (grpBillReceivedSearch.Text == "GRN Wise Search")
            {
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "3", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "10", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }



                if (cboStoreType.Text == "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "18", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "19", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "20", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text != "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "21", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text != "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "22", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
                if (cboStoreType.Text != "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), dteFdate.Value.ToShortDateString(), dteTDate.Value.ToShortDateString(), "23", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }
              
            }
                
      
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
         
        }


        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;

            if (lblSearch.Text.ToString().Substring(0, 1) == "G")
            {

                query = tests.Where(x => x.GmrNo.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "P")
            {
                query = tests.Where(x => x.PoNo.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }

            else
            {
                query = tests.Where(x => x.VendorName.Trim().Contains(searchString.Trim()));
            }



            DG.Rows.Clear();
            int i = 0;
            int j = 0;
            j = query.Count();
            if (j > 0)
            {
                try
                {

                    DG.Rows.Add(j);
                    foreach (Billling inv in query)
                    {
                        DG[0, i].Value = inv.GmrNo;
                        DG[1, i].Value = inv.PoNo;
                        DG[2, i].Value = inv.VendorId;
                        DG[3, i].Value = inv.VendorName;
                        DG[4, i].Value = inv.PoDate;
                        DG[5, i].Value = inv.BillAmount;
                        if (strForm == "B")
                        {
                            DG[6, i].Value = "Go";
                        }
                        else
                        {
                            DG[6, i].Value = "Approved";
                        }
                        DG[7, i].Value = inv.intstatus;
                        DG[8, i].Value = inv.BillUniqueKey;

                        if (inv.intstatus == 0)
                        {
                            DG[9, i].Value = "None";
                        }
                        else if (inv.intstatus == 1)
                        {
                            DG[9, i].Style.BackColor = Color.White;
                         
                            DG[9, i].Value = "Forwaded to A/C";
                        }
                        else if (inv.intstatus == 2)
                        {
                            DG[9, i].Value = "Receipt";
                        }
                        else if (inv.intstatus == 3)
                        {
                         
                            DG[9, i].Style.ForeColor = Color.Red;
                            DG[9, i].Value = "Return";
                        }
                        else if (inv.intstatus == 4)
                        {
                            DG[9, i].Value = "Payment";
                        
                            DG[9, i].Style.ForeColor = Color.Green;
                        }
                        else if (inv.intstatus == 7)
                        {
                            DG[9, i].Value = "Head Office";
                          
                            DG[9, i].Style.ForeColor = Color.Blue;
                        }
                        else if (inv.intstatus == 8)
                        {
                            DG[9, i].Value = "Un-Paid";
                        }

                       
                            if (i % 2 == 0)
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                            }
                            else
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                            }
                    
                        i = i + 1;

                    }
                    DG.AllowUserToAddRows = false;


                }

                catch (Exception ex)
                {

                }
            }

        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                lblSearch.Text = "GMR No.:";
            }
            else if (e.ColumnIndex == 1)
            {
                lblSearch.Text = "PO No.:";
            }
            else if (e.ColumnIndex == 3)
            {
                lblSearch.Text = "Supplier Name";
            }

            txtSearch.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_ChangeUICues(object sender, UICuesEventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            grpBillReceivedSearch.Visible = true;
            grpBillReceivedSearch.Text = "Bill Received Wise Search";
        }

        private void rdoGrnDateWise_CheckedChanged(object sender, EventArgs e)
        {
            grpBillReceivedSearch.Visible = true;
            grpBillReceivedSearch.Text = "GRN Wise Search";
        }

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboSupplier.Text != "--Select--" && cboStatus.Text == "--Select--" && cboStoreType.Text == "--Select--")
            {
                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "0", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
            }
            //else
            //{
            //    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "1", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
            //}
          
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "1", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
           
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text == "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "3", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.DataSource != null && cboSupplier.DataSource != null && cboStatus.DataSource != null)
            {
                if (cboStoreType.Text == "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
                {

                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "4", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

                }
            }
            if (cboStoreType.DataSource != null && cboSupplier.DataSource != null && cboStatus.DataSource != null)
            {
                if (cboStoreType.Text != "--Select--" && cboSupplier.Text == "--Select--" && cboStatus.Text != "--Select--")
                {

                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "2", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "0", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }

            }


        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
          

            if (cboStoreType.Text == "--Select--" && cboSupplier.Text == "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "25", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
          
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "1", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.Text != "--Select--" && cboSupplier.Text == "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "2", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            ///

            if (cboStoreType.Text == "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text != "--Select--")
            {

                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "4", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());

            }
            if (cboStoreType.DataSource != null && cboSupplier.DataSource != null && cboStatus.DataSource != null)
            {
                if (cboStoreType.Text != "--Select--" && cboSupplier.Text != "--Select--" && cboStatus.Text == "--Select--")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "3", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                 

                }
                if (cboStoreType.Text == "--Select--" && cboStatus.Text == "--Select--" && cboSupplier.Text == "--Select--")
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "0", cboSupplier.SelectedValue.ToString(), cboStatus.SelectedValue.ToString());
                }

            }

         
          

        }

        private void DG_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "None")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.Bisque;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Forwaded to A/C")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.LightCyan;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Receipt")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Payment")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Head Office")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.LightSalmon;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Un-Paid")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.Khaki;
                }
                if (DG.Rows[e.RowIndex].Cells[16].Value.ToString() == "Return")
                {
                    DataGridViewRow row = DG.Rows[e.RowIndex];
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                }
            }
            catch
            {

            }
           
        }

    }
}
