using AH.DUtility;
using AH.ModuleController.UI.INVMS;
using AH.ModuleController.UNISR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmAlotmentTimeSetUp : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        public frmAlotmentTimeSetUp()
        {
            InitializeComponent();
        }

        private void frmAlotmentTimeSetUp_Load(object sender, EventArgs e)
        {
            GridLoad();
        }
        private void GridLoad() {
            DG.Rows.Clear();
            ///////////////////////////////////////////////////////////
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "152" } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
            int i = 0;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {


                    DG.Rows.Add(1);
                    DG.Rows[i].Cells["ID"].Value = r["ID"].ToString();
                    DG.Rows[i].Cells["YEAR"].Value = r["YEARS"].ToString();
                    DG.Rows[i].Cells["MONTHS"].Value = r["MONTHS"].ToString();
                    DG.Rows[i].Cells["DAYS"].Value = r["DAYS"].ToString();
                    DG.Rows[i].Cells["LIFE_TIME"].Value = r["LIFE_TIME"].ToString();
                    DG.Rows[i].Cells["ACTIVE"].Value = r["ACTIVE"].ToString();
                    DG.Rows[i].Cells["STATUS"].Value = r["STATUS"].ToString();

                    i++;
                }
                this.DG.Focus();
            }
            else
            {
               // DG.Visible = false;
                MessageBox.Show("There is no item in this store");
                return;
            }
        
        }
        private void btnNew_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if ((txtYear.Text.Trim() == "" || txtYear.Text.Trim() == "0") && (txtMonth.Text.Trim() == "" || txtMonth.Text.Trim() == "0") && (txtDays.Text.Trim() == "" || txtDays.Text.Trim() == "0") && (ChkLifeTime.Checked == false))
            {
                MessageBox.Show("Please enter allotment time."); return;
            }
            var ins = -1;
            string isLifeTime = "0";
            if (cboActive.SelectedItem == "Active")
            {
                ins = 1;
            }
            if (cboActive.SelectedItem == "Inactive")
            {
                ins = 0;
            }
            if (ChkLifeTime.Checked == true)
            {
                isLifeTime = "1";
            }
            else
            {
                isLifeTime = "0";
            }
            var k = new MyClass().GetStatus(new UNISR.WUNIClient().set(new MyClass().MakeJson(
                new Dictionary<string, string> { { "tag", "151" }, { "p_year", txtYear.Text.Trim()==""?"0":txtYear.Text.Trim() }, { "p_month", txtMonth.Text.Trim()==""?"0":txtMonth.Text.Trim() }, 
                { "p_days", txtDays.Text.Trim()==""?"0":txtDays.Text.Trim() }, { "p_life_time", isLifeTime.ToString()==""?"0": isLifeTime.ToString()}, { "p_active", ins.ToString().Trim()},
                { "p_entry_by", DUtility.Utility.UserId }, { "p_mac_id", Utility.MachineID } }))
                );
            ClearAll();
            if (k == string.Empty) { return; }
            
           
        }

        private void ClearAll()
        {
            txtID.Text = string.Empty;
            txtYear.Text = "0";
            txtMonth.Text = "0";
            txtDays.Text = "0";
            cboActive.SelectedItem = "Active";
            GridLoad();
        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                
               


                string status = "";
                if (DG.Rows.Count == 0) return;

                var currentRow = DG.CurrentRow;
                if (currentRow == null) return;
                txtID.Text = currentRow.Cells["ID"].Value.ToString();
                txtYear.Text = currentRow.Cells["YEAR"].Value.ToString();
                txtMonth.Text = currentRow.Cells["MONTHS"].Value.ToString();
                txtDays.Text = currentRow.Cells["DAYS"].Value.ToString();
                if (currentRow.Cells["LIFE_TIME"].Value.ToString() == "0")
                {
                    ChkLifeTime.Checked = false;
                }
                if (currentRow.Cells["LIFE_TIME"].Value.ToString() == "1")
                {
                    ChkLifeTime.Checked = true;
                }
                cboActive.Text = currentRow.Cells["STATUS"].Value.ToString();
               

                btnSave.Enabled = false;
                btnEdit.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ex.Message));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if ((txtYear.Text.Trim() == "" || txtYear.Text.Trim() == "0") && (txtMonth.Text.Trim() == "" || txtMonth.Text.Trim() == "0") && (txtDays.Text.Trim() == "" || txtDays.Text.Trim() == "0") && (ChkLifeTime.Checked == false))
            {
                MessageBox.Show("Please enter allotment time."); return;
            }
            var ins = -1;
            string isLifeTime = "0";
            if (cboActive.SelectedItem == "Active")
            {
                ins = 1;
            }
            if (cboActive.SelectedItem == "Inactive")
            {
                ins = 0;
            }
            if (ChkLifeTime.Checked == true)
            {
                isLifeTime = "1";
            }
            else
            {
                isLifeTime = "0";
            }
            if (txtID.Text.Trim() == "") { MessageBox.Show("Refresh and try again."); return; }
            var k = new MyClass().GetStatus(new UNISR.WUNIClient().set(new MyClass().MakeJson(
                new Dictionary<string, string> { { "tag", "153" },{ "p_id", txtID.Text.Trim() } ,{ "p_year", txtYear.Text.Trim()==""?"0":txtYear.Text.Trim() }, { "p_month", txtMonth.Text.Trim()==""?"0":txtMonth.Text.Trim() }, 
                { "p_days", txtDays.Text.Trim()==""?"0":txtDays.Text.Trim() }, { "p_life_time", isLifeTime.ToString()==""?"0": isLifeTime.ToString()}, { "p_active", ins.ToString().Trim()},
                { "p_entry_by", DUtility.Utility.UserId }, { "p_mac_id", Utility.MachineID } }))
                );
            ClearAll();

            if (k == string.Empty) { return; }
           
        }
    }
}
