using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UI.UNI.Reports.Viewer;
using AH.ModuleController.UNISR;


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmSubstoreStockUNI : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        List<Substore> list;
        public frmSubstoreStockUNI()
        {
            InitializeComponent();
            cboSubstore.DisplayMember = "WhName";
            cboSubstore.ValueMember = "Whid";
            cboSubstore.DataSource = new BindingSource(invSr.GetWarehouseTypewise("0", "1"), null);
        }

        public frmSubstoreStockUNI(string substore)
        {
            InitializeComponent();
            cboSubstore.DisplayMember = "WhName";
            cboSubstore.ValueMember = "Whid";
            cboSubstore.DataSource = new BindingSource(invSr.GetWarehouseTypewise("0", "1"), null);

            var data = invSr.GetWarehouseTypewise("0", "1").ToList();
            string stor = (from f in data where f.Whid.ToString() == substore select f.WhName).FirstOrDefault();
            cboSubstore.Text = stor;
        }
        private void frmSubstoreStock_Load(object sender, EventArgs e)
        {
            FormatData(dgvSubstoreStock);

            cboDateTypefrom.SelectedIndex = 0;
            gbNextDateRange.Visible = false;
            gbDateRange.Visible = false;
            grpConsumption.Visible = false;
            btnEdit.Enabled = false;
            btnDateWiseCons.Enabled = false;
            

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
            colSlno.Width = 40;
            colSlno.Visible = true;
            colSlno.ReadOnly = true;
            dtv.Columns.Add(colSlno);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 60;
            itemid.Visible = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
            itemname.Width = 300;
            itemname.Visible = true;
            itemname.ReadOnly = true;
            dtv.Columns.Add(itemname);
            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Group";
            groupname.DataPropertyName = "Group";
            groupname.Width = 150;
            groupname.Visible = true;
            groupname.ReadOnly = true;
            dtv.Columns.Add(groupname);
            DataGridViewTextBoxColumn colpurstock = new DataGridViewTextBoxColumn();
            colpurstock.Name = "PurStockQty";
            colpurstock.DataPropertyName = "PurStockQty";
            colpurstock.Width = 100;
            colpurstock.Visible = true;
            colpurstock.ReadOnly = true;
            dtv.Columns.Add(colpurstock);
            DataGridViewTextBoxColumn purunitname = new DataGridViewTextBoxColumn();
            purunitname.Name = "PurUnit";
            purunitname.DataPropertyName = "PurUnit";
            purunitname.Width = 75;
            purunitname.Visible = true;
            purunitname.ReadOnly = true;
            dtv.Columns.Add(purunitname);
            DataGridViewTextBoxColumn colconstock = new DataGridViewTextBoxColumn();
            colconstock.Name = "ConStockQty";
            colconstock.DataPropertyName = "ConStockQty";
            colconstock.Width = 100;
            colconstock.Visible = true;
            colconstock.ReadOnly = true;
            dtv.Columns.Add(colconstock);
            DataGridViewTextBoxColumn conunitname = new DataGridViewTextBoxColumn();
            conunitname.Name = "ConsUnit";
            conunitname.DataPropertyName = "ConsUnit";
            conunitname.Width = 75;
            conunitname.Visible = true;
            conunitname.ReadOnly = true;
            dtv.Columns.Add(conunitname);


        }
        private void SearchListView(IEnumerable<Substore> oResults, string searchString = "")
        {
            short index = 0, rowindex = 1;
            IEnumerable<Substore> query;
            if (oResults != null)
            {
                if (!(searchString.Length > 0))
                {
                    query = oResults;
                }
                else
                {
                    query = (from oRes in oResults
                             where oRes.ItemMaster.Name.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select oRes);
                }

                dgvSubstoreStock.Rows.Clear();
                foreach (Substore data in query)
                {
                    string[] row = new string[] { rowindex.ToString(),
                                                  data.ItemMaster.ID,
                                                  data.ItemMaster.Name,                                            
                                                  data.ItemMaster.GroupDetails.Name,                                             
                                                  data.ItemMaster.purchaseStock.ToString(),
                                                  data.ItemMaster.Units.Name,
                                                  data.ItemMaster.ConsStock.ToString(),
                                                  data.ItemMaster.ConsUnitName
                                              };
                    AddRowsToCollection(dgvSubstoreStock, row, index);
                    index++;
                    rowindex++;
                }
                //dgvSubstoreStock.AllowUserToAddRows = false;
            }

        }
        private void populateDataToGrid(DataGridView dtv, string substore)
        {

            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0, rowindex = 1;
            dgvSubstoreStock.Visible = true;
            dgvSubstoreStock.Rows.Clear();
            list = new List<Substore>();
            list.Clear();



            //GetSubStoreStockUNI

            //list.AddRange(invSr.GetSubStoreStock(substore).ToList());
            list.AddRange(invSr.GetSubStoreStockUNI(substore).ToList());
            foreach (Substore data in list)
            {
                string[] row = new string[] { rowindex.ToString(),
                                              data.ItemMaster.ID,
                                              data.ItemMaster.Name,                                             
                                              data.ItemMaster.GroupDetails.Name,                                           
                                              data.ItemMaster.purchaseStock.ToString(),
                                              data.ItemMaster.Units.Name,
                                              data.ItemMaster.ConsStock.ToString(),
                                              data.ItemMaster.ConsUnitName

                 };

                AddRowsToCollection(dgvSubstoreStock, row, index);
                index++;
                rowindex++;
            }


        }

        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            try
            {
                dtv.Rows.Insert(index, row);
            }
            catch (Exception)
            {
            }
           
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            populateDataToGrid(dgvSubstoreStock, cboSubstore.SelectedValue.ToString());
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport(cboSubstore.SelectedValue.ToString());
        }
        private void PrintReport(string drid)
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.SubstoreQty;
            ofrmReportViewer.Store = cboSubstore.SelectedValue.ToString();
            ofrmReportViewer.ReportTitle = "Substore Stock Report Uniform";
            //vr.ParamDateFrom = dptStartDate.Value.ToString();
            //vr.ParamDateTo = dptEndDate.Value.ToString();
            //vr.ReportSecondParameter = "Date Range: " + Utility.FormatDateRange(dptStartDate.Text, dptEndDate.Text);

            ofrmReportViewer.ViewReport();
        }

        private void cboSubstore_SelectedIndexChanged(object sender, EventArgs e)
        {
            populateDataToGrid(dgvSubstoreStock, cboSubstore.SelectedValue.ToString());
            txtItem.Text = string.Empty;
        }

        private void txtItem_Leave(object sender, EventArgs e)
        {
            SearchListView(list, txtItem.Text);
        }
        private void PrintExpReport(string drid)
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StockExpireReport;
            ofrmReportViewer.Store = cboSubstore.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDay.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDay.Text);
            ofrmReportViewer.ReportTitle = "Expire Report";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDay.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDay.Text);
            ofrmReportViewer.ViewReport();

        }
        private void SubstoreDeptConsGrp(string group, string store)
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.SubStoreDeptConsGrpwise;
            ofrmReportViewer.Group = group;
            ofrmReportViewer.Store = store;
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Departmental Consumption(Storewise)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void SubstoreDeptConsAll(string store)
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.SubStoreDeptConsForAll;
            ofrmReportViewer.Store = store;
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Departmental Consumption(Storewise)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            PrintExpReport(cboSubstore.SelectedValue.ToString());
        }

        private void cboDateTypefrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime _dateTo = DateTime.Parse(DateTime.Now.ToString());
            string sTo = _dateTo.ToString("dd-MM-yyyy");
            dtStartDay.Text = sTo;

            if (cboDateTypefrom.Text == "Select Date")
            {
                DateTime _dFrom = DateTime.Parse(DateTime.Now.ToString());
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;
                dtEndDay.Text = sdFrom;
            }

            if (cboDateTypefrom.Text == "Next Six Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(+6);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtEndDay.Text = sdFrom;

            }

            if (cboDateTypefrom.Text == "Next One Year")
            {
                DateTime _dFrom = _dateTo.AddYears(+1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtEndDay.Text = sdFrom;

            }

            if (cboDateTypefrom.Text == "Next Two Year")
            {
                DateTime _dFrom = _dateTo.AddYears(+2);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtEndDay.Text = sdFrom;

            }

            if (cboDateTypefrom.Text == "Next Three Year")
            {
                DateTime _dFrom = _dateTo.AddYears(+3);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtEndDay.Text = sdFrom;

            }
        }

        private void chkExpReport_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkbox = sender as CheckBox;
            if (checkbox.Checked)
            {
                chkConsGrp.Checked = false;
                chkConsForAll.Checked = false;
                gbDateRange.Visible = false;
                gbNextDateRange.Visible = true;
                grpConsumption.Visible = false;
                btnEdit.Enabled = true;
                btnDateWiseCons.Enabled = false;
            }

        }
        private void cboMajorGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMajorGroup.SelectedValue != null)
            {
                cboGroup.DisplayMember = "Name";
                cboGroup.ValueMember = "ID";
                cboGroup.DataSource = invSr.GetGroupByMajorGrp(cboStoreType.SelectedValue.ToString(), cboMajorGroup.SelectedValue.ToString());
            }
        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboMajorGroup.ValueMember = "MajorgrpID";
            cboMajorGroup.DisplayMember = "Name";
            cboMajorGroup.DataSource = invSr.GetMajorGrpByStrtype(cboStoreType.SelectedValue.ToString());
        }

        private void cboDateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime _dateTo = DateTime.Parse(DateTime.Now.ToString());
            string sTo = _dateTo.ToString("dd-MM-yyyy");
            dtEndDate.Text = sTo;
            if (cboDateType.Text == "Select Date")
            {
                DateTime _dFrom = DateTime.Parse(DateTime.Now.ToString());
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }
            if (cboDateType.Text == "Last One Month")
            {
                DateTime _dFrom = _dateTo.AddDays(-30);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last Three Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-3);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last Six Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-6);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last One Year")
            {
                DateTime _dFrom = _dateTo.AddYears(-1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {

        }

        private void btnDateWiseCons_Click(object sender, EventArgs e)
        {
            if (chkConsGrp.Checked == true)
            {
                SubstoreDeptConsGrp(cboGroup.SelectedValue.ToString(), cboSubstore.SelectedValue.ToString());
            }
            else if (chkConsForAll.Checked == true)
            {
                SubstoreDeptConsAll(cboSubstore.SelectedValue.ToString());
            }
        }

        private void chkConsGrp_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkConsumptionGrp = sender as CheckBox;
            if (chkConsumptionGrp.Checked)
            {
                chkExpReport.Checked = false;
                chkConsForAll.Checked = false;
                gbNextDateRange.Visible = false;
                gbDateRange.Visible = true;
                grpConsumption.Visible = true;
                cboStoreType.ValueMember = "strTypeID";
                cboStoreType.DisplayMember = "TypeTitle";
                cboStoreType.DataSource = invSr.GetStoreType().ToList();
                cboStoreType.SelectedIndexChanged += cboStoreType_SelectedIndexChanged;
                cboMajorGroup.SelectedIndexChanged += cboMajorGroup_SelectedIndexChanged;
                btnDateWiseCons.Enabled = true;
                btnEdit.Enabled = false;
            }

        }

        private void chkConsForAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkConsumptionall = sender as CheckBox;
            if (chkConsumptionall.Checked)
            {
                chkExpReport.Checked = false;
                chkConsGrp.Checked = false;
                gbDateRange.Visible = true;
                grpConsumption.Visible = false;
                gbNextDateRange.Visible = false;
                btnDateWiseCons.Enabled = true;
                btnEdit.Enabled = false;
            }

        }
    }
}
