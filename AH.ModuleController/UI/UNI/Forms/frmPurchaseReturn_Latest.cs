using AH.DUtility;
using AH.ModuleController.UI.InvMS.Reports.Viewer;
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
    public partial class frmPurchaseReturn_Latest : Form
    {
        private UUL.ControlFrame.Controls.TabControl bTab;
        private bool Flag = false;
        private DataTable _row = new DataTable(), dts = new DataTable();
        private DataView _dv = new DataView();
        private string central_wh_id = "0061";
        private string GRN_NO = string.Empty;


        public frmPurchaseReturn_Latest()
        {
            InitializeComponent();
        }
        public frmPurchaseReturn_Latest(UUL.ControlFrame.Controls.TabControl TB)
        {
            InitializeComponent();
            p_product.Location = new System.Drawing.Point(3, 3);
            p_product.Size = new System.Drawing.Size(1086, 453);
            LoadBatchPanel.Location = new System.Drawing.Point(273, 0);
            LoadBatchPanel.Size=new Size(651, 344);
            this.bTab = TB;
        }
       
        //////////////////////##########################


        private void frmNagativeAdjust_Load(object sender, EventArgs e)
        {

           
            Flag = false;
            dts = GenerateTable();
            dg.Columns["cost"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            LoadCombo();
            Flag = true;
       
        }

        private void Set_total()
        {
            double d = 0;
            foreach (DataGridViewRow r in dg.Rows)
            {
                try { d += double.Parse(r.Cells["cost"].EditedFormattedValue.ToString() == "" ? "0" : r.Cells["cost"].EditedFormattedValue.ToString()); }
                catch { }
            }
            lb_total.Text = d.ToString("f2");
          
        }



        private void Load_Grid(DataView dv)
        {
            try { dg_search.Rows.Clear(); dg_search.Columns.Clear(); }
            catch { }
         

            dg_search.DataSource = _dv;

            for (int i = 0; i < dg_search.Columns.Count; i++)
            {
                if (dg_search.Columns[i].Name.ToUpper() == "CODE") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Code"; dg_search.Columns[i].Width = 80; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "INAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Item Name"; dg_search.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "GNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Group Name"; dg_search.Columns[i].Width = 180; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "UNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Unit"; dg_search.Columns[i].Width = 60; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "TNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Type"; dg_search.Columns[i].Width = 90; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "CNAME") { dg_search.Columns[i].Visible = false; dg_search.Columns[i].HeaderText = "Company Name"; dg_search.Columns[i].Width = 140; continue;  }
               // if (dg_search.Columns[i].Name.ToUpper() == "QTY") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; dg_search.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight; dg_search.Columns[i].HeaderText = "Available"; dg_search.Columns[i].Width = 90; continue; }
            }


        }



        private void LoadCombo()
        {
       
            //DataTable dt = new DataTable();
            //dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "9" } });
            //if (dt.Rows.Count == 0) { return; }
            //DataRow dr = dt.NewRow(); dr[0] = "0"; dr[1] = ""; dt.Rows.InsertAt(dr, 0); dt.AcceptChanges();
            //cboSupplier.DataSource = dt;
            //cboSupplier.DisplayMember = dt.Columns[1].ColumnName;
            //cboSupplier.ValueMember = dt.Columns[0].ColumnName;
            //cboSupplier.Enabled = false;
       
        }




        private void cboSubstore_SelectedIndexChanged(object sender, EventArgs e)
        {
         
        }

        private void smartTextBox1_Enter(object sender, EventArgs e)
        {
            p_product.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            p_product.Visible = false;
        }

       

        private void smartTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {

                dg_search.Focus();
            }
        }

        private void dg_search_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          //  int dd = e.RowIndex;
            try { dg_grn.Rows.Clear(); } catch { }
            if (e.RowIndex <= -1) { return; }
            var item_id = dg_search.Rows[e.RowIndex].Cells["CODE"].Value.ToString();
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "308" }, { "fdate", dpf.Value.ToString("dd/MM/yyyy") }, { "tdate",dpt.Value.ToString("dd/MM/yyyy") }, {"iid",item_id} ,{"p_empid",txtEmpId.Text.ToString()} });
            if (dt.Rows.Count == 0) { return; }

            var i = 0;
            foreach (DataRow r in dt.Rows)
            {
                dg_grn.Rows.Add(1);
                dg_grn.Rows[i].Cells["grn_nos"].Value = r["MRR_ID"].ToString();
                dg_grn.Rows[i].Cells["grn_date"].Value = r["GRN_DATE"].ToString();
                dg_grn.Rows[i].Cells["brnd_name"].Value = r["INAME"].ToString();
                dg_grn.Rows[i].Cells["supplier"].Value = r["SNAME"].ToString();
                dg_grn.Rows[i].Cells["unit_names"].Value = r["UNAME"].ToString();
                dg_grn.Rows[i].Cells["grn_qty"].Value = r["MR_QTY"].ToString();
                dg_grn.Rows[i].Cells["avl"].Value = r["AVL"].ToString();
                i++;
               
            }
            
       
        
        
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

            double cost = 0,qty=0;
            foreach (DataGridViewRow r in DG_LOAD.Rows)
            {
                try
                {
                    cost += Math.Round(double.Parse(r.Cells["rate"].EditedFormattedValue.ToString()) * double.Parse(r.Cells["colQty"].EditedFormattedValue.ToString() == "" ? "0" : r.Cells["colQty"].EditedFormattedValue.ToString()), 2, MidpointRounding.AwayFromZero);
                    qty += double.Parse(r.Cells["colQty"].EditedFormattedValue.ToString() == "" ? "0" : r.Cells["colQty"].EditedFormattedValue.ToString());
                }
                catch { }
            }

            if (qty > 0)
            {
                string itemcode = dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString();
                TableFilup(DG_LOAD, itemcode, true);

                dg.CurrentRow.Cells["qty"].Value = txtQtys.Text.Trim();
                dg.CurrentRow.Cells["cost"].Value = cost.ToString("f2");

            }
            else
            {
                dg.CurrentRow.Cells["chk"].Value = "0";
                dg.Refresh();
            }
            txtStockQty.Text = string.Empty;
            txtQtys.Text = string.Empty;

           

            LoadBatchPanel.Visible = false;
            dg.Enabled = true;
           

            p_product.Visible = false;
            LoadBatchPanel.Visible = false;
            dg_search.Enabled = true;
           Set_total();
           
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
            dt.Columns.Add(new DataColumn("colEmpId"));
            return dt;
        }


        private void TableFilup(DataGridView ddg, string itemcode, bool IsAdd)
        {
            DataRow[] dr = dts.Select("itemid <>'" + itemcode + "'");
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
                    string emp_id = dg.CurrentRow.Cells["colEmpId"].Value.ToString();
                    //r.Cells["colEmpId"].EditedFormattedValue.ToString();
                   
                    
                    DataRow d = dts.NewRow();
                    d["sl"] = i.ToString();
                    d["itemid"] = itemcode;
                    d["batchid"] = colBatchId;
                    d["batchno"] = colBatchNo;
                    d["expdate"] = ExpDate;
                    d["stkqty"] = stkqty;
                    d["rate"] = rate;
                    d["colQty"] = colQty;
                    d["colEmpId"] = emp_id;
                    dts.Rows.Add(d);
                    dts.AcceptChanges();

                }
            }
        }













      

        private void txtQtys_TextChanged(object sender, EventArgs e)
        {
            double qty = 0, available = 0;
            try { qty = double.Parse(txtQtys.Text.Trim()); }
            catch { }
            try { available = double.Parse(txtStockQty.Text.ToString().Trim()); }
            catch { }
            if (qty > available) { qty = available; }
            SetQtyToGrid(decimal.Parse(qty.ToString()));
            txtQtys.Text = qty.ToString();
            txtQtys.Focus();
        }

        private void SetQtyToGrid(decimal rqty)
        {
            decimal d = 0, f = rqty;
            decimal c = 0;
         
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
                     
                        f = f - f;
                    }
                    else
                    {
                        r.Cells["colQty"].Value = (c);
                      
                        f = f - c;
                    }

                }

             


            }

        }

       

        private void txtQtys_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                double qt = 0;
                try { qt = double.Parse(txtQtys.Text.Trim() == "" ? "0" : txtQtys.Text.Trim()); }
                catch { }
                if (qt > 0)
                {
                    pictureBox1_Click(sender, e);
                }

            }
        }

       

private void ClearAll()
 {
txtRemarks.Text = string.Empty;
lb_total.Text = string.Empty;
try { dg.Rows.Clear(); dts = GenerateTable(); }
catch { }
txt_grn.Text=string.Empty;
try{ cboSupplier.SelectedIndex=0;}catch{}
tl_retno.Text=string.Empty;
 }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dts.Rows.Count == 0) { MessageBox.Show("No Record found", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var rem = txtRemarks.Text.Trim();
            if (rem == "") { MessageBox.Show("Please enter valid remarks", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string s = string.Empty;
            foreach (DataRow r in dts.Rows)
            {
                s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + ";";
            }

            var k = "";
            string[] t = k.Split('~');
            var flg = t[0].ToString();
            var mrid = t[1].ToString();

            if (flg != "Success") { MessageBox.Show("Faillure To Save Data", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Error);  return; }
            MessageBox.Show("Data Save successfully", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearAll();
            
          
           

        }

       

       

       

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            new VisualFormStyle().CloseForm(bTab, this);
        }

        private void btnGRNSearch_Click(object sender, EventArgs e)
        {
            GRN_NO = string.Empty;
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "307" } });
            _dv = new DataView(dt);
            Load_Grid(_dv);
            try { dg_grn.Rows.Clear(); }
            catch { }
            txt_item.Text = string.Empty;
            dpf.Value = DateTime.Now.AddYears(-4);
            dpt.Value = DateTime.Now;
            p_product.Visible = true;
        }

        private void txt_item_TextChanged(object sender, EventArgs e)
        {
            new MyClass().Search_In_GridView(dg_search, _dv, 2, txt_item.Text, true);
        }

        private void dg_grn_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.ToInt32(dg_grn.CurrentRow.Cells["avl"].Value) > 0)
            {
                GRN_NO = string.Empty;
                if (e.RowIndex <= -1) { return; }
                try { dg.Rows.Clear(); }
                catch { }
                dts = GenerateTable();
                GRN_NO = dg_grn.Rows[e.RowIndex].Cells["grn_nos"].EditedFormattedValue.ToString();
                txt_grn.Text = GRN_NO;
                button5.PerformClick();
                button1.PerformClick();
            }
            else
            {
                MessageBox.Show("Item is not available"); return;
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "309" }, { "mrrid", GRN_NO }, { "p_empid", txtEmpId.Text.ToString() } });
            
            if (dt.Rows.Count == 0) { return; }
            LoadProductGrid(dt);
       }

        private void LoadProductGrid(DataTable dt)
        {
            cboSupplier.Enabled = false;
            var supid = "000000";
            try { supid = dt.Rows[0]["SUP_ID"].ToString(); }catch { }
            try { cboSupplier.SelectedValue = supid; } catch { }
            if (supid == "000000") { cboSupplier.Enabled = true; }
            int i = 0;
           
                foreach (DataRow r in dt.Rows)
                {
                    dg.Rows.Add(1);
                    dg.Rows[i].Cells["iid"].Value = r["CODE"].ToString();
                    dg.Rows[i].Cells["iname"].Value = r["INAME"].ToString();
                    dg.Rows[i].Cells["type"].Value = r["TNAME"].ToString();
                    dg.Rows[i].Cells["unit"].Value = r["UNAME"].ToString();
                    dg.Rows[i].Cells["generic"].Value = r["GNAME"].ToString();
                    dg.Rows[i].Cells["mrr_qty"].Value = r["MRR_QTY"].ToString();
                    dg.Rows[i].Cells["curqty"].Value = r["AVL"].ToString();
                    dg.Rows[i].Cells["colEmpId"].Value = r["sup_id"].ToString();

                    dg.Rows[i].Cells["qty"].Value = "";
                    dg.Rows[i].Cells["cost"].Value = "";
                    dg.Rows[i].Cells["chk"].Value = false;
                    if (r["AVL"].ToString() == "0")
                    {
                        dg.Rows[i].Cells["chk"].ReadOnly = true;
                        dg.Rows[i].DefaultCellStyle.BackColor = Color.LightPink;
                    }
                    txtFromStr.Text = r["FROM_STR_ID"].ToString();
                    txtToStr.Text = r["TO_STR_ID"].ToString();
                    i++;
                }
           
        
        }


        private void GridLoad(string itemId)
        {
            LoadBatchPanel.Visible = true;

            int k = 0;
            DG_LOAD.Rows.Clear();
        
            DataTable dt1 = new DataTable();
            dt1 = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "310" }, { "p_trr_id", txt_grn.Text.ToString() }, { "prodid", itemId } });
            if (dt1.Rows.Count == 0) { return; }
            double stockQty = 0;
            foreach (DataRow r in dt1.Rows)
            {
                DG_LOAD.Rows.Add(1);
                DG_LOAD.Rows[k].Cells["itemid"].Value = r["PROD_ID"].ToString();
                DG_LOAD.Rows[k].Cells["batchid"].Value = r["BATCHID"].ToString();
                DG_LOAD.Rows[k].Cells["batchno"].Value = r["BATCH_NO"].ToString();
                DG_LOAD.Rows[k].Cells["expdate"].Value = r["EXP_DATE"].ToString();
                DG_LOAD.Rows[k].Cells["stkqty"].Value = r["QTY"].ToString();
                DG_LOAD.Rows[k].Cells["rate"].Value = r["ACT_P_COST"].ToString();
                DG_LOAD.Rows[k].Cells["colQty"].Value = "";
                stockQty += Convert.ToDouble(r["QTY"].ToString()); ;
                k++;

            }
            txtStockQty.Text = stockQty.ToString();
            txtQtys.Text = "";

           
                txtQtys.Text = Convert.ToString(dg.CurrentRow.Cells["curqty"].Value);
           

            decimal tqty = 0;
            try { tqty = decimal.Parse(txtQtys.Text); }
            catch { }
            SetQtyToGrid(tqty);
            txtQtys.SelectAll();
            txtQtys.Focus();


        }


        private void dg_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dg.IsCurrentCellDirty)
            {
                dg.CommitEdit(DataGridViewDataErrorContexts.Commit); return;
            }
            if (dg.CurrentRow.Index <= -1) { return; }
            string itemID = dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString();
            if (dg.CurrentRow.Cells["chk"].Value.ToString() == "1")
            {

                double available = double.Parse(dg.CurrentRow.Cells["curqty"].EditedFormattedValue.ToString());
          
                if (available == 0 ) { dg.CurrentRow.Cells["chk"].Value = 0; dg.Refresh(); return; }

                dg.Enabled = false;

               GridLoad(dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString());




            }
            else
            {

            

                dg.CurrentRow.Cells["qty"].Value = "";
                dg.CurrentRow.Cells["cost"].Value = "";
                

            

                TableFilup(DG_LOAD, itemID, false);


              
                Set_total();

            }
        }

        private void dg_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var ItemString = GenerateString();
            if (ItemString==string.Empty) { MessageBox.Show("No Item found for return!!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
          //  if (cboSupplier.SelectedValue == null) { MessageBox.Show("Please Select Valid Supplier!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (txtRemarks.Text == string.Empty) { MessageBox.Show("Please Select valid remarksr!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


            //var k = new MyClass().GetStatus(new INVMSSR.INVMSWSClient().set( new MyClass().MakeJson(new Dictionary<string, string>{{"tag","35"},
            //{"p_sup_id",cboSupplier.SelectedValue.ToString()},
            //{"p_str_type_id",_Utility.store_type_id},{"p_str_id",_Utility.store_id},{"p_remarks",txtRemarks.Text},{"p_item_string",ItemString},
            //{"p_entry_by",Utility.UserId},{"p_mac_id",Utility.MachineID} })));

            var k = new MyClass().GetStatus(new INVMSSR.INVMSWSClient().set(new MyClass().MakeJson(
               new Dictionary<string, string> { { "tag", "311" }, { "P_FROM_STORE",txtFromStr.Text.ToString() },
                { "P_TO_STORE", txtToStr.Text.ToString()}, { "P_RECEIVEBY", Utility.UserId }, { "P_ENTRY_BY", Utility.UserId }, 
                { "P_MAC_ID", Utility.MachineID }, { "P_ITEM_STR", ItemString } ,{"p_remarks",txtRemarks.Text}})));

            if (k == string.Empty) { return; }
            ClearAll();
            tl_retno.Text=k;
            btnPrint.PerformClick();

   


            ////////////////////////////////////////////////
           // var ItemString = GenerateString();

            //if (dts.Rows.Count == 0) { MessageBox.Show("No Record found", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            //var rem = txtRemarks.Text.Trim();
            //if (rem == "") { MessageBox.Show("Please enter valid remarks", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            //string s = string.Empty;
            //foreach (DataRow r in dts.Rows)
            //{
            //    s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + ";";
            //}


            //var k = new MyClass().GetStatus(new INVMSSR.INVMSWSClient().set(new MyClass().MakeJson(
            //   new Dictionary<string, string> { { "tag", "215" }, { "P_FROM_STORE",txtFromStr.Text.ToString() },
            //    { "P_TO_STORE", txtToStr.Text.ToString()}, { "P_RECEIVEBY", Utility.UserId }, { "P_ENTRY_BY", Utility.UserId }, 
            //    { "P_MAC_ID", Utility.MachineID }, { "P_ITEM_STR", s } ,{"p_remarks",txtRemarks.Text}})));


            //if (k == string.Empty) { return; }
            //clearAll();
            //ClearAll();
            //tl_pono.Text = k;
            //btnPrint.PerformClick();

            /////////////////////////////////////////////////////////////



        }

        private string GenerateString()
        {
            //s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + ";";
            string s = string.Empty;
            foreach (DataRow r in dts.Rows)
            {
                 try
                {
                    if (double.Parse(r["colQty"].ToString() == "" ? "0" : r["colQty"].ToString()) > 0)
                    {
                        s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + "," + r["colEmpId"].ToString() + ";";
                    }
                }
                catch { }

            }
            return s;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport(tl_retno.Text);
        }

        private void PrintReport(string retid)
        {
         
        }

        private void dg_search_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int dd = e.ColumnIndex;
        }

    }
}
