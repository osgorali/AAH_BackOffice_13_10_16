using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.INVMSSR;
using AH.ModuleController.UI.InvMS.Reports.Viewer;
using System.Globalization;

namespace AH.ModuleController.UI.InvMS.Reports.ParameterForms
{
    public partial class frmInvMSReportManager : AH.Shared.UI.frmSmartFormReportStandard
    {
        INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();
        public frmInvMSReportManager()
        {
            InitializeComponent();
        }


        #region ViewerObjects

       

        
        private void StockDetails()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StockDetails;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.ReportTitle = "Center Stock Value Report";
            ofrmReportViewer.ViewReport();
        }
       

        private void StockReportGroupwise()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StockReportGroupwise;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Stock Report";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();
        }
        private void ProductLedger()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.ProductLedger;
            ofrmReportViewer.StoreType = cboParam2.SelectedValue.ToString(); 
            ofrmReportViewer.ProductID = txtParam2.Text;
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "PRODUCT LEDGER";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();
        }
       
    
        private void StoreLedgerReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StoreLedgerReport;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);            
            ofrmReportViewer.ReportTitle = "Store Ledger(Details)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void StoreLedSummaryReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StoreLedgerSumReport;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Central Store Summary Ledger(Inventory)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
       
        private void StoreLedSumByItemReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StoreSumLedgerByItem;
            ofrmReportViewer.ProductID = txtParam2.Text;
            ofrmReportViewer.StoreType = cboParam2.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Central Store Summary Ledger(Itemwise)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void PRPOTrackReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.PRPOTrack;
            ofrmReportViewer.Group = cboParam3.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Lead Time Report";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        
        private void StoreLedSumGroupwise()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.StoreLedgerByGroup;
            ofrmReportViewer.Group = cboParam5.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Central Store Summary Groupwise(Inventory)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void SubstoreSummaryReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.SubstoreSummary;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "Substore Summary Report(Inventory)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
        private void POReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.POReport;
            ofrmReportViewer.POID = txtParam1.Text;
            ofrmReportViewer.ReportTitle = "PURCHASE ORDER";
            ofrmReportViewer.ViewReport();
        }
        private void PRReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.PrReport;
            ofrmReportViewer.PRID = txtParam1.Text;
            ofrmReportViewer.ReportTitle = "Purchase Requisition(PR)";
            ofrmReportViewer.ViewReport();
        }
      
        private void TRReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.TRReport;
            ofrmReportViewer.TRID = txtParam1.Text;
            ofrmReportViewer.ReportTitle = "Store Requisition";
            ofrmReportViewer.ViewReport();
        }
        private void POReportDateWise()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.POReportDateWise;
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "PO Report";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();

        }
       
    
    
       
        private void MrrReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.MrrReport;
            ofrmReportViewer.MrrID = txtParam1.Text;
            ofrmReportViewer.ReportTitle = "MRR Report";
            ofrmReportViewer.ViewReport();
        }
        private void PurchaseRet()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.PurchaseRet;
            ofrmReportViewer.RETID = txtParam1.Text;
            ofrmReportViewer.ReportTitle = "Purchase Return";
            ofrmReportViewer.ViewReport();
        }
       
       
      
        private void POTermsCondition()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.POTermsConditions;
            ofrmReportViewer.POID = txtParam1.Text;
            //ofrmReportViewer.ReportTitle = "PURCHASE ORDER";
            ofrmReportViewer.ViewReport();
        }

        private void GRNReportDateWise()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.MrrDetailsReport;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "GRN Report Details";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();
        }
        private void GRNDetGroupwise()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.GRNDetailGroupwise;
            ofrmReportViewer.StoreType = cboParam1.SelectedValue.ToString();
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewer.ReportTitle = "GRN Report Details(Groupwise)";
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ParamDateFrom = Convert.ToString(dtStartDate.Text);
            ofrmReportViewer.ParamDateTo = Convert.ToString(dtEndDate.Text);
            ofrmReportViewer.ViewReport();
        }
       
      
        private void InventoryStockAll()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.InventoryStockAll;
            ofrmReportViewer.ReportTitle = "Stock of Inventory Material";
            ofrmReportViewer.ViewReport();
        }
       
      
        #endregion

        #region PrintViewReport
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (tabselector.SelectedIndex == 0)
                {
                    if (rdoPOReport.Checked == true)
                    {
                        POReport();
                        //rdoPOReport.Checked = false;
                    }
                    if (rdoPrReport.Checked == true)
                    {
                        PRReport();
                        //rdoPrReport.Checked = false;
                    }
                    if (rdoPOReportDateWise.Checked == true)
                    {
                        POReportDateWise();
                        //rdoPOReportDateWise.Checked = false;
                    }
                    if (rdoMrrReport.Checked == true)
                    {
                        MrrReport();
                        // rdoMrrReport.Checked = false;
                    }
                    if (rdoPurchaseRet.Checked == true)
                    {
                        PurchaseRet();
                        // rdoMrrReport.Checked = false;
                    }
                    if (rdoGRNReport.Checked == true)
                    {
                        GRNReportDateWise();
                        //rdoGRNReport.Checked = false;
                    }
                    if (rdoGrnDetGrpwise.Checked == true)
                    {
                        GRNDetGroupwise();
                    }

                    if (rdoTRReport.Checked == true)
                    {
                        TRReport();
                    }                  
                }
                if (tabselector.SelectedIndex == 1)
                {
                    if (rdoStockReport.Checked == true)
                    {
                        StockDetails();
                    }

                  
                    if (rdoStockReportGroupwise.Checked == true)
                    {
                        StockReportGroupwise();
                    }
                    if (rdoProductLedger.Checked == true)
                    {
                        if (string.IsNullOrEmpty(txtParam2.Text))
                        {
                            MessageBox.Show("Item ID can not be empty");
                            return;
                        }
                        ProductLedger();
                    }
                    if (rdoStoreLedger.Checked == true)
                    {
                        StoreLedgerReport();
                    }

                    if (rdoSubstoreSummary.Checked == true)
                    {
                        SubstoreSummaryReport();
                    }
                    if (rdoInventoryStockAll.Checked == true)
                    {
                        InventoryStockAll();
                    }
                  
                   
                }
                if (tabselector.SelectedIndex == 2)
                {
                    if (rdoStoreLedgerSummary.Checked == true)
                    {
                        StoreLedSummaryReport();
                    }
                    if (rdoItemNamewise.Checked == true)
                    {
                        StoreLedSumByItemReport();
                    }
                    if (rdoStoreLedByGroup.Checked == true)
                    {
                        StoreLedSumGroupwise();
                    }

                    if (rdoReqTrackReport.Checked == true)
                    {
                        PRPOTrackReport();
                    }

                }
             
            }
           
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }
        #endregion

        #region GetDateOption

        public bool CheckDateOPtions()
        {
            if (cboDateType.Text != "")
            {
                if (cboDateType.Text != "None" && cboDateType.Text != "")
                {
                    DateTime startdate = Convert.ToDateTime(dtStartDate.Text);
                    DateTime enddate = Convert.ToDateTime(dtEndDate.Text);
                    if (startdate > enddate)
                    {
                        return false;
                    }
                }

            }
            return true;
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
        #endregion

        #region GridFormat

        private void FormatData(DataGridView dtv)
        {
            dtv.Height = 250;
            dtv.Width = 300;

            dtv.AutoGenerateColumns = false;
            dtv.EditMode = DataGridViewEditMode.EditProgrammatically;

            //dtv.Location = new Point(cboParam3.Location.X, cboParam3.Location.Y);

            DataGridViewTextBoxColumn ID = new DataGridViewTextBoxColumn();
            ID.Name = "ID";
            ID.DataPropertyName = "ID";
            ID.Width = 0;
            ID.Visible = false;
            dtv.Columns.Add(ID);

            DataGridViewTextBoxColumn Name = new DataGridViewTextBoxColumn();
            Name.Name = "Name";
            Name.DataPropertyName = "Name";
            Name.Width = 300;
            dtv.Columns.Add(Name);

        }
        private void FormatDataGrid(DataGridView dtv)
        {
            dtv.ColumnHeadersVisible = true;
            dtv.AllowUserToAddRows = false;
            dtv.EditMode = DataGridViewEditMode.EditProgrammatically;
            dtv.AutoGenerateColumns = false;

            //dtv.Location = new Point(txtSupplierName.Location.X, txtSupplierName.Location.Y);

            dtv.Columns[0].Name = "ID";
            dtv.Columns[0].DataPropertyName = "ID";
            dtv.Columns[0].Width = 0;
            dtv.Columns[0].Visible = false;
            dtv.Columns[0].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Italic);

            dtv.Columns[1].Name = "Name";
            dtv.Columns[1].DataPropertyName = "Name";
            dtv.Columns[1].Width = 300;
            dtv.Columns[1].Visible = true;
            dtv.Columns[1].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Italic);
            dtv.Columns[1].DefaultCellStyle.BackColor = Color.Beige;


        }

        private void setvaluesFromList(DataGridView dtv, object sender)
        {
            
            if (rdoProductLedger.Checked == true)
            {
                if (dtv.Rows.Count > 0)
                {
                    int currentRow = dtv.CurrentRow.Index;
                    currentRow--;

                    txtParam2.Text = dtv["ID", currentRow + 1].Value.ToString();
                    txtParam3.Text = dtv["NAME", currentRow + 1].Value.ToString();
                    dtv.Visible = false;
                    txtParam2.Focus();
                }
                else
                {
                    dtv.Visible = false;
                    txtParam2.Focus();
                }
            }

          
            if (rdoItemNamewise.Checked == true)
            {
                if (dtv.Rows.Count > 0)
                {
                    int currentRow = dtv.CurrentRow.Index;
                    currentRow--;

                    txtParam2.Text = dtv["ID", currentRow + 1].Value.ToString();
                    txtParam3.Text = dtv["NAME", currentRow + 1].Value.ToString();
                    dtv.Visible = false;
                    txtParam2.Focus();
                }
                else
                {
                    dtv.Visible = false;
                    txtParam2.Focus();
                }
            }
          
        }

        private void dgvItemList_KeyPress(object sender, KeyPressEventArgs e)
        {
            setvaluesFromList(dgvItemList, sender);
        }

        private void dgvItemList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (rdoProductLedger.Checked == true)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dgvItemList.Rows[e.RowIndex];
                    txtParam2.Text = row.Cells["ID"].Value.ToString();
                    txtParam3.Text = row.Cells["Name"].Value.ToString();
                    dgvItemList.Visible = false;
                    txtParam2.Focus();
                }

            }
            
            if(rdoItemNamewise.Checked == true)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dgvItemList.Rows[e.RowIndex];
                    txtParam2.Text = row.Cells["ID"].Value.ToString();
                    txtParam3.Text = row.Cells["Name"].Value.ToString();
                    dgvItemList.Visible = false;
                    txtParam2.Focus();
                }
            }
           
            //rdoStockTransDatewise
            //if(rdoStockDetailsReport.Checked == true)
            //{
            //    if (e.RowIndex >= 0)
            //    {
            //        DataGridViewRow row = this.dgvItemList.Rows[e.RowIndex];
            //        txtParam1.Text = row.Cells["ID"].Value.ToString();
            //        txtParam3.Text = row.Cells["Name"].Value.ToString();
            //        dgvItemList.Visible = false;
            //        txtParam1.Focus();
            //    }
            //}
        }

        #endregion

        #region FormLoad
        private void frmInvMSReportManager_Load(object sender, EventArgs e)
        {
            dgvItemList.Visible = false;

            cboDateType.SelectedIndex = 0;

            cboDateTypefrom.SelectedIndex = 0;
           
       

            rdoProductLedger.Checked = true;

            rdoPOReportDateWise.Checked = true;

            rdoPOReport.Checked = true;

            rdoMrrReport.Checked = true;

          

     

            rdoPOTerms.Checked = true;

            rdoPrReport.Checked = true;

         

            FormatData(dgvItemList);
            FormatDataGrid(dgvItemList);
            txtParam1.Text = string.Empty;
            lblParam2.Text = string.Empty;

            
            
            //txtParam2.ReadOnly = true;
        }

        #endregion

        #region GetItemList

        private void populateDataToGrid(DataGridView dtv, string groupname)
        {

            dgvItemList.Visible = true;

            List<GroupDetails> list = new List<GroupDetails>();

            list.AddRange(invSr.GetGroupList(groupname).ToList());
            dgvItemList.DataSource = list.Select(data => new { ID = data.ID, Name = data.Name }).ToList();
            this.dgvItemList.Focus();
        }



        private void pnlMain_MouseClick(object sender, MouseEventArgs e)
        {
            dgvItemList.Visible = false;
            //txtParam1.Text = string.Empty;
            //lblParam2.Text = string.Empty;
            //txtParam1.Select();
        }




       

        private void txtParam1_KeyDown(object sender, KeyEventArgs e)
        {
            if (rdoProductLedger.Checked == true)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int number2;

                    if (e.KeyCode == Keys.Enter)
                    {
                        if (int.TryParse(txtParam1.Text, out number2))
                        {
                            gbDateRange.Select();
                        }
                        else
                        {
                            populateDataToGrid(dgvItemList, txtParam1.Text);
                            dgvItemList.Focus();
                        }

                    }
                }
                if (e.KeyCode == Keys.Down)
                {
                    if (txtParam1.Text.Length == 0)
                    {
                        MessageBox.Show("Please put a valid name", Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                        txtParam1.Select();
                        return;

                    }
                    populateDataToGrid(dgvItemList, txtParam1.Text);
                    dgvItemList.Focus();
                }
            }
            
        }

        private void txtParam1_TextChanged(object sender, EventArgs e)
        {
            txtParam3.Text = string.Empty;
        }
        #endregion
       
        #region ProductLedger
        private void populateDataToList(DataGridView dtv, string itemname,string storeid)
        {

            dgvItemList.Visible = true;

            List<ItemMaster> list = new List<ItemMaster>();

            list.AddRange(invSr.GetItemsByName(itemname,storeid).ToList());
            if (list.Count > 0)
            {
                dgvItemList.DataSource = list.Select(data => new { ID = data.ID, Name = data.Name }).ToList();
                this.dgvItemList.Focus();
            }
            else
            {
                dgvItemList.Visible = false;
                MessageBox.Show("There is no item in this store");
                return;
            }
        }
        private void rdoProductLedger_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void txtParam2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int number2;

                if (e.KeyCode == Keys.Enter)
                {
                    if (int.TryParse(txtParam2.Text, out number2))
                    {
                        gbDateRange.Select();
                    }
                    else
                    {
                        populateDataToList(dgvItemList, txtParam2.Text,cboParam2.SelectedValue.ToString());
                        dgvItemList.Focus();
                    }

                }
            }
            if (e.KeyCode == Keys.Down)
            {
                if (txtParam2.Text.Length == 0)
                {
                    MessageBox.Show("Please put a valid name", Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    txtParam2.Select();
                    return;

                }
                populateDataToList(dgvItemList, txtParam2.Text, cboParam2.SelectedValue.ToString());
                dgvItemList.Focus();
            }
        }
       

        private void txtParam2_TextChanged(object sender, EventArgs e)
        {
            txtParam3.Text = string.Empty;
        }
        #endregion

        #region POReportDateWise
        private void rdoPOReportDateWise_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Visible = false;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam4.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

        }
        #endregion

        #region GetIssueReportDateWise
        private void rdoIssueReportDatewise_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        #endregion

        #region POReport
        private void rdoPOReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "PO ID :";

            this.txtParam1.Size = new System.Drawing.Size(173, 100);

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            txtParam1.Text = string.Empty;
        }
        #endregion

        #region MrrReport
        private void rdoMrrReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "GRN NO :";

            this.txtParam1.Size = new System.Drawing.Size(173, 100);

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            txtParam1.Text = string.Empty;

            
        }
        #endregion

        #region OpeningReport
        private void rdoOpeningReport_CheckedChanged(object sender, EventArgs e)
        {
            
        }
        #endregion

        #region IssueReport
        private void rdoIssueReport_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        #endregion

        #region StockDetails

        private void rdoStockReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = true;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = new BindingSource(invSr.GetStoreType(), null);
        }
        #endregion

        #region StockDetailsReport
        private void rdoStockDetailsReport_CheckedChanged(object sender, EventArgs e)
        {
            
        }
        #endregion

        #region POTermsConditions
        private void rdoPOTerms_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "PO ID :";

            txtParam1.Location = cboParam1.Location;
            this.txtParam1.Size = new System.Drawing.Size(173, 100);


            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            txtParam1.Text = string.Empty;
        }
        #endregion

        #region GetItemListGroupWise
        private void rdoItemList_CheckedChanged(object sender, EventArgs e)
        {
           
        }
       
        #endregion


        #region ItemListStoreType&GroupWise
        private void rdoItemStrtypeGrpwise_CheckedChanged(object sender, EventArgs e)
        {

           
        }
        

        #endregion
        private void cboParam3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboParam3.SelectedValue != null)
            {
                cboParam5.DisplayMember = "Name";
                cboParam5.ValueMember = "ID";
                cboParam5.DataSource = invSr.GetGroupByMajorGrp(cboParam4.SelectedValue.ToString(), cboParam3.SelectedValue.ToString());
            }
        }

        private void cboParam4_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboParam3.ValueMember = "MajorgrpID";
            cboParam3.DisplayMember = "Name";
            cboParam3.DataSource = invSr.GetMajorGrpByStrtype(cboParam4.SelectedValue.ToString());
        }
        #region PRReport
        private void rdoPrReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "PR ID :";

            this.txtParam1.Size = new System.Drawing.Size(173, 100);

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            

            txtParam1.Text = string.Empty;
        }
        #endregion

        #region StockReportGroupwise
        private void rdoStockReportGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam4.Visible = true;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = new BindingSource(invSr.GetStoreType(), null);
        }
        #endregion

        #region IssueReportGroupwise
        private void rdoIssueReportGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            
        }
        #endregion

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rdoGRNReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store Type:";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = true;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = true;
            cboParam4.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam1.ValueMember = "strTypeID";
            cboParam1.DisplayMember = "TypeTitle";
            cboParam1.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);
        }

        private void rdoProductLedger_CheckedChanged_1(object sender, EventArgs e)
        {
            txtParam2.Select();
            txtParam2.Text = string.Empty;
            txtParam3.Text = string.Empty;
            this.txtParam2.Size = new System.Drawing.Size(120, 100);

            lblParam1.Text = "Store :";
            lblParam2.Text = "Item ID :";
            lblParam3.Text = "Item Name :";

            cboParam2.Location = new System.Drawing.Point(620, 10);
            //txtParam2.Location = cboParam2.Location;   
            txtParam2.Location = new Point(620, 50);
            txtParam3.Location = new Point(620, 80);
            dgvItemList.Location = txtParam3.Location;

            cboParam2.ValueMember = "strTypeID";
            cboParam2.DisplayMember = "TypeTitle";
            cboParam2.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);

            lblParam1.Visible = true;
            lblParam2.Visible = true;
            lblParam3.Visible = true;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            txtParam2.Visible = true;
            txtParam3.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = true;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            lblParam2.Visible = true;
            lblParam5.Visible = false;
        }

        private void rdoDrReport_CheckedChanged(object sender, EventArgs e)
        {
            
            
        }
        public static string ConvertTo_ProperCase(string text)
        {
            TextInfo txt = new CultureInfo("en-US", false).TextInfo;
            return txt.ToUpper(text.ToLower());
        }

        private void txtParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            int x = txtParam1.SelectionStart;
            txtParam1.Text = ConvertTo_ProperCase(txtParam1.Text);
            txtParam1.SelectionStart = x;
            if (e.KeyChar == (char)Keys.Return)
            {
                btnPrint.Select();
            }
        }

        private void rdoIssueDetReport_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoStockReport_CheckedChanged_1(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = true;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = true;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam1.ValueMember = "strTypeID";
            cboParam1.DisplayMember = "TypeTitle";
            cboParam1.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);
        }

        private void rdoSubstore_CheckedChanged(object sender, EventArgs e)
        {
           
           
        }

        private void rdoTRReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "TR ID :";

            this.txtParam1.Size = new System.Drawing.Size(173, 100);

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            txtParam1.Text = string.Empty;
            
        }

        private void rdoTransferIssue_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoConsumptionReport_CheckedChanged(object sender, EventArgs e)
        {
            

        }

        private void rdoStoreLedger_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = true;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = new BindingSource(invSr.GetStoreType(), null);
        }

       
        private void rdoSubstoreSummary_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = true;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = new BindingSource(invSr.GetStoreTypeGMFM(), null);
        }

        private void rdoTransferRet_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoStockTransDatewise_CheckedChanged(object sender, EventArgs e)
        {
            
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

        private void rdoItemExpireReport_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoOtherReceive_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoStoreLedByGroup_CheckedChanged(object sender, EventArgs e)
        {
          
           
        }

       
        private void rdoSubstoreConsGrpwise_CheckedChanged(object sender, EventArgs e)
        {
           

        }

        private void rdoGeneralStoreSale_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdosalesReturn_CheckedChanged(object sender, EventArgs e)
        {
            
        }

      

        private void rdoReorderLevel_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoStockMonthCons_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoStoreLedgerSummary_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store :";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            grpCentreStrLedger.Visible = true;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = true;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);
            rdoReorderLevel.Checked = false;
            rdoReqTrackReport.Checked = false;
            rdoSubStoreLedgerDet.Checked = false;
            rdoReorderlblGrpwise.Checked = false;
        }

        private void rdoReqTrackReport_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store Type :";
            lblParam2.Text = "Major Group :";
            //lblParam3.Text = "Minor Group :";

            cboParam4.Location = new System.Drawing.Point(620, 20);

            cboParam3.Location = new System.Drawing.Point(620, 50);
            cboParam5.Location = new System.Drawing.Point(620, 80);
            //lblParam3.Location = new System.Drawing.Point(520, 80);

            lblParam1.Visible = true;
            lblParam2.Visible = true;
            lblParam6.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = true;
            cboParam4.Visible = true;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            lblParam2.Visible = true;
            lblParam3.Visible = false;
            lblParam5.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = invSr.GetStoreTypeInd("02").ToList();

            cboParam4.SelectedIndexChanged += cboParam4_SelectedIndexChanged;
            //cboParam3.SelectedIndexChanged += cboParam3_SelectedIndexChanged;

            rdoStoreLedgerSummary.Checked = false;
            rdoItemNamewise.Checked = false;
            rdoStoreLedByGroup.Checked = false;
        }

        private void rdoItemNamewise_CheckedChanged(object sender, EventArgs e)
        {
            txtParam2.Select();
            txtParam2.Text = string.Empty;
            txtParam3.Text = string.Empty;
            this.txtParam2.Size = new System.Drawing.Size(120, 100);

            lblParam1.Text = "Store :";
            lblParam2.Text = "Item ID :";
            lblParam3.Text = "Item Name :";

            cboParam2.Location = new System.Drawing.Point(620, 10);
            //txtParam2.Location = cboParam2.Location;   
            txtParam2.Location = new Point(620, 50);
            txtParam3.Location = new Point(620, 80);
            dgvItemList.Location = txtParam3.Location;

            cboParam2.ValueMember = "strTypeID";
            cboParam2.DisplayMember = "TypeTitle";
            cboParam2.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);

            lblParam1.Visible = true;
            lblParam2.Visible = true;
            lblParam3.Visible = true;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            txtParam2.Visible = true;
            txtParam3.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = true;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            lblParam2.Visible = true;
            lblParam5.Visible = false;
            rdoReorderLevel.Checked = false;
            rdoReqTrackReport.Checked = false;
            rdoReorderlblGrpwise.Checked = false;
        }

        private void rdoStoreLedByGroup_CheckedChanged_1(object sender, EventArgs e)
        {
            lblParam1.Text = "Store Type :";
            lblParam2.Text = "Major Group :";
            lblParam3.Text = "Minor Group :";

            cboParam4.Location = new System.Drawing.Point(620, 20);

            cboParam3.Location = new System.Drawing.Point(620, 50);
            cboParam5.Location = new System.Drawing.Point(620, 80);
            lblParam3.Location = new System.Drawing.Point(520, 80);

            lblParam1.Visible = true;
            lblParam2.Visible = true;
            lblParam6.Visible = false;
            lblParam3.Visible = true;
            lblParam4.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = true;
            cboParam4.Visible = true;
            cboParam5.Visible = true;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            lblParam2.Visible = true;
            lblParam3.Visible = true;
            lblParam5.Visible = false;

            cboParam4.ValueMember = "strTypeID";
            cboParam4.DisplayMember = "TypeTitle";
            cboParam4.DataSource = invSr.GetStoreTypeInd("02").ToList();

            cboParam4.SelectedIndexChanged += cboParam4_SelectedIndexChanged;
            cboParam3.SelectedIndexChanged += cboParam3_SelectedIndexChanged;
            rdoReorderLevel.Checked = false;
            rdoReqTrackReport.Checked = false;
            rdoReorderlblGrpwise.Checked = false;
        }

        private void rdoSaleReportDatewise_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoTotalCollUser_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoSalRetRepDatewise_CheckedChanged(object sender, EventArgs e)
        {
            
           
        }

        private void rdoPurchaseRet_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "RET NO :";

            this.txtParam1.Size = new System.Drawing.Size(173, 100);

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            txtParam1.Visible = true;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam4.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;
            txtParam1.Text = string.Empty;
        }

        private void rdoMaterialIssue_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoSubStoreLedgerDet_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoGrnDetGrpwise_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Text = "Store Type:";

            lblParam1.Visible = true;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = true;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = true;
            cboParam1.Visible = true;
            cboParam4.Visible = false;
            gbDateRange.Enabled = true;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;

            cboParam1.ValueMember = "strTypeID";
            cboParam1.DisplayMember = "TypeTitle";
            cboParam1.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);
        }

        private void rdoPatwiseIssue_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void rdoIPDConsumptionRep_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void rdoInventoryStockAll_CheckedChanged(object sender, EventArgs e)
        {
            lblParam1.Visible = false;
            lblParam2.Visible = false;
            lblParam3.Visible = false;
            lblParam4.Visible = false;
            lblParam6.Visible = false;
            lblParam7.Visible = false;
            txtParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam2.Visible = false;
            cboParam3.Visible = false;
            cboParam5.Visible = false;
            lblParam1.Visible = false;
            cboParam1.Visible = false;
            cboParam4.Visible = false;
            gbDateRange.Enabled = false;
            gbNextDateRange.Enabled = false;
            txtParam2.Visible = false;
            dgvItemList.Visible = false;
            lblParam2.Visible = false;
            lblParam5.Visible = false;
            txtParam2.Visible = false;
            txtParam3.Visible = false;            
        }

        private void rdoReorderlblGrpwise_CheckedChanged(object sender, EventArgs e)
        {
            
        }

    }
}
