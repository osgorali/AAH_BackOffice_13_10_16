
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
    public partial class frmParientSearch_Latest : Form
    {
        private int ColIndex = 0;
        public string HCN = string.Empty;
        public string IndentNo=string.Empty;
        public string _StoreID = string.Empty;
        public bool IsPrescription = false;
        private DataView dv = new DataView();
        public DataTable _row = new DataTable();

        public string type = string.Empty;
        public string Caption = "Patient Search";


        public frmParientSearch_Latest()
        {
            InitializeComponent();
        }

        private void frmParientSearch_Latest_Load(object sender, EventArgs e)
        {
            IndentNo = string.Empty;
            fdt.Value = (DateTime.Now.AddDays(-7));
            tdt.Value = DateTime.Now;
            this.Text = Caption;
            if (type == string.Empty)
            {
                LoadIndent();
            }
            else if (type == "Consumption")
            {
                LoadConsumption();
            }
        }


        private void LoadIndent()
        {
            try { dg.DataSource = null; }
            catch { }
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "34" }, { "fdate", fdt.Value.ToString("dd/MM/yyyy") }, { "tdate", tdt.Value.ToString("dd/MM/yyyy") }, { "strid",_Utility.store_id } });
            if (dt.Rows.Count == 0) { return; }
            dv = new DataView(dt);
            dg.DataSource = dv;

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dg.Columns[i].Name.ToUpper() == "DR_ID") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "DR. No"; dg.Columns[i].Width = 90; continue; }
                if (dg.Columns[i].Name.ToUpper() == "REG_ID") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Reg No"; dg.Columns[i].Width = 90; continue; }

                if (dg.Columns[i].Name.ToUpper() == "HCN") { dg.Columns[i].Visible = false;  continue; }

                if (dg.Columns[i].Name.ToUpper() == "PATNAME") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Patient Name"; dg.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (dg.Columns[i].Name.ToUpper() == "DT") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Req. Date"; dg.Columns[i].Width = 120; continue; }
                if (dg.Columns[i].Name.ToUpper() == "FROMSTORE") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Req. From"; dg.Columns[i].Width = 120; continue; }
                if (dg.Columns[i].Name.ToUpper() == "PATDETAILS") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "PAT.Details"; dg.Columns[i].Width = 150; continue; }
                if (dg.Columns[i].Name.ToUpper() == "ENTRY_BY") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Entry By"; dg.Columns[i].Width = 130; continue; }

            }
  
        }

        private void LoadConsumption()
        {
            try { dg.DataSource = null; }
            catch { }
            DataTable dt = new DataTable();
            dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "43" }, { "strid", _StoreID }, { "fdate", fdt.Value.ToString("dd/MM/yyyy") }, { "tdate", tdt.Value.ToString("dd/MM/yyyy") } });
            dv = new DataView(dt);
            dg.DataSource = dv;

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dg.Columns[i].Name.ToUpper() == "ISSUE_ID") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Cons. No"; dg.Columns[i].Width = 120; continue; }
                if (dg.Columns[i].Name.ToUpper() == "ENTRY_DATE") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Date"; dg.Columns[i].Width = 130; continue; }

                if (dg.Columns[i].Name.ToUpper() == "STR_ID") { dg.Columns[i].Visible = false; continue; }

                if (dg.Columns[i].Name.ToUpper() == "ENTRY_BY_NAME") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Consump. By"; dg.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; continue; }
                if (dg.Columns[i].Name.ToUpper() == "WH_NAME") { dg.Columns[i].Visible = true; dg.Columns[i].HeaderText = "Store Name"; dg.Columns[i].Width = 180; continue; }
                

            }
        }



        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            ColIndex = e.ColumnIndex;
            lb.Text = dg.Columns[e.ColumnIndex].HeaderText.ToString();

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            new MyClass().Search_String_In_GridView(dg, dv, ColIndex, txt_search.Text, true);
        }

        private void dg_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            IndentNo = dg.Rows[e.RowIndex].Cells[0].EditedFormattedValue.ToString();
            this.Dispose();
        }

        private void dg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1) { return; }
            ColIndex = e.ColumnIndex;
            lb.Text = dg.Columns[e.ColumnIndex].HeaderText.ToString();
        }

        private void btn_find_Click(object sender, EventArgs e)
        {
            if (type == string.Empty)
            {
                LoadIndent();
            }
            else if (type == "Consumption")
            {
                LoadConsumption();
            }
        }

        private void dg_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void dg_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //PresNo = string.Empty;
            
                if (dg.SelectedRows == null) { return; }
                if (e.Button == MouseButtons.Right)
                {

                    if (e.RowIndex == -1) { return; }

                    var pos = ((DataGridView)sender).GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
                    pos.X += e.X;
                    pos.Y += e.Y;
                    IndentNo = dg.CurrentRow.Cells[0].EditedFormattedValue.ToString();
                    m.Show((DataGridView)sender, pos);
                    //  m.Show(dg, new Point(e.X, e.Y));

                }
            
        }

        private void changeBrandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IndentNo == string.Empty) { return; }
            //printReport1(PresNo);
        }


       



       
    }
}
