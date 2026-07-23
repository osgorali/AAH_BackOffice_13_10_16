using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmRevenueHeadSetup : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmRevenueHeadSetup()
        {
            InitializeComponent();
        }

        private void frmRevenueHeadSetup_Load(object sender, EventArgs e)
        {
            LoadCombo();
        }

        private void LoadCombo()
        {
            DataTable dt = new DataTable();
            dt =Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>( accmSc.Get_LEDGER_FOR_SETUP());
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    fledger.DataSource = dt;
                    fledger.DisplayMember = dt.Columns[1].ColumnName;
                    fledger.ValueMember = dt.Columns[0].ColumnName;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmb_type.Text == "Revenue Head")
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(accmSc.Get_HIS_HEAD_SETUP());
                int i = 0;
                foreach (DataRow r in dt.Rows)
                {
                    dg.Rows.Add(1);
                    dg.Rows[i].Cells["id"].Value=r["ID"].ToString();
                    dg.Rows[i].Cells["hname"].Value = r["HEAD_NAME"].ToString();
                    dg.Rows[i].Cells["fledger"].Value = r["L_CODE"].ToString();
                    dg.Rows[i].Cells["flg"].Value = "0";
                    i++;
                 }
            }
        }

        private void dg_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dg_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            dg.CommitEdit(DataGridViewDataErrorContexts.Commit);

            if (dg.CurrentCell.RowIndex > -1)
            {
                if (dg.CurrentCell.ColumnIndex == 2)
                {
                   // var k = dg.CurrentRow.Cells[2].Value.ToString();
                    dg.CurrentRow.Cells["flg"].Value = "1";
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!IsValid()) { MessageBox.Show("No Changed Record found for updating!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var s = GenerateString();

            var f=accmSc.Update_Rev_Header_Setup(DUtility.Utility.UserId,s);
            if (f.ToString().Trim() != "Success")
            {
                MessageBox.Show(f, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            MessageBox.Show(f, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
           // button1.PerformClick();
          // 
        }

        private string GenerateString()
        {
            string s = "";
            foreach (DataGridViewRow r in dg.Rows)
            {
                if (r.Cells["flg"].EditedFormattedValue.ToString() == "1")
                {
                    s += r.Cells["ID"].EditedFormattedValue.ToString() + "," + r.Cells["fledger"].Value.ToString() + ";";
                }
            }
            return s;
        }

        private bool IsValid()
        {
            bool b = false;
            foreach (DataGridViewRow r in dg.Rows)
            {
                if (r.Cells["flg"].EditedFormattedValue.ToString() == "1")
                {
                    b = true;
                }
            }
            return b;
        }


    }
}
