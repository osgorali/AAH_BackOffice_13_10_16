using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.ModuleController.UI.ACCMS.Reports.Viewer;
using AH.DUtility;

namespace AH.ModuleController.UI.ACCMS.Reports.ParameterForms
{
    public partial class frmACCMSReportMain : AH.Shared.UI.frmSmartFormReportStandard
    {
        public frmACCMSReportMain()
        {
            InitializeComponent();
           
        }
       
        private void treeview_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strTreeName = treeview.SelectedNode.Text;
            //switch (treeview.SelectedNode.Text)
            //{
                //case "Ledger Name":
                //frmACCMSReportLedger frm = new frmACCMSReportLedger();
                //frm.strSelection = "Ledger";
                //frm.ShowDialog();
            //    break ;
            //    case "Group Name":
            //    frmACCMSReportLedger frm1 = new frmACCMSReportLedger();
            //    frm1.strSelection = "Group";
            //    frm1.ShowDialog();
            //    break;


            //}
            if (strTreeName.ToString() == "Ledger Wise")
            {
                frmACCMSReportLedger frm = new frmACCMSReportLedger();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                groupBox2.Visible = false;
                frm.strSelection = "Ledger";
                chkDetails.Visible = false;
                frm.ShowDialog();
                //treeview.Selected = false;
            }
            else if (strTreeName == "Receipt && Payment Summary")
            {

                groupBox2.Visible = true;
                grpMrSelection.Visible = false;
                btnPrint.Visible = true;
                chkDetails.Visible = true;
            }
            else if (strTreeName.ToString() == "Party Payment Status")
            {
                frmACCMSReportLedger frm1 = new frmACCMSReportLedger();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                groupBox2.Visible = false;
                chkDetails.Visible = false;
                frm1.strSelection = "PartyPaymentStatus";
                frm1.ShowDialog();
            }
           

            else if (strTreeName.ToString() == "Group Wise")
            {
                frmACCMSReportLedger frm1 = new frmACCMSReportLedger();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                groupBox2.Visible = false;
                chkDetails.Visible = false;
                frm1.strSelection = "Group";
                frm1.ShowDialog();
            }
            else if (strTreeName.ToString() == "Voucher Wise")
            {
                frmACCMSReportvoucher frm = new frmACCMSReportvoucher();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                chkDetails.Visible = false;
                groupBox2.Visible = false;
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Final Accounts")
            {
                frmACCMSReportaccounts frm = new frmACCMSReportaccounts();
                grpMrSelection.Visible = false;
                groupBox2.Visible = false;
                chkDetails.Visible = false;
                btnPrint.Visible = false;
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Cost  Category")
            {
                frmACCMSRReportCostCategory frm = new frmACCMSRReportCostCategory();
                grpMrSelection.Visible = false;
                groupBox2.Visible = false;
                chkDetails.Visible = false;
                btnPrint.Visible = false;
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Cash Flow")
            {
                frmACCMSRReportCashflow frm = new frmACCMSRReportCashflow();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                chkDetails.Visible = false;
                groupBox2.Visible = false;
                frm.strSelection = "Cashflow";
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Revenue")
            {
                frmACCMSRReportHospitalColl frm = new frmACCMSRReportHospitalColl();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                chkDetails.Visible = false;
                groupBox2.Visible = false;
                frm.strSelection = "Revenue";
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Accounts Payable")
            {
                frmACCMSReportLedger frm = new frmACCMSReportLedger();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                chkDetails.Visible = false;
                groupBox2.Visible = false;
                frm.strSelection = "Payable";
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "Bank Reconcilation")
            {
                frmACCMSReportBankReconcilation frm = new frmACCMSReportBankReconcilation();
                grpMrSelection.Visible = false;
                btnPrint.Visible = false;
                chkDetails.Visible = false;
                groupBox2.Visible = false;
                frm.ShowDialog();
            }
            else if (strTreeName.ToString() == "DMR Report")
            {
                grpMrSelection.Visible = true ;
                groupBox2.Visible = false;
                txtMrNo.Visible = true ;
                chkDetails.Visible = false;
                txtMrNo.Focus();
                btnPrint.Visible = true;
            }
            else if (strTreeName.ToString() == "User Wise Collection")
            {
                grpMrSelection.Visible = false ;
                txtMrNo.Visible = false;
                groupBox2.Visible = true;
                btnPrint.Visible = true;
                chkDetails.Visible = false;
            }
            else if (strTreeName.ToString() == "Department Wise Revenue")
            {
                grpMrSelection.Visible = false;
                txtMrNo.Visible = false;
                groupBox2.Visible = true;
                btnPrint.Visible = true;
                chkDetails.Visible = false;
            }
            else if (strTreeName.ToString() == "OPD Diagnostic Service")
            {
                grpMrSelection.Visible = false;
                txtMrNo.Visible = false;
                groupBox2.Visible = true;
                btnPrint.Visible = true;
                chkDetails.Visible = false;
            }
            else if (strTreeName.ToString() == "Patient Inventory Consumtion")
            {
                grpMrSelection.Visible = false;
                txtMrNo.Visible = false;
                groupBox2.Visible = true;
                btnPrint.Visible = true;
                chkDetails.Visible = false;
            }
        
        }

        private void frmACCMSReportMain_Load(object sender, EventArgs e)
        {
  

            //if (Utility.UserId == "1036")
            //{
            //    this.Left = 400;
            //    treeview.Nodes.Clear();
            //    treeview.Nodes.Add("Reports");
            //    treeview.Nodes[0].Nodes.Add("Ledger Wise");
            //    treeview.ExpandAll();
            //}
            //else
            //{
                this.Left = 400;
                treeview.Nodes.Clear();
                treeview.Nodes.Add("Reports");
                treeview.Nodes[0].Nodes.Add("Ledger Wise");
                treeview.Nodes[0].Nodes.Add("Party Payment Status");
                treeview.Nodes[0].Nodes.Add("Group Wise");
                treeview.Nodes[0].Nodes.Add("Voucher Wise");
                //tvReport.Nodes[0].Nodes.Add("Collection From Staff");
                treeview.Nodes[0].Nodes.Add("Final Accounts");
                treeview.Nodes[0].Nodes.Add("Cost  Category");
                treeview.Nodes[0].Nodes.Add("Cash Flow");
                treeview.Nodes[0].Nodes.Add("Accounts Payable");
                treeview.Nodes[0].Nodes.Add("Bank Reconcilation");
                treeview.Nodes[0].Nodes.Add("Receipt && Payment Summary");

                treeview.Nodes.Add("MIS Reports");
                treeview.Nodes[1].Nodes.Add("Revenue");
                treeview.Nodes[1].Nodes.Add("DMR Report");
                treeview.Nodes[1].Nodes.Add("User Wise Collection");
                treeview.Nodes[1].Nodes.Add("OPD Diagnostic Service");
                treeview.Nodes[1].Nodes.Add("Department Wise Revenue ");
                treeview.Nodes[1].Nodes.Add("Patient Inventory Consumtion");
                treeview.ExpandAll();
          //  }

        


        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string strTreeName = treeview.SelectedNode.Text;
            if (strTreeName == "User Wise Collection")
            {
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.userwisecollection;
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.ShowDialog();
            }
            else if (strTreeName == "OPD Diagnostic Service")
            {
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.opddiagnosticservice;
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.ShowDialog();
            }
            else if (strTreeName == "Department Wise Revenue")
            {
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.departmentwisRevenue;
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.ShowDialog();
            }
            else if (strTreeName == "Receipt && Payment Summary")
            {
                int intDetails = 0;
                if (chkDetails.Checked==true)
                {
                    intDetails = 1;
                }
                else
                {
                    intDetails = 0;
                }
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.RVPVSumm;
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.intDetails = intDetails;
                frm.ShowDialog();
            }
            else if (txtMrNo.Text != "")
            {
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.IPDTest;
                frm.WhereCondition = txtMrNo.Text;
                frm.ShowDialog();
            }
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        




    }
}
