using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using AH.DUtility;
using AH.ModuleController.UI.PHRMS.Reports.Viewer;
using AH.ModuleController.PHRMSSR;

namespace AH.ModuleController.UI.PHRMS.Forms
{
    public partial class frmTransferReturn : AH.Shared.UI.frmSmartFormStandard
    {
        PHRMSSR.PHRMSWSClient phrSr = new PHRMSSR.PHRMSWSClient();
        private TextBox editingBox; //I cant find where the gridView holds the reference
        public frmTransferReturn()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lblFromPharID.DataBindings.Clear();
            lblFromPharmacy.DataBindings.Clear();
            lblToPharID.DataBindings.Clear();
            lblToPharName.DataBindings.Clear();
            lblGRN.DataBindings.Clear();
            lblGRN.DataBindings.Add("Text", phrSr.GetTRRDetails(txtTrrID.Text).ToList(), "MaterialReceive.MRRID");
            lblFromPharID.DataBindings.Add("Text", phrSr.GetTRRDetails(txtTrrID.Text).ToList(), "Warehouse.TypeID");
            lblFromPharmacy.DataBindings.Add("Text", phrSr.GetTRRDetails(txtTrrID.Text).ToList(), "Warehouse.TypeName");
            lblToPharID.DataBindings.Add("Text", phrSr.GetTRRDetails(txtTrrID.Text).ToList(), "Warehouse.ToTypeID");
            lblToPharName.DataBindings.Add("Text", phrSr.GetTRRDetails(txtTrrID.Text).ToList(), "Warehouse.ToTypeName");
            populateDataToGrid(dgvTransferReturn, txtTrrID.Text);
            txtRetID.Text = string.Empty;
        }
        private void populateDataToGrid(DataGridView dtv, string trrid)
        {
            short index = 0, rowindex = 1;

            dgvTransferReturn.Visible = true;
            dgvTransferReturn.Rows.Clear();
            List<TransferReceive> list = new List<TransferReceive>();
            list.Clear();
            list.AddRange(phrSr.GetTRRDetails(trrid).ToList());
            foreach (TransferReceive data in list)
            {
                string[] row = new string[] {  rowindex.ToString(),
                                               data.DrugMaster.ID,
                                               data.DrugMaster.Name,
                                               data.DrugMaster.DrugPackType.ID,
                                               data.DrugMaster.DrugUnit.ID,
                                               data.DrugMaster.DrugGroup.ID,
                                               data.DrugMaster.DrugCompany.ID,
                                               data.DrugMaster.DrugCompany.Name,
                                               data.DrugMaster.DrugGroup.Name,                                               
                                               data.DrugMaster.DrugUnit.Name,
                                               data.DrugMaster.DrugPackType.Name,                                             
                                               data.DrugMaster.Urate.ToString(),
                                               data.DrugMaster.Slrate.ToString(),
                                               data.DrugMaster.VAT.ToString(),
                                               data.DrugMaster.Discount.ToString(),
                                               "0",
                                               data.TransferRequisition.RetQty.ToString(),
                                               data.MaterialReceive.BatchNo,
                                               data.MaterialReceive.ExpireDate.ToString("dd/MM/yyyy"),
                                               data.TransferRequisition.StockQty.ToString()

                 };
                AddRowsToCollection(dgvTransferReturn, row, index);
                index++;
                rowindex++;
            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }
        private void frmTransferReturn_Load(object sender, EventArgs e)
        {
            FormatGridProd(dgvTransferReturn);
            txtRetDate.Text = DateTime.Now.ToString();
        }
        private void FormatGridProd(DataGridView dtv)
        {

            dtv.AutoGenerateColumns = false;
            //dtv.EditMode = DataGridViewEditMode.EditOnKeystroke;
            //dtv.Location = new Point(lvPurchaseOrder.Location.X, lvPurchaseOrder.Location.Y);

            DataGridViewTextBoxColumn colSlno = new DataGridViewTextBoxColumn();
            colSlno.Name = "SNo";
            colSlno.DataPropertyName = "SNo";
            colSlno.Width = 50;
            colSlno.Visible = true;
            colSlno.ReadOnly = false;
            dtv.Columns.Add(colSlno);

            DataGridViewTextBoxColumn colDrugId = new DataGridViewTextBoxColumn();
            colDrugId.Name = "DRUGID";
            colDrugId.DataPropertyName = "DRUGID";
            colDrugId.Width = 70;
            colDrugId.Visible = true;
            dtv.Columns.Add(colDrugId);
            DataGridViewTextBoxColumn colDrugTitle = new DataGridViewTextBoxColumn();
            colDrugTitle.Name = "Brand Name";
            colDrugTitle.DataPropertyName = "DRUGNAME";
            colDrugTitle.Width = 210;
            colDrugTitle.ReadOnly = true;
            colDrugTitle.Visible = true;
            dtv.Columns.Add(colDrugTitle);

            DataGridViewTextBoxColumn colTypeID = new DataGridViewTextBoxColumn();
            colTypeID.Name = "TYPEID";
            colTypeID.DataPropertyName = "TYPEID";
            colTypeID.Width = 0;
            colTypeID.Visible = false;
            dtv.Columns.Add(colTypeID);

            DataGridViewTextBoxColumn colUnitID = new DataGridViewTextBoxColumn();
            colUnitID.Name = "UNITID";
            colUnitID.DataPropertyName = "UNITID";
            colUnitID.Width = 0;
            colUnitID.Visible = false;
            dtv.Columns.Add(colUnitID);

            DataGridViewTextBoxColumn colGroupID = new DataGridViewTextBoxColumn();
            colGroupID.Name = "GROUPID";
            colGroupID.DataPropertyName = "GROUPID";
            colGroupID.Width = 0;
            colGroupID.Visible = false;
            dtv.Columns.Add(colGroupID);

            DataGridViewTextBoxColumn colCompanyID = new DataGridViewTextBoxColumn();
            colCompanyID.Name = "COMPANYID";
            colCompanyID.DataPropertyName = "COMPANYID";
            colCompanyID.Width = 0;
            colCompanyID.Visible = false;
            dtv.Columns.Add(colCompanyID);
            DataGridViewTextBoxColumn colCompanyTitle = new DataGridViewTextBoxColumn();
            colCompanyTitle.Name = "Company";
            colCompanyTitle.DataPropertyName = "COMPANYNAME";
            colCompanyTitle.Width = 200;
            colCompanyTitle.Visible = true;
            colCompanyTitle.ReadOnly = true;
            dtv.Columns.Add(colCompanyTitle);

            DataGridViewTextBoxColumn colGroupTitle = new DataGridViewTextBoxColumn();
            colGroupTitle.Name = "Generic Name";
            colGroupTitle.DataPropertyName = "GROUPNAME";
            colGroupTitle.Width = 230;
            colGroupTitle.Visible = true;
            colGroupTitle.ReadOnly = true;
            dtv.Columns.Add(colGroupTitle);

            DataGridViewTextBoxColumn colUnitName = new DataGridViewTextBoxColumn();
            colUnitName.Name = "Unit";
            colUnitName.DataPropertyName = "UNITNAME";
            colUnitName.Width = 0;
            colUnitName.Visible = false;
            colUnitName.ReadOnly = true;
            dtv.Columns.Add(colUnitName);

            DataGridViewTextBoxColumn colPackName = new DataGridViewTextBoxColumn();
            colPackName.Name = "Unit Pack";
            colPackName.DataPropertyName = "PACKNAME";
            colPackName.Width = 0;
            colPackName.Visible = false;
            colPackName.ReadOnly = true;
            dtv.Columns.Add(colPackName);

            DataGridViewTextBoxColumn colUrate = new DataGridViewTextBoxColumn();
            colUrate.Name = "Rate";
            colUrate.DataPropertyName = "Rate";
            colUrate.Width = 0;
            colUrate.Visible = false;
            dtv.Columns.Add(colUrate);

            DataGridViewTextBoxColumn colSlrate = new DataGridViewTextBoxColumn();
            colSlrate.Name = "SlRate";
            colSlrate.DataPropertyName = "SlRate";
            colSlrate.Width = 0;
            colSlrate.Visible = false;
            dtv.Columns.Add(colSlrate);

            DataGridViewTextBoxColumn colvat = new DataGridViewTextBoxColumn();
            colvat.Name = "Vat";
            colvat.DataPropertyName = "Vat";
            colvat.Width = 0;
            colvat.Visible = false;
            dtv.Columns.Add(colvat);

            DataGridViewTextBoxColumn colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "Disc";
            colDiscount.DataPropertyName = "Disc";
            colDiscount.Width = 0;
            colDiscount.Visible = false;
            dtv.Columns.Add(colDiscount);

            DataGridViewTextBoxColumn colretqty = new DataGridViewTextBoxColumn();
            colretqty.Name = "RetQty";
            colretqty.DataPropertyName = "RetQty";
            colretqty.Width = 60;
            colretqty.ReadOnly = false;
            colretqty.DefaultCellStyle.Format = "0.00##";
            dtv.Columns.Add(colretqty);

            DataGridViewTextBoxColumn coltrrqty = new DataGridViewTextBoxColumn();
            coltrrqty.Name = "RemQty";
            coltrrqty.DataPropertyName = "RemQty";
            coltrrqty.Width = 50;
            coltrrqty.ReadOnly = true;
            coltrrqty.DefaultCellStyle.Format = "0.00##";
            dtv.Columns.Add(coltrrqty);

            DataGridViewTextBoxColumn colBatchID = new DataGridViewTextBoxColumn();
            colBatchID.Name = "BatchID";
            colBatchID.DataPropertyName = "BatchID";
            colBatchID.Width = 70;
            colBatchID.ReadOnly = true;
            colBatchID.Visible = true;
            dtv.Columns.Add(colBatchID);

            DataGridViewTextBoxColumn colExpDate = new DataGridViewTextBoxColumn();
            colExpDate.Name = "ExpireDate";
            colExpDate.DataPropertyName = "ExpireDate";
            colExpDate.Width = 90;
            colExpDate.ReadOnly = true;
            colExpDate.Visible = true;
            dtv.Columns.Add(colExpDate);

            DataGridViewTextBoxColumn colStockQty = new DataGridViewTextBoxColumn();
            colStockQty.Name = "StockQty";
            colStockQty.DataPropertyName = "StockQty";
            colStockQty.Width = 80;
            colStockQty.ReadOnly = true;
            colStockQty.Visible = true;
            dtv.Columns.Add(colStockQty); 

            //DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            //checkBoxColumn.HeaderText = "";
            //checkBoxColumn.Width = 18;
            //checkBoxColumn.Visible = true;
            //checkBoxColumn.Name = "checkBoxColumn";
            //dtv.Columns.Insert(18, checkBoxColumn);


            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Width = 60;
            //Deletelink.LinkBehavior = LinkBehavior.SystemDefault;
            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);

        }

        private void dgvTransferReturn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {
                int selRowIndex = e.RowIndex;
                if (selRowIndex < 0)
                {
                    dgvTransferReturn.Rows.Clear();
                }
                else
                {
                    dgvTransferReturn.Rows.RemoveAt(selRowIndex);
                }

            }
        }

        private void dgvTransferReturn_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == dgvTransferReturn.Columns["RetQty"].Index)
            {
                dgvTransferReturn.Rows[e.RowIndex].ErrorText = "";
                float newInteger;

                // Don't try to validate the 'new row' until finished  
                // editing since there 
                // is not any point in validating its initial value. 
                if (dgvTransferReturn.Rows[e.RowIndex].IsNewRow) { return; }
                if (!float.TryParse(e.FormattedValue.ToString(),
                    out newInteger) || newInteger < 0)
                {
                    e.Cancel = true;
                    dgvTransferReturn.Rows[e.RowIndex].ErrorText = "the value must be a Positive integer";
                }
            }
        }

        private void dgvTransferReturn_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvTransferReturn.CurrentCell.ColumnIndex < 0) //i dont know if it ever fires with -1, so to be safe
                return;
            if (dgvTransferReturn.CurrentCell.ColumnIndex != dgvTransferReturn.Columns["RetQty"].Index) //not our numeric column
                return;
            TextBox tb = (dgvTransferReturn.EditingControl as TextBox);
            if (tb == null)
            {
                System.Diagnostics.Debugger.Break(); //you changed it to a non TextBox control. Add more support
                return;
            }
            editingBox = tb;
            tb.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            tb.TextChanged += new EventHandler(tb_TextChanged);
        }

        private void dgvTransferReturn_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (editingBox != null)
            {
                //Need to clean up our event handlers so the other columns can have string values
                editingBox.KeyPress -= new KeyPressEventHandler(tb_KeyPress);
                editingBox.TextChanged -= new EventHandler(tb_TextChanged);
                editingBox = null;
                
            }
        }
        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar))
                e.Handled = true;
        }
        void tb_TextChanged(object sender, EventArgs e)
        {
            //This handles if they paste crap in the textbox since that doesn't fire the KeyDown event
            TextBox tb = (sender as TextBox);
            int i;
            if (!string.IsNullOrEmpty(tb.Text) && !int.TryParse(tb.Text, out i))
            {
                StringBuilder sb = new StringBuilder();
                for (int i1 = 0; i1 < tb.Text.Length; i1++)
                {
                    if (char.IsNumber(tb.Text[i1]))
                        sb.Append(tb.Text[i1]);
                }
                tb.Text = sb.ToString();
            }
        }
        private void PrintReport(string retid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.TRReturnReport;
            ofrmreportviewer.RETID = retid;
            ofrmreportviewer.ReportTitle = "Transfer Return";
            ofrmreportviewer.ViewReport();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //List<string> vf = new List<string>() { "" };
            //Control control = Utility.ReqFieldValidator(this, vf);
            
            //if (control != null)
            //{
            //    MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    control.Focus();
            //    return;
            //}
            if (dgvTransferReturn.Rows.Count == 0)
            {
                MessageBox.Show("Please Select Item ");
                return;
            }
            foreach (DataGridViewRow i in dgvTransferReturn.Rows)
            {
                if (float.Parse(i.Cells["RetQty"].Value.ToString()) == 0)
                {
                    MessageBox.Show("Please insert ReturnQty");
                    return;
                }
                if (float.Parse(i.Cells["RetQty"].Value.ToString()) > float.Parse(i.Cells["RemQty"].Value.ToString()))
                {
                    MessageBox.Show("Return Qty can not exceed more than RemQty");
                    return;
                }
                if (float.Parse(i.Cells["RetQty"].Value.ToString()) > float.Parse(i.Cells["StockQty"].Value.ToString()))
                {
                    MessageBox.Show("Return Qty can not exceed more than StockQty");
                    return;
                }
                //if (float.Parse(i.Cells["RetQty"].Value.ToString()) > float.Parse(i.Cells["IssQty"].Value.ToString()))
                //{
                //    MessageBox.Show("Quantity Exceeded");
                //    return;
                //}
            }
            try
            {
                
                TransferReturn issueObj = this.populateTransferReturn();

                string i = phrSr.SaveTransferReturn(issueObj);


                if (i == "0")
                {
                    MessageBox.Show("Sorry! This transaction is not saved " + i.ToString(), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtRetID.Text = i;
                    PrintReport(i);
                    btnSave.Enabled = false;
                    dgvTransferReturn.Rows.Clear();
                    lblGRN.Text = string.Empty;
                  
                }
            }
            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private TransferReturn populateTransferReturn()
        {
            TransferReturn oret = new TransferReturn();
            oret.ReturnDate = DateTime.Parse(txtRetDate.Text);
            oret.ReturnType = "01";
            oret.ReturnFrom = "01";
            oret.ReturnCause = "01";
            oret.Remarks = txtRemarks.Text;

            TransferReceive otrec = new TransferReceive();
            otrec.ID = txtTrrID.Text;
            oret.TransferReceive = otrec;

            MaterialReceive omrr = new MaterialReceive();
            omrr.MRRID = lblGRN.Text;
            omrr.TransactionType = "RT";
            oret.MaterialReceive = omrr;

            PhWarehouse ph = new PhWarehouse();
            ph.TypeID = lblToPharID.Text;
            ph.ToTypeID = lblFromPharID.Text;
            oret.Warehouse = ph;


            string IssueString = "";

            foreach (DataGridViewRow dr in dgvTransferReturn.Rows)
            {
                IssueString += dr.Cells[1].Value.ToString() + "," + dr.Cells[3].Value.ToString() + "," + dr.Cells[4].Value.ToString() + "," + dr.Cells[5].Value.ToString() + "," + dr.Cells[6].Value.ToString() + "," + dr.Cells[11].Value.ToString() + "," + dr.Cells[12].Value.ToString() + "," + dr.Cells[13].Value.ToString() + "," + dr.Cells[14].Value.ToString() + "," + dr.Cells[15].Value.ToString() + "," + dr.Cells[18].Value.ToString() + "," + dr.Cells[17].Value.ToString();
                IssueString += ";";
            }
            oret.ReturnDetails = IssueString;
            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oret.EntryParameter = ep;


            return oret;
        }

        private void btnReportPreview_Click(object sender, EventArgs e)
        {
            PrintReport(txtRetID.Text);
        }
    }
}
