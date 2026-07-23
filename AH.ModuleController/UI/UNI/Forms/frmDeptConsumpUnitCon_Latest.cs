using AH.DUtility;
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
    public partial class frmDeptConsumpUnitCon_Latest : Form
    {
        private string HCN = string.Empty;
        string ItemID = string.Empty;
          private UUL.ControlFrame.Controls.TabControl bTab;
          private bool Flag = false;
          private int Row_Index = 0;
          private DataTable _row = new DataTable(), dts = new DataTable();
          private DataView _dv = new DataView();
          public frmDeptConsumpUnitCon_Latest(UUL.ControlFrame.Controls.TabControl bT)
        {
            InitializeComponent();
            this.bTab = bT;
            p_product.Location = new Point(81, 5);
            p_product.Size = new  Size(852, 441);
        }

          private void Load_Combo()
          {
              try
              {
                  cboSubstore.DisplayMember = "Value";
                  cboSubstore.ValueMember = "Key";
                  cboSubstore.DataSource = new BindingSource(new INVMSSR.INVMSWSClient().GetWhAssDeptUnit(Utility.UserDepartmentGroupID, Utility.UserDepartID, Utility.UserUnitID), null);

                  cboConsumptionUnit.DisplayMember = "Value";
                  cboConsumptionUnit.ValueMember = "Key";
                  cboConsumptionUnit.DataSource = new BindingSource(new INVMSSR.INVMSWSClient().GetWhAssDeptUnit(Utility.UserDepartmentGroupID, Utility.UserDepartID, Utility.UserUnitID), null);
              }
              catch
              {
                  MessageBox.Show("User Access  required in substore", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
              }

              DataTable dt = new DataTable();
              dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "77" } });
              if (dt.Rows.Count == 0) { return; }
              cmb_mattype.DataSource = dt;
              cmb_mattype.DisplayMember = "WH_NAME";
              cmb_mattype.ValueMember = "STR_TYPE_ID";
              //A.WH_NAME,A.STR_TYPE_ID
          
          }


          public frmDeptConsumpUnitCon_Latest()
        {
            InitializeComponent();
        }

        private void frmDrugDeptConsump_Latest_Load(object sender, EventArgs e)
        {
          
            Flag = false;
            dts = GenerateTable();
            dg.Columns["cost"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            Load_Combo();
        }
       
        private void ClearAll()
        {
txt_remarks.Text=string.Empty;
tl_pono.Text=string.Empty;
txt_itemname.Text=string.Empty;
lb_total.Text = string.Empty;
try { dg.Rows.Clear(); }
catch { }
        }
      

        private void link_psearch_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ClearAll();
            frmParientSearch_Latest fr = new frmParientSearch_Latest();
            fr.Caption = "Previous Consumption::";
            fr._StoreID = cboSubstore.SelectedValue.ToString();
            fr.type = "Consumption";
            fr.ShowDialog();
            tl_pono.Text = fr.IndentNo;
            btnPrint.PerformClick();
           // FillDetails(dt);
        }



        private void Load_Grid(DataView dv)
        {
            try { dg_search.Rows.Clear(); dg_search.Columns.Clear(); }
            catch { }
            //int i = 0;

            dg_search.DataSource = _dv;

            for (int i = 0; i < dg_search.Columns.Count; i++)
            {
                if (dg_search.Columns[i].Name.ToUpper() == "CODE") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Code"; dg_search.Columns[i].Width = 80; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "INAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Item Name"; dg_search.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "GNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Group Name"; dg_search.Columns[i].Width = 180; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "UNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Unit"; dg_search.Columns[i].Width = 100; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "TNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Type"; dg_search.Columns[i].Width = 150; continue; }
                if (dg_search.Columns[i].Name.ToUpper() == "QTY") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; dg_search.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight; dg_search.Columns[i].HeaderText = "Available"; dg_search.Columns[i].Width = 90; continue; }
            }


        }


        private void cboSubstore_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { dg.Rows.Clear(); dts = GenerateTable(); p_product.Visible = false; LoadBatchPanel.Visible = false; }
            catch { }
            if (!Flag) { return; }
            // DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new PHRMSSR.PHRMSWSClient().Get_Available_Drug_List(cboSubstore.SelectedValue.ToString()));
            //  _dv = new DataView(dt);
            // Load_Grid(_dv);
        }

        private void smartTextBox1_Enter(object sender, EventArgs e)
        {
            if (cboSubstore.SelectedValue == null) { MessageBox.Show("Please select Valid Sub/Store", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cmb_mattype.SelectedValue == null) { MessageBox.Show("Please select Valid Store Type", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "81" }, { "strtypeid", cmb_mattype.SelectedValue.ToString() }, { "strid", cboSubstore.SelectedValue.ToString() } });
           _dv = new DataView(dt);
            Load_Grid(_dv);
            p_product.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            p_product.Visible = false;
        }

        private void smartTextBox1_TextChanged(object sender, EventArgs e)
        {
            new MyClass().Search_In_GridView(dg_search, _dv, 1, txt_itemname.Text.Trim(), true);
        }

        private void smartTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txt_itemname.Text != "" && dg_search.CurrentRow.Index > -1)
                {
                   // smartTextBox1.Text = string.Empty; 
                    Fetch_dtls_grid(dg_search.CurrentRow.Index);

                }
            }

            if (e.KeyCode == Keys.Down)
            {
                
                dg_search.Focus();
            }
        }

        private void dg_search_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void Fetch_dtls_grid(int index)
        {

          
           
            
            if (index <= -1) { return; }
            Row_Index = index;
            var item_code = dg_search.Rows[index].Cells["CODE"].Value.ToString();
            try { lb_itemName.Text = dg_search.Rows[index].Cells["INAME"].Value.ToString(); }
            catch { }

            if (item_code == "") { return; }
            bool b = false;
            foreach (DataGridViewRow r in dg.Rows) { if (r.Cells["iid"].EditedFormattedValue.ToString().Trim() == item_code) { b = true; } }
            if (b) { MessageBox.Show("This Item Already select for adjust!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


            DataTable dt = new DataTable();
            dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "26" }, { "strid", cboSubstore.SelectedValue.ToString() }, { "prodid", item_code } });
            if (dt.Rows.Count == 0) { return; }



            dg_search.Enabled = false;
            int k = 0;
            DG_LOAD.Rows.Clear();

            double stockQty = 0;
            foreach (DataRow r in dt.Rows)
            {
                DG_LOAD.Rows.Add(1);
                DG_LOAD.Rows[k].Cells["itemids"].Value = r["PROD_ID"].ToString();
                DG_LOAD.Rows[k].Cells["batchid"].Value = r["BATCHID"].ToString();
                DG_LOAD.Rows[k].Cells["batchno"].Value = r["BATCH_NO"].ToString();
                DG_LOAD.Rows[k].Cells["expdate"].Value = r["EXP_DATE"].ToString();
                DG_LOAD.Rows[k].Cells["stkqty"].Value = r["QTY"].ToString();
                DG_LOAD.Rows[k].Cells["rate"].Value = r["PRATE"].ToString();
                DG_LOAD.Rows[k].Cells["colQty"].Value = "";
                stockQty += Convert.ToDouble(r["QTY"].ToString()); ;
                k++;

            }
            txtStockQty.Text = stockQty.ToString();
            txtQtys.Text = "";


            
            LoadBatchPanel.Visible = true;
            txtQtys.Focus();



        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            double cost = 0, qty = 0;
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

                var iid = dg_search.Rows[Row_Index].Cells["CODE"].Value.ToString();

                var iname = dg_search.Rows[Row_Index].Cells["INAME"].Value.ToString();
                var type = dg_search.Rows[Row_Index].Cells["TNAME"].Value.ToString();
                var unit = dg_search.Rows[Row_Index].Cells["UNAME"].Value.ToString();
                var generic = dg_search.Rows[Row_Index].Cells["GNAME"].Value.ToString();
                var curqty = dg_search.Rows[Row_Index].Cells["QTY"].Value.ToString();


                dg.Rows.Add(1);
                dg.Rows[dg.Rows.Count - 1].Cells["iid"].Value = iid;
                dg.Rows[dg.Rows.Count - 1].Cells["iname"].Value = iname;
                dg.Rows[dg.Rows.Count - 1].Cells["type"].Value = type;
                dg.Rows[dg.Rows.Count - 1].Cells["unit"].Value = unit;
                dg.Rows[dg.Rows.Count - 1].Cells["generic"].Value = generic;
                dg.Rows[dg.Rows.Count - 1].Cells["curqty"].Value = curqty;
                dg.Rows[dg.Rows.Count - 1].Cells["qty"].Value = qty.ToString();
                dg.Rows[dg.Rows.Count - 1].Cells["cost"].Value = cost.ToString();
                dg.Rows[dg.Rows.Count - 1].Cells["delete"].Value = "del";
                TableFilup(DG_LOAD, iid, true);
            }
            p_product.Visible = false;
            LoadBatchPanel.Visible = false;
            dg_search.Enabled = true;
            lb_itemName.Text = string.Empty;
            Set_total();
        //    smartLabel1.Focus();
        }

        private void Set_total()
        {
            double d = 0;
            foreach (DataGridViewRow r in dg.Rows)
            {
                try { d += double.Parse(r.Cells["cost"].EditedFormattedValue.ToString()); }
                catch { }
            }
            lb_total.Text = d.ToString("f2");
           // if (dg.Rows.Count > 0) { _save.Enabled = true; }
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
                    //string colQty = r.Cells["colQty"].EditedFormattedValue.ToString();

                    DataRow d = dts.NewRow();
                    d["sl"] = i.ToString();
                    d["itemid"] = itemcode;
                    d["batchid"] = colBatchId;
                    d["batchno"] = colBatchNo;
                    d["expdate"] = ExpDate;
                    d["stkqty"] = stkqty;
                    d["rate"] = rate;
                    d["colQty"] = colQty;
                    dts.Rows.Add(d);
                    dts.AcceptChanges();

                }
            }
            btnSave.Enabled = false;
            if (dts.Rows.Count > 0) { btnSave.Enabled = true; }
        }













        private void dg_search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (dg_search.CurrentRow.Index > -1)
                {
                    Fetch_dtls_grid(dg_search.CurrentRow.Index);
                    e.Handled = true;
                    return;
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

        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            if (dg.Columns[e.ColumnIndex].Name == "delete")
            {
                DialogResult d = MessageBox.Show("Are you sure for delete?", "?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.No) { return; }
                var itemID = dg.CurrentRow.Cells["iid"].EditedFormattedValue.ToString();
                dg.Rows.RemoveAt(e.RowIndex);
                TableFilup(DG_LOAD, itemID, false);
                Set_total();
            }
            //TableFilup(DG_LOAD, itemID, false);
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

        private void button1_Click(object sender, EventArgs e)
        {
            ClearAll();

        }

       

    

        

        private void dg_search_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Fetch_dtls_grid(e.RowIndex);
        }

        private void txtQtys_TextChanged_1(object sender, EventArgs e)
        {
            double qty = 0, available = 0;
            try { qty = double.Parse(txtQtys.Text.Trim()); }
            catch { }
            try { available = double.Parse(txtStockQty.Text.ToString().Trim()); }
            catch { }
            if (qty > available) { qty = available; }
            SetQtyToGrid(decimal.Parse(qty.ToString()));
            txtQtys.Text = qty>0? qty.ToString():"";
            txtQtys.Focus();
        }

        
        
       

       

        private void ChkSelf_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSelf.Checked == true)
            {
                cboConsumptionUnit.DisplayMember = "Value";
                cboConsumptionUnit.ValueMember = "Key";
                cboConsumptionUnit.DataSource = new BindingSource(new INVMSSR.INVMSWSClient().GetWhAssDeptUnit(Utility.UserDepartmentGroupID, Utility.UserDepartID, Utility.UserUnitID), null);
            }
            else
            {
                cboConsumptionUnit.DisplayMember = "Value";
                cboConsumptionUnit.ValueMember = "Key";
                cboConsumptionUnit.DataSource = new BindingSource( new INVMSSR.INVMSWSClient().GetWhtypewise("1", "1"), null);
            }
        }

        private void btnNew_Click_1(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            new VisualFormStyle().CloseForm(bTab, this);
        }

        private void cmb_mattype_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dts.Rows.Count == 0) { MessageBox.Show("No Item found for consumption!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (cmb_mattype.SelectedValue == null) { MessageBox.Show("Please select Item Type!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);return;}
        if (cboSubstore.SelectedValue == null) { MessageBox.Show("Please select Store/Substore!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        //if (cboConsumptionUnit.SelectedValue == null) { MessageBox.Show("Please select Consumption unit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (dg.Rows.Count == 0) { MessageBox.Show("No Item found for consumption!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string s = string.Empty;
        foreach (DataRow r in dts.Rows)
        {
            s += r["itemid"].ToString() + "," + r["batchid"].ToString() + "," + r["colQty"].ToString() + ";";
        }
        if (s==string.Empty) { MessageBox.Show("No Item found for consumption!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
       var k = new MyClass().GetStatus(new UNISR.WUNIClient() .set(new MyClass().MakeJson(new Dictionary<string, string>{{"tag","42"},
      {"p_str_type_id",cmb_mattype.SelectedValue.ToString()},{"p_str_id",cboSubstore.SelectedValue.ToString()},
      {"p_dept_id", Utility.UserDepartID }, {"p_unit_id", Utility.UserUnitID },{"p_remarks",txt_remarks.Text},{"p_item_string",s},{"p_entry_by",Utility.UserId},{"p_mac_id",Utility.MachineID}})));
      if (k == string.Empty) { return; }
      ClearAll();

//             SAVE_DEPT_CONSUMPTION
//(
//    p_status_msg out varchar2,
//    p_str_type_id in varchar2,
//    p_str_id in varchar2,
//    p_unit_id in varchar2,
//    p_remarks in varchar2,
//    p_item_string varchar2,
//    p_entry_by in VARCHAR2,
//    p_mac_id in varchar2

        }

        private void cboSubstore_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txt_itemname_TextAlignChanged(object sender, EventArgs e)
        {

        }

      









    }
}
