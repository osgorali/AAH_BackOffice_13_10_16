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
namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmProcessJournal : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmProcessJournal()
        {
            InitializeComponent();
        }

        private void frmRevenueHeadSetup_Load(object sender, EventArgs e)
        {
            dpf.Value = DateTime.Now;
            dpt.Value = DateTime.Now;
            dg.Columns["netamt"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                dg.Rows.Clear();
                int vtype = 2;
                if (cmb_type.Text == "Revenue") { vtype = 2; }
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(accmSc.Get_Process_Journal_voucher(dpf.Value.ToString("dd/MM/yyyy"), dpt.Value.ToString("dd/MM/yyyy"), vtype));
                int i = 0;
                double d = 0;
                foreach (DataRow r in dt.Rows)
                {
                    dg.Rows.Add(1);
                    dg.Rows[i].Cells["vno"].Value = r["ref_no"].ToString();
                    dg.Rows[i].Cells["date"].Value = r["voucher_date"].ToString();
                    dg.Rows[i].Cells["des"].Value = r["l_name"].ToString();
                    dg.Rows[i].Cells["netamt"].Value = double.Parse(r["voucher_net_amount"].ToString()).ToString("f2");
                    d += double.Parse(r["voucher_net_amount"].ToString());
                    var st = r["POST_STATUS"].ToString();
                    dg.Rows[i].Cells["Status"].Value = (st == "N" ? "Not Posted" : "Posted").ToString();
                    dg.Rows[i].Cells["del"].Value = (st == "N" ? "Delete" : "").ToString();
                    i++;

                }
                dg.Rows.Add(1);
                dg.Rows[dg.Rows.Count - 1].Cells["des"].Value = "Grad Total";
                dg.Rows[dg.Rows.Count - 1].Cells["netamt"].Value = d.ToString("f2");
                dg.Rows[dg.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Black;
                dg.Rows[dg.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                dg.Rows[dg.Rows.Count - 1].Frozen = true;
                dg.CurrentCell = null;
            }
            catch { }
            Cursor.Current = Cursors.Default;

        }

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
                if (dg.Columns[e.ColumnIndex].Name == "del")
                {
                    DialogResult dr = MessageBox.Show("Are you sure for delete voucher?", "warning", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
                    if (dr == System.Windows.Forms.DialogResult.No) { return; }
                    var vno = dg.Rows[e.RowIndex].Cells["vno"].EditedFormattedValue.ToString();
                    var s = accmSc.Delete_Rev_Journal(vno, 2);
                    if (s.Trim() == "Success")
                    {
                        MessageBox.Show(s, "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        button1.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show(s, "Faillure!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }
                else if (dg.Columns[e.ColumnIndex].Name == "vno")
                {

                    var vno = dg.Rows[e.RowIndex].Cells["vno"].EditedFormattedValue.ToString();
                    if (vno == "") { return; }
                    var IsPosted = (dg.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "Not Posted" ? "N" : "Y").ToString();
                    var date = dg.Rows[e.RowIndex].Cells["date"].EditedFormattedValue.ToString();
                    frmReportViewer frm = new frmReportViewer();
                    frm.selector = ViewerSelector.Pvoucher;
                    frm.intVoucherType = 2;
                    frm.WhereCondition = vno;
                    frm.Where2 = IsPosted;
                    frm.strFromDate = date;
                    frm.strToDate = date;
                    frm.strBranchID = "0001";
                    frm.strControls = "IndividualRevenue";
                    frm.ShowDialog(); 
                }

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          frmProcessjournalCreate fr=  new frmProcessjournalCreate();
            fr.ShowDialog();
            if (fr.flag)
            {
                button1.PerformClick();
            }

        }


    }
}
