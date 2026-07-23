using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UI.PHRMS.Reports.Viewer;
using AH.ModuleController.PHRMSSR;

namespace AH.ModuleController.UI.PHRMS.Forms
{
    public partial class frmSubstoreDrugs : AH.Shared.UI.frmSmartFormStandard
    {
        PHRMSSR.PHRMSWSClient phrSr = new PHRMSSR.PHRMSWSClient();
        List<SubstoreDrugs> list;
        public frmSubstoreDrugs()
        {
            InitializeComponent();
        }

        private void frmSubstoreStock_Load(object sender, EventArgs e)
        {
            FormatData(dgvSubstoreStock);
            
            cboSubstore.DisplayMember = "WhName";
            cboSubstore.ValueMember = "Whid";
            cboSubstore.DataSource = new BindingSource(phrSr.GetWarehouseTypewise("1", "0"), null);
            
            populateDataToGrid(dgvSubstoreStock, cboSubstore.SelectedValue.ToString());
        }
        private void FormatData(DataGridView dtv)
        {

            dtv.AutoGenerateColumns = false;
            //dtv.Location = new Point(dgvDRDetails.Location.X, dgvDRDetails.Location.Y);
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            DataGridViewTextBoxColumn colSlno = new DataGridViewTextBoxColumn();
            colSlno.Name = "SNo";
            colSlno.DataPropertyName = "SNo";
            colSlno.Width = 50;
            colSlno.Visible = true;
            colSlno.ReadOnly = true;
            dtv.Columns.Add(colSlno);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "DrugID";
            itemid.DataPropertyName = "DrugID";
            itemid.Width = 80;
            itemid.Visible = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "DrugName";
            itemname.DataPropertyName = "DrugName";
            itemname.Width = 300;
            itemname.Visible = true;
            itemname.ReadOnly = true;
            dtv.Columns.Add(itemname);
            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Generic Name";
            groupname.DataPropertyName = "Generic Name";
            groupname.Width = 280;
            groupname.Visible = true;
            groupname.ReadOnly = true;
            dtv.Columns.Add(groupname);
            DataGridViewTextBoxColumn itemstock = new DataGridViewTextBoxColumn();
            itemstock.Name = "StockQty";
            itemstock.DataPropertyName = "StockQty";
            itemstock.Width = 70;
            itemstock.Visible = true;
            itemstock.ReadOnly = true;
            dtv.Columns.Add(itemstock);
            DataGridViewTextBoxColumn unitname = new DataGridViewTextBoxColumn();
            unitname.Name = "Unit";
            unitname.DataPropertyName = "Unit";
            unitname.Width = 70;
            unitname.Visible = true;
            unitname.ReadOnly = true;
            dtv.Columns.Add(unitname);
           
        }
        private void populateDataToGrid(DataGridView dtv, string substore)
        {

            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0, rowindex = 1;
            dgvSubstoreStock.Visible = true;
            dgvSubstoreStock.Rows.Clear();
            list = new List<SubstoreDrugs>();
            list.Clear();
            list.AddRange(phrSr.GetSubStoreDrugs(substore).ToList());
            foreach (SubstoreDrugs data in list)
            {
                string[] row = new string[] { rowindex.ToString(),
                                              data.DrugMaster.ID,
                                              data.DrugMaster.Name,
                                             
                                              data.DrugMaster.DrugGroup.Name,
                                             
                                              data.DrugMaster.StockQty.ToString(),
                                              data.DrugMaster.DrugUnit.Name

                 };

                AddRowsToCollection(dgvSubstoreStock, row, index);
                index++;
                rowindex++;
            }


        }

        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            populateDataToGrid(dgvSubstoreStock,cboSubstore.SelectedValue.ToString());
        }
        private void SearchListView(IEnumerable<SubstoreDrugs> oResults, string searchString = "")
        {
            short index = 0, rowindex = 1;
            IEnumerable<SubstoreDrugs> query;
            if (oResults != null)
            {
                if (!(searchString.Length > 0))
                {
                    query = oResults;
                }
                else
                {
                    query = (from oRes in oResults
                             where oRes.DrugMaster.Name.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select oRes);
                }

                dgvSubstoreStock.Rows.Clear();
                foreach (SubstoreDrugs data in query)
                {
                    string[] row = new string[] { rowindex.ToString(),
                                              data.DrugMaster.ID,
                                              data.DrugMaster.Name,
                                             
                                              data.DrugMaster.DrugGroup.Name,
                                             
                                              data.DrugMaster.StockQty.ToString(),
                                              data.DrugMaster.DrugUnit.Name
                                              };
                    AddRowsToCollection(dgvSubstoreStock, row, index);
                    index++;
                    rowindex++;
                }
                //dgvSubstoreStock.AllowUserToAddRows = false;
            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport(cboSubstore.SelectedValue.ToString());
        }
        private void PrintReport(string phrid)
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StockDetailsReport;
            ofrmReportViewer.ReportTitle = "Sub Pharmacy Stock";
            ofrmReportViewer.Pharmacy = cboSubstore.SelectedValue.ToString();
            ofrmReportViewer.ViewReport();
        }
       
        private void cboSubstore_SelectedIndexChanged(object sender, EventArgs e)
        {
            populateDataToGrid(dgvSubstoreStock, cboSubstore.SelectedValue.ToString());
            txtItem.Text = string.Empty;
        }

        private void btnDrugSearch_Click(object sender, EventArgs e)
        {
            SearchListView(list, txtItem.Text);
        }

        private void txtItem_Leave(object sender, EventArgs e)
        {
            SearchListView(list, txtItem.Text);
        }
    }
}
