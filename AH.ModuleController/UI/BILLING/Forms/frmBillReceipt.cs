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
using AH.ModuleController.UI.INVMS;


namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frmBillReceipt : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public string strStoreType { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }

        List<Billling> objBill;
        private const string mcGROUP_PREFIX = "G_";
        public frmBillReceipt()
        {
            InitializeComponent();
        }

        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                 DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.Blue;
            col0.DefaultCellStyle.BackColor = Color.Gray;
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
        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 100, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 280, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Date", "Bill Date", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 135, false, DataGridViewContentAlignment.TopLeft, true));//false

            DG.Columns.Add(Create_Grid_Column("Remarks", "Remarks", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Status", "Sttaus", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Receipt", "Receipt", "Receipt", 130, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Receipt Date", "Receipt Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_button("Return", "Return", "Return", 70, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Return Date", "Return Date", 120, true, DataGridViewContentAlignment.TopLeft, false));//false
            //DG.Columns.Add(Create_Grid_Column("Return Back Date", "Return Back Date", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Return Remarks", "Return Remarks", 100, true, DataGridViewContentAlignment.TopLeft, false));//false

            DG.Columns.Add(CreateChkBxGrd("(V)Inclusive", "(V)Inclusive", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));
            DG.Columns.Add(CreateChkBxGrd("(T)Inclusive", "(T)Inclusive", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));

            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 135, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax(%)", "Tax(%)", 60, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax amount", "Tax Amount", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("vat(%)", "vat (%)", 60, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("VatAmount", "VatAmount", 95, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_button("Cal", "Cal", "Cal", 40, true, DataGridViewContentAlignment.TopCenter, true));

            DG.Columns.Add(Create_Grid_Column("vat", "vat", 135, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax", "Tax", 135, false, DataGridViewContentAlignment.TopLeft, true));//false
        }

        private DataGridViewCheckBoxColumn CreateChkBxGrd(string pname, string htext, int cwidth, Boolean visibility, DataGridViewContentAlignment Algin, bool IsReadOnly, bool Isfrozen, string columnType)
        {
            DataGridViewCheckBoxColumn Ckbox = new DataGridViewCheckBoxColumn();
            Ckbox.DataPropertyName = pname;
            Ckbox.HeaderText = htext;
            Ckbox.Name = pname;
            Ckbox.DefaultCellStyle.ForeColor = Color.Black;
            Ckbox.DefaultCellStyle.BackColor = Color.White;
            Ckbox.Visible = visibility;
            Ckbox.DefaultCellStyle.Alignment = Algin;
            Ckbox.Width = cwidth - 1;
            Ckbox.ReadOnly = IsReadOnly;
            Ckbox.Frozen = Isfrozen;
            return Ckbox;

        }
        private void frmBillReceipt_Load(object sender, EventArgs e)
        {
            FormatData(DG);
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "1");
            }
            else if (radPharmacy.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "1.1");
            }
            else
            {
                OthersBillDetails(strStoreType, fdate, tDate, "1");
            }
        }

        private void OthersBillDetails(string strStoreType, string fdate, string tDate, string call)
        {

          //  try { DG.DataSource = null; }
          //  catch { }
          //  DataTable dt = new DataTable();
          //  dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "360" }});
          //  if (dt.Rows.Count == 0) { return; }
          //  dv = new DataView(dt);
          //  dg.DataSource = dv;
          ////  DGLedger.DataSource = dv;
          // // b.emp_id l_code, b.FIRST_NAME||' '|| b.MIDDLE_NAME|| ' '|| b.LAST_NAME l_name, b.emp_id codeallocation
          //  for (int i = 0; i < dt.Columns.Count; i++)
          //  {

          //      if (dg.Columns[i].Name.ToUpper() == "L_CODE") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Id"; dg.Columns[i].Width = 90; continue; }

          //      if (dg.Columns[i].Name.ToUpper() == "L_NAME") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Name"; dg.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
          //      if (dg.Columns[i].Name.ToUpper() == "CODEALLOCATION") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Vendor Id"; dg.Columns[i].Visible = false; dg.Columns[i].Width = 90; continue; }
          //   // codeallocation
              
          //  }

          









            int i = 0;
            DG.Rows.Clear();
            objBill = accmSc.GetOthersBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {

                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[7, i].Value = inv.dblCertifyAmnt;

                    DG[9, i].Value = inv.strReceivedStatus;

                    DG[10, i].Value = "Receipt";
                    DG[12, i].Value = "Return";

                    //DG[6, i].Value = "Receipt";
                    //DG[7, i].Value = inv.intstatus;
                    DG[8, i].Value = inv.BillUniqueKey;

                    if (inv.strReceiveddate != "")
                    {
                        DG[11, i].Value = inv.strReceiveddate;
                    }
                    else
                    {
                        DG[11, i].Value = "";
                    }

                    if (inv.strReturndate != "")
                    {
                        DG[13, i].Value = inv.strReturndate;
                    }
                    else
                    {
                        DG[13, i].Value = "";
                    }

                    if (inv.strReturnBackdate != "")
                    {
                        DG[14, i].Value = inv.strReturnBackdate;
                    }
                    else
                    {
                        DG[14, i].Value = "";
                    }

                    if (inv.intVatInclusive == 1)
                    {
                        Convert.ToBoolean(DG[15, i].Value = true);
                        DG[23, i].Value = 1;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[15, i].Value = false);
                        DG[23, i].Value = 0;
                    }
                    if (inv.intTaxInclusive == 1)
                    {
                        Convert.ToBoolean(DG[16, i].Value = true);
                        DG[24, i].Value = 1;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[16, i].Value = false);
                        DG[24, i].Value = 0;
                    }

                    DG[17, i].Value = inv.dblCertifyAmnt;
                    DG[18, i].Value = inv.dblTaxPer;
                    DG[19, i].Value = inv.dblTaxAmount;
                    DG[20, i].Value = inv.dblVatPer;
                    DG[21, i].Value = inv.dblVatAmount;

                    DG[22, i].Value = "Cal.";
                    DG[22, i].Style.BackColor = Color.Gray;
                    DG[22, i].Style.ForeColor = Color.Yellow;
                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Blue;
                        DG[10, i].Style.BackColor = Color.Violet;
                        DG[12, i].Style.BackColor = Color.PaleGreen;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                DG.AllowUserToAddRows = false;

            }

        }


        private void mGetBiiDetails(string strStoreType, string fdate, string tDate, string call)
        {
            int i = 0;
            DG.Rows.Clear();
            objBill = accmSc.GetBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {
               
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[7, i].Value = inv.dblCertifyAmnt;
                    
                    DG[9, i].Value = inv.strReceivedStatus;

                    DG[10, i].Value = "Receipt";
                    DG[12, i].Value = "Return";
                    
                    //DG[6, i].Value = "Receipt";
                    //DG[7, i].Value = inv.intstatus;
                    DG[8, i].Value = inv.BillUniqueKey;
                    
                  if (inv.strReceiveddate !="")
                  {
                      DG[11, i].Value = inv.strReceiveddate;
                  }
                  else
                  {
                      DG[11, i].Value = "";
                  }

                  if (inv.strReturndate != "")
                  {
                      DG[13, i].Value = inv.strReturndate;
                  }
                  else
                  {
                      DG[13, i].Value = "";
                  }

                  if (inv.strReturnBackdate != "")
                  {
                      DG[14, i].Value = inv.strReturnBackdate;
                  }
                  else
                  {
                      DG[14, i].Value = "";
                  }

                    if (inv.intVatInclusive == 1)
                    {
                        Convert.ToBoolean(DG[15, i].Value = true);
                        DG[23, i].Value = 1;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[15, i].Value = false);
                        DG[23, i].Value = 0;
                    }
                    if (inv.intTaxInclusive == 1)
                    {
                        Convert.ToBoolean(DG[16, i].Value = true);
                        DG[24, i].Value = 1;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[16, i].Value = false);
                        DG[24, i].Value = 0;
                    }

                    DG[17, i].Value = inv.dblCertifyAmnt;
                    DG[18, i].Value = inv.dblTaxPer;
                    DG[19, i].Value = inv.dblTaxAmount;
                    DG[20, i].Value = inv.dblVatPer;
                    DG[21, i].Value = inv.dblVatAmount;

                    DG[22, i].Value = "Cal.";
                    DG[22, i].Style.BackColor = Color.Gray;
                    DG[22, i].Style.ForeColor = Color.Yellow ;
                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Blue;
                        DG[10, i].Style.BackColor = Color.Violet;
                        DG[12, i].Style.BackColor = Color.PaleGreen;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                DG.AllowUserToAddRows = false;

            }

        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
           
           SearchListViewCode(objBill, txtSearch.Text);
           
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
                query = tests.Where(x => x.VendorName.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }



            DG.Rows.Clear();
            int i = 0;
            //int j = 0;
            //j = query.Count();
            //if (j > 0)
            //{
                try
                {


                    foreach (Billling inv in query)
                    {
                        DG.Rows.Add(1);
                        DG[0, i].Value = inv.GmrNo;
                        DG[1, i].Value = inv.PoNo;
                        DG[2, i].Value = inv.VendorId;
                        DG[3, i].Value = inv.VendorName;
                        DG[4, i].Value = inv.PoDate;
                        DG[7, i].Value = inv.dblCertifyAmnt;

                        DG[9, i].Value = inv.strReceivedStatus;

                        DG[10, i].Value = "Receipt";
                        DG[12, i].Value = "Return";

                        //DG[6, i].Value = "Receipt";
                        //DG[7, i].Value = inv.intstatus;
                        DG[8, i].Value = inv.BillUniqueKey;
                        if (inv.strReceiveddate != "")
                        {
                            DG[11, i].Value = inv.strReceiveddate;
                        }
                        else
                        {
                            DG[11, i].Value = "";
                        }

                        if (inv.strReturndate != "")
                        {
                            DG[13, i].Value = inv.strReturndate;
                        }
                        else
                        {
                            DG[13, i].Value = "";
                        }

                        if (inv.strReturnBackdate != "")
                        {
                            DG[14, i].Value = inv.strReturnBackdate;
                        }
                        else
                        {
                            DG[14, i].Value = "";
                        }

                        if (inv.intVatInclusive == 1)
                        {
                            Convert.ToBoolean(DG[15, i].Value = true);
                            DG[23, i].Value = 1;
                        }
                        else
                        {
                            Convert.ToBoolean(DG[15, i].Value = false);
                            DG[23, i].Value = 0;
                        }
                        if (inv.intTaxInclusive == 1)
                        {
                            Convert.ToBoolean(DG[16, i].Value = true);
                            DG[24, i].Value = 1;
                        }
                        else
                        {
                            Convert.ToBoolean(DG[16, i].Value = false);
                            DG[24, i].Value = 0;
                        }
                        DG[17, i].Value = inv.dblCertifyAmnt;
                        //DG[18, i].Value = 0;
                        //DG[19, i].Value = 0;
                        //DG[20, i].Value = 0;
                        //DG[21, i].Value = 0;

                        DG[17, i].Value = inv.dblCertifyAmnt;
                        DG[18, i].Value = inv.dblTaxPer;
                        DG[19, i].Value = inv.dblTaxAmount;
                        DG[20, i].Value = inv.dblVatPer;
                        DG[21, i].Value = inv.dblVatAmount;

                        DG[22, i].Value = "Cal.";
                        DG[22, i].Style.BackColor = Color.Gray;
                        DG[22, i].Style.ForeColor = Color.Yellow;
                        if (inv.intstatus == 0)
                        {
                            if (i % 2 == 0)
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                            }
                            else
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                            }
                            DG[9, i].Style.ForeColor = Color.Blue;
                            DG[10, i].Style.BackColor = Color.Violet;
                            DG[12, i].Style.BackColor = Color.PaleGreen;
                        }
                        else
                        {

                            DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                        }

                        //DG[8, i].Style.BackColor = Color.Yellow;
                        i = i + 1;

                    }
                    DG.AllowUserToAddRows = false;


                }

                catch (Exception ex)
                {

                }
            //}

        }

        private void SearchListViewCodeStatus(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;


            query = tests.Where(x => x.strReceivedStatus.Trim().Contains(searchString.Trim()));
           


            DG.Rows.Clear();
            int i = 0;
            //int j = 0;
            //j = query.Count();
            //if (j > 0)
            //{
            try
            {


                foreach (Billling inv in query)
                {
                   
                    DG.Rows.Add(1);
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[7, i].Value = inv.dblCertifyAmnt;

                    DG[9, i].Value = inv.strReceivedStatus;

                    DG[10, i].Value = "Receipt";
                    DG[12, i].Value = "Return";

                    //DG[6, i].Value = "Receipt";
                    //DG[7, i].Value = inv.intstatus;
                    DG[8, i].Value = inv.BillUniqueKey;
                    if (inv.strReceiveddate != "")
                    {
                        DG[11, i].Value = inv.strReceiveddate;
                    }
                    else
                    {
                        DG[11, i].Value = "";
                    }

                    if (inv.strReturndate != "")
                    {
                        DG[13, i].Value = inv.strReturndate;
                    }
                    else
                    {
                        DG[13, i].Value = "";
                    }

                    if (inv.strReturnBackdate != "")
                    {
                        DG[14, i].Value = inv.strReturnBackdate;
                    }
                    else
                    {
                        DG[14, i].Value = "";
                    }

                    if (inv.intVatInclusive == 1)
                    {
                        Convert.ToBoolean(DG[15, i].Value = true);
                        DG[23, i].Value = 1;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[15, i].Value = false);
                        DG[23, i].Value = 0;
                    }
                    if (inv.intTaxInclusive == 1)
                    {
                        Convert.ToBoolean(DG[16, i].Value = true);
                        DG[24, i].Value = 0;
                    }
                    else
                    {
                        Convert.ToBoolean(DG[16, i].Value = false);
                        DG[24, i].Value = 1;
                    }
                    //DG[17, i].Value = inv.dblCertifyAmnt;
                    //DG[18, i].Value = 0;
                    //DG[19, i].Value = 0;
                    //DG[20, i].Value = 0;
                    //DG[21, i].Value = 0;
                    DG[17, i].Value = inv.dblCertifyAmnt;
                    DG[18, i].Value = inv.dblTaxPer;
                    DG[19, i].Value = inv.dblTaxAmount;
                    DG[20, i].Value = inv.dblVatPer;
                    DG[21, i].Value = inv.dblVatAmount;

                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Blue;
                        DG[10, i].Style.BackColor = Color.Red;
                        DG[12, i].Style.BackColor = Color.Magenta;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }
                    

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                
                DG.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }
            //}

        }

        private void SearchListViewCodeStatusReceived(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;


            query = tests.Where(x => x.strReceivedStatus.Trim().Contains(searchString.Trim()));



            DG.Rows.Clear();
            int i = 0;
            //int j = 0;
            //j = query.Count();
            //if (j > 0)
            //{
            try
            {


                foreach (Billling inv in query)
                {
                    if (inv.strReceivedStatus == "Received")
                    {
                        DG.Rows.Add(1);
                        DG[0, i].Value = inv.GmrNo;
                        DG[1, i].Value = inv.PoNo;
                        DG[2, i].Value = inv.VendorId;
                        DG[3, i].Value = inv.VendorName;
                        DG[4, i].Value = inv.PoDate;
                        DG[7, i].Value = inv.dblCertifyAmnt;

                        DG[9, i].Value = inv.strReceivedStatus;

                        DG[10, i].Value = "Receipt";
                        DG[12, i].Value = "Return";

                        //DG[6, i].Value = "Receipt";
                        //DG[7, i].Value = inv.intstatus;
                        DG[8, i].Value = inv.BillUniqueKey;
                        if (inv.strReceiveddate != "")
                        {
                            DG[11, i].Value = inv.strReceiveddate;
                        }
                        else
                        {
                            DG[11, i].Value = "";
                        }

                        if (inv.strReturndate != "")
                        {
                            DG[13, i].Value = inv.strReturndate;
                        }
                        else
                        {
                            DG[13, i].Value = "";
                        }

                        if (inv.strReturnBackdate != "")
                        {
                            DG[14, i].Value = inv.strReturnBackdate;
                        }
                        else
                        {
                            DG[14, i].Value = "";
                        }

                        if (inv.intVatInclusive == 1)
                        {
                            Convert.ToBoolean(DG[15, i].Value = true);
                            DG[23, i].Value = 1;
                        }
                        else
                        {
                            Convert.ToBoolean(DG[15, i].Value = false);
                            DG[23, i].Value = 0;
                        }
                        if (inv.intTaxInclusive == 1)
                        {
                            Convert.ToBoolean(DG[16, i].Value = true);
                            DG[24, i].Value = 0;
                        }
                        else
                        {
                            Convert.ToBoolean(DG[16, i].Value = false);
                            DG[24, i].Value = 1;
                        }
                        //DG[17, i].Value = inv.dblCertifyAmnt;
                        //DG[18, i].Value = 0;
                        //DG[19, i].Value = 0;
                        //DG[20, i].Value = 0;
                        //DG[21, i].Value = 0;
                        DG[17, i].Value = inv.dblCertifyAmnt;
                        DG[18, i].Value = inv.dblTaxPer;
                        DG[19, i].Value = inv.dblTaxAmount;
                        DG[20, i].Value = inv.dblVatPer;
                        DG[21, i].Value = inv.dblVatAmount;

                        if (inv.intstatus == 0)
                        {
                            if (i % 2 == 0)
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                            }
                            else
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                            }
                            DG[9, i].Style.ForeColor = Color.Blue;
                            DG[10, i].Style.BackColor = Color.Red;
                            DG[12, i].Style.BackColor = Color.Magenta;
                        }
                        else
                        {

                            DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                        }


                        //DG[8, i].Style.BackColor = Color.Yellow;
                        i = i + 1;

                    }
                }
                DG.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }
            //}

        }
        private Billling PopulateBilling()
        {
            Billling objgroups = new Billling();
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objgroups.EntryParameter = ep;
            return objgroups;
        }
        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            double dblTaxPer = 0, dbpTaxAmount = 0, dblVatPer = 0, dblvatAmount = 0, dblnetAmount = 0;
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
           else if (e.ColumnIndex == 10)
            {
               string strBillRefNo="",strgmrNo="",strPoNo="",strReceivedDate;
             
                   //=DG[8,e.RowIndex].Value.ToString();
               strgmrNo = DG[0, e.RowIndex].Value.ToString();
               strPoNo = DG[1, e.RowIndex].Value.ToString();
               strBillRefNo = DG[8, e.RowIndex].Value.ToString();

               if (Convert.ToBoolean(DG[16, e.RowIndex].Value = true))
               {
                   dblTaxPer = Convert.ToDouble(DG[18, e.RowIndex].Value.ToString());
                   dbpTaxAmount = Convert.ToDouble(DG[19, e.RowIndex].Value.ToString());
               }
               else
               {
                   dblTaxPer = 0;
                   dbpTaxAmount = 0;
               }
               if  (Convert.ToBoolean(DG[15, e.RowIndex].Value = true))
               {
                    dblVatPer = Convert.ToDouble(DG[20, e.RowIndex].Value.ToString());
                    dblvatAmount = Convert.ToDouble(DG[21, e.RowIndex].Value.ToString());
               }
               else
                {
                    dblVatPer = 0;
                    dblvatAmount=0;
                }
               double dblBillAmtNew = Convert.ToDouble(DG.Rows[e.RowIndex].Cells[17].Value.ToString());
               txtNetAmount.Text = Math.Round((dblBillAmtNew - (Convert.ToDouble(DG.Rows[e.RowIndex].Cells[19].Value) + Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value))), 0).ToString();
               if (txtNetAmount.Text != "")
               {
                   dblnetAmount = Convert.ToDouble(txtNetAmount.Text);
               }
               else
               {
                   dblnetAmount = 0;
               }

               if (DG[11, e.RowIndex].Value != null)
               {
                   strReceivedDate = DG[11, e.RowIndex].Value.ToString();
               }
               else
               {
                   strReceivedDate = "";
               }

               if (strReceivedDate =="")
               {
                   MessageBox.Show("Receipt Date Cannot be Empty");
                   return ;
               }


               Billling objBill = this.PopulateBilling();
               short i = accmSc.UpdateApproved(strBillRefNo, strgmrNo, strPoNo, 1, strReceivedDate, "", dblTaxPer, 
                                                dbpTaxAmount, dblVatPer, dblvatAmount, dblnetAmount,"", objBill);

               if (i==1)
               {
                  MessageBox.Show("Receipt Successfully...");
                  //DG.Rows.RemoveAt(Convert.ToInt16(e.RowIndex));
                  //mGetBiiDetails(strStoreType, fdate, tDate, "1");
                  txtNetAmount.Text = "0";
                  txtVatPer.Text = "0";
                  txttaxPer.Text = "0";
                  return ;
               }
               
            }
            else if (e.ColumnIndex == 12)
            {
                string strBillRefNo = "", strgmrNo = "", strPoNo = "", strReturnDate,strReturnRemarks="";
                //=DG[8,e.RowIndex].Value.ToString();

                if (DG[13, e.RowIndex].Value ==null)
                {
                    MessageBox.Show("Return Date Cannot be Empty");
                    return ;
                }
                if (DG[13, e.RowIndex].Value == "")
                {
                    MessageBox.Show("Return Date Cannot be Empty");
                    return;
                }
                strgmrNo = DG[0, e.RowIndex].Value.ToString();
                strPoNo = DG[1, e.RowIndex].Value.ToString();
                strBillRefNo = DG[8, e.RowIndex].Value.ToString();
                strReturnDate = DG[13, e.RowIndex].Value.ToString();
                strReturnRemarks = DG[14, e.RowIndex].Value.ToString();

                Billling objBill = this.PopulateBilling();
                short i = accmSc.UpdateApproved(strBillRefNo, strgmrNo, strPoNo, 2, "", strReturnDate, dblTaxPer,
                                                dbpTaxAmount, dblVatPer, dblvatAmount, dblnetAmount, strReturnRemarks, objBill);

                if (i == 1)
                {
                    MessageBox.Show("Return Successfully...");
                    //DG.Rows.RemoveAt(Convert.ToInt16(e.RowIndex));
                    //mGetBiiDetails(strStoreType, fdate, tDate, "1");
                    return;
                }

            }

            else if (e.ColumnIndex == 22)
            {
                btnClear.PerformClick();
                int intModule;
                if (radPharmacy.Checked==true)
                {
                    intModule = 0;
                }
                else
                {
                    intModule = 1;
                }
                grpSup.Text = DG.Rows[e.RowIndex].Cells[3].Value.ToString();
                string strSuppcode = DG.Rows[e.RowIndex].Cells[2].Value.ToString();
                int intTax, intvat;
                double dblBillAmount = Convert.ToDouble(DG.Rows[e.RowIndex].Cells[17].Value.ToString());
                intvat =Convert.ToInt16(DG.Rows[e.RowIndex].Cells[23].Value);
                intTax = Convert.ToInt16(DG.Rows[e.RowIndex].Cells[24].Value);

                List<ContractorType> objCon1 = accmSc.DisplayContractorType("tax", strSuppcode, intModule).ToList();
                
                if (objCon1.Count > 0)
                {

                    foreach (ContractorType obgCon in objCon1)
                    {
                        if (dblBillAmount >= obgCon.dblFrange && dblBillAmount <= obgCon.dblTrange)
                        {

                            if (intTax == 1)
                            {

                            txttaxPer.Text = obgCon.dbTaxlPercenatge.ToString();
                            List<ContractorType> objCon2 = accmSc.DisplayContractorType("Individualtax", strSuppcode, intModule).ToList();
                            if (objCon2.Count > 0)
                            {
                                foreach (ContractorType obgIntax in objCon2)
                                {
                                    if (obgIntax.dbTaxlPercenatge != 0)
                                    {
                                        txttaxPer.Text = obgIntax.dbTaxlPercenatge.ToString();
                                        obgCon.dbTaxlPercenatge = Convert.ToDouble(txttaxPer.Text);

                                        txtVatPer.Text = obgIntax.dblVatPercenatge.ToString();
                                        obgCon.dblVatPercenatge = Convert.ToDouble(txtVatPer.Text);
                                    }
                                }
                                //}

                                DG.Rows[e.RowIndex].Cells[18].Value = obgCon.dbTaxlPercenatge;
                                DG.Rows[e.RowIndex].Cells[19].Value = (dblBillAmount * (obgCon.dbTaxlPercenatge / 100));
                                //if (intvat == 1)
                                //{
                                //    DG.Rows[e.RowIndex].Cells[21].Value = ((dblBillAmount / 105));
                                //    DG.Rows[e.RowIndex].Cells[21].Value = Math.Round(Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value) * (obgCon.dblVatPercenatge), 0);
                                //    //DG.Rows[e.RowIndex].Cells[21].Value = (dblBillAmount * (obgCon.dblVatPercenatge / 100));
                                //    DG.Rows[e.RowIndex].Cells[19].Value = dblBillAmount - Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value);
                                //    DG.Rows[e.RowIndex].Cells[19].Value = Math.Round(((Convert.ToDouble(DG.Rows[e.RowIndex].Cells[19].Value) * (obgCon.dbTaxlPercenatge))) / 100, 0);
                                //}
                                //else
                                //{
                                //    //DG.Rows[e.RowIndex].Cells[18].Value = obgCon.dbTaxlPercenatge;
                                //    //DG.Rows[e.RowIndex].Cells[19].Value = (dblBillAmount * (obgCon.dbTaxlPercenatge / 100));
                            }



                            }
                            else
                            {
                                txttaxPer.Text = "0";
                                DG.Rows[e.RowIndex].Cells[18].Value = 0;
                                DG.Rows[e.RowIndex].Cells[19].Value = 0;

                            }

                            if (intvat == 1)
                            {
                                DG.Rows[e.RowIndex].Cells[19].Value = 0;

                                txtVatPer.Text = obgCon.dblVatPercenatge.ToString();
                                DG.Rows[e.RowIndex].Cells[20].Value = obgCon.dblVatPercenatge;
                                // From Aloke
                                DG.Rows[e.RowIndex].Cells[21].Value = ((dblBillAmount / (100 + obgCon.dblVatPercenatge)));
                                DG.Rows[e.RowIndex].Cells[21].Value = Math.Round(Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value) * (obgCon.dblVatPercenatge), 0);
                                //DG.Rows[e.RowIndex].Cells[21].Value = (dblBillAmount * (obgCon.dblVatPercenatge / 100));
                                DG.Rows[e.RowIndex].Cells[19].Value = dblBillAmount - Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value);
                                DG.Rows[e.RowIndex].Cells[19].Value = Math.Round(((Convert.ToDouble(DG.Rows[e.RowIndex].Cells[19].Value) * (obgCon.dbTaxlPercenatge))) / 100, 0);

                            }
                            else
                            {
                                txtVatPer.Text = "0";
                                DG.Rows[e.RowIndex].Cells[20].Value = 0;
                                DG.Rows[e.RowIndex].Cells[21].Value = 0;
                            }

                            // if (intvat == 0)
                            //{
                            //      txtNetAmount.Text = ((dblBillAmount - Convert.ToDouble(DG.Rows[e.RowIndex].Cells[19].Value)) + Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value)).ToString();
                            //}
                            //else
                            //{
                                txtNetAmount.Text = Math.Round((dblBillAmount - (Convert.ToDouble(DG.Rows[e.RowIndex].Cells[19].Value) + Convert.ToDouble(DG.Rows[e.RowIndex].Cells[21].Value))),0).ToString();
                            //}

                        }
                    }

                }
            }


        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            mGetBiiDetails(strStoreType, dteFdate.Text, dteTDate.Text, "5");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNetAmount.Text = "";
            txttaxPer.Text = "";
            txtVatPer.Text = "";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void radPharmacy_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtSearch.Focus();
            mGetBiiDetails(strStoreType, fdate, tDate, "1.1");
          }

        private void radInventory_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtSearch.Focus();
            mGetBiiDetails(strStoreType, fdate, tDate, "1");
        }

        private void radPharmacy_CheckedChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReferesh_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "1");
            }
            else
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "1.1");
            }
        }

        private void radInventory_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void btnReceiptList_Click(object sender, EventArgs e)
        {
            SearchListViewCodeStatusReceived(objBill, "Received");
        }

        private void btnNotReceipt_Click(object sender, EventArgs e)
        {
            SearchListViewCodeStatus(objBill, "Not Received");
        }

        private void btnNotReturn_Click(object sender, EventArgs e)
        {
            SearchListViewCodeStatus(objBill, "Return");
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rdoOthers_CheckedChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
        }

        private void rdoOthers_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtSearch.Focus();
            OthersBillDetails(strStoreType, fdate, tDate, "1");
        }

       









    }
}
