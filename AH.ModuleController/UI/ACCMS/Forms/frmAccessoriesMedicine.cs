using AH.DUtility;
using AH.ModuleController.AccountsMSSR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AH.ModuleController.UI.ACCMS
{
    public partial class frmAccessoriesMedicine : AH.Shared.UI.frmSmartFormReportStandard
    {
        
        ACCMSWSClient accClnt = new ACCMSWSClient();
        public frmAccessoriesMedicine()
        {
            InitializeComponent();
        }
        private void LoadGridAndDtls(DataTable dt)
        {
            if (dt.Rows.Count == 0) { return; }
            try
            { 

                txtOPDBillableIssue.Text = dt.Rows[0]["PurchaseAmountOPDGM"].ToString();
                txtOPDBillableIssueReturn.Text = dt.Rows[0]["PurAmountGMOPDIssRet"].ToString();
                txtOPDMsuBillableIssue.Text = dt.Rows[0]["PurchaseAmountMSUOPDGM"].ToString();
                txtOPDMsuBilblssueReturn.Text = dt.Rows[0]["PurAmtMSUOPDIssRet"].ToString();
                txtIPDBillableIssue.Text = dt.Rows[0]["PurchaseAmountIPDGM"].ToString();
                txtIPDBillableIssueReturn.Text = dt.Rows[0]["PurAmountGMIPDIssRet"].ToString();
                txtIPDMsuBillableIssue.Text = dt.Rows[0]["PurchaseAmountMSUIPDGM"].ToString();
                txtIPDMsuBilblssueReturn.Text = dt.Rows[0]["PurAmtMSUIPDIssRet"].ToString();
                txtEMRBillableIssue.Text = dt.Rows[0]["PurchaseAmountEMRGM"].ToString();
                txtEMRBillableIssueReturn.Text = dt.Rows[0]["PurAmountGMEMRIssRet"].ToString();
                txtEmrMsuBillableIssue.Text = dt.Rows[0]["PurchaseAmountMSUEMRGM"].ToString();
                txtEMRMsuBilblssueReturn.Text = dt.Rows[0]["PurAmtMSUEMRIssRet"].ToString();
                txtGiftBillableIssue.Text = dt.Rows[0]["PurchaseAmountGiftShopGM"].ToString();
                txtGiftMsuBillableIssue.Text = dt.Rows[0]["PurchaseAmountMSUGiftGM"].ToString();
                txtGiftBillableIssueReturn.Text = dt.Rows[0]["PurAmountGMGiftIssRet"].ToString();
                txtGiftMsuBilblssueReturn.Text = dt.Rows[0]["PurAmtMSUGiftIssRet"].ToString();

            }
            catch { }
         

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {

            txtopdMedicine.Text = "0";
            txtIPDMedicine.Text = "0";
         //   txtBillable.Text = "0";
          //  txtMsuBillable.Text = "0";
           






            string strRefNo = accClnt.checkConsuomption(dateTimePicker1.Text);
            if (strRefNo != "0")
            {
                MessageBox.Show("Already Saved");
                return;
            }
            DataTable dts = new DataTable();
            dts = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetSCMConsumptionCost(dateTimePicker1.Text, dateTimePicker1.Text));
            //  if(dt.Rows.Count==0){MessageBox.Show("No record found!","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            if (dts.Rows.Count > 0)
            {
                LoadGridAndDtls(dts);
            }
            
            List<Medicine> list = accClnt.GetIPDMedicine(dateTimePicker1.Text, dateTimePicker1.Text).ToList();
            if (list.Count > 0)
            {
                txtIPDMedicine.Text = list[0].costamount;
            }


            List<Medicine> lstMedicine = accClnt.GetOPDMedicine(dateTimePicker1.Text, dateTimePicker1.Text).ToList();
            if (lstMedicine.Count > 0)
            {
                txtopdMedicine.Text = lstMedicine[0].costamount;
            }

            //List<Medicine> listAccessories = accClnt.GetAccesories(dateTimePicker1.Text, dateTimePicker1.Text).ToList();

            //if (listAccessories.Count > 0)
            //{
            //    txtBillable.Text = listAccessories[0].costamount;
            //}



            //List<Medicine> lstmsuAccessories = accClnt.GetMSUIPDAccesories(dateTimePicker1.Text, dateTimePicker1.Text).ToList();
            //if (lstmsuAccessories.Count > 0)
            //{
            //    txtMsuBillable.Text = lstmsuAccessories[0].costamount;
            //}

            //List<GiftShopCost> listGiftShopCost = accClnt.GetGiftShopCost(dateTimePicker1.Text, dateTimePicker1.Text).ToList();

            //if (listGiftShopCost.Count > 0)
            //{
            //    txtGiftShopCost.Text = listGiftShopCost[0].costamount;
            //}

            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(accClnt.GetDeptConsumpMedicine(dateTimePicker1.Text, dateTimePicker1.Text));
            // if (dt.Rows.Count == 0) { return; }

            //  List<GiftShopCost> listGiftShopCost = accClnt.GetGiftShopCost(dateTimePicker1.Text, dateTimePicker1.Text).ToList();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow r in dt.Rows)
                {
                    txtDeptConsCost.Text = r["dep_con_cost"].ToString();
                }

            }

            DataTable dtss = new DataTable();
            dtss = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(accClnt.GetEmarMedicine(dateTimePicker1.Text, dateTimePicker1.Text));
            if (dtss.Rows.Count > 0)
            {
                foreach (DataRow r in dtss.Rows)
                {
                    txtEmrMedicine.Text = r["costamount"].ToString();
                }



            }
        }
       

        private void btnPrint_Click(object sender, EventArgs e)
        {
            short k = 0;
            short p = 0;
            //short p1 = 0;
             var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
             if (strResponse == DialogResult.Yes)
             {
             
                p=
                        accClnt.SaveSCMConsForAllNew(dateTimePicker1.Text,
                    Convert.ToDouble(txtOPDBillableIssue.Text),
                    Convert.ToDouble(txtIPDBillableIssue.Text),
                    Convert.ToDouble(txtEMRBillableIssue.Text),
                    Convert.ToDouble(txtGiftBillableIssue.Text),
                    Convert.ToDouble(txtOPDBillableIssueReturn.Text),
                    Convert.ToDouble(txtIPDBillableIssueReturn.Text),
                    Convert.ToDouble(txtEMRBillableIssueReturn.Text),
                    Convert.ToDouble(txtGiftBillableIssueReturn.Text),
                    Convert.ToDouble(txtOPDMsuBillableIssue.Text),
                    Convert.ToDouble(txtIPDMsuBillableIssue.Text),
                    Convert.ToDouble(txtEmrMsuBillableIssue.Text),
                    Convert.ToDouble(txtGiftMsuBillableIssue.Text),
                    Convert.ToDouble(txtOPDMsuBilblssueReturn.Text),
                    Convert.ToDouble(txtIPDMsuBilblssueReturn.Text),
                    Convert.ToDouble(txtEMRMsuBilblssueReturn.Text),
                    Convert.ToDouble(txtGiftMsuBilblssueReturn.Text),
                     Convert.ToDouble(txtopdMedicine.Text),
                    Convert.ToDouble(txtIPDMedicine.Text),
                    Convert.ToDouble(txtEmrMedicine.Text),
                    Convert.ToDouble(txtDeptConsCost.Text),
          Utility.UserId, Utility.CompanyID, Utility.LocationID, Utility.MachineID);
          //      p = accClnt.SaveAccesorMedcnForConsAll(dateTimePicker1.Text, 
          //          Convert.ToDouble(txtopdMedicine.Text),
          //          Convert.ToDouble(txtIPDMedicine.Text),
          //0, 0, 0, Convert.ToDouble(txtDeptConsCost.Text),
          //Convert.ToDouble(txtEmrMedicine.Text),
    
          //Utility.UserId, Utility.CompanyID, Utility.LocationID, Utility.MachineID);
                 
                 

                 if (p==1)
                 {
                     MessageBox.Show("Process Successfull..");
                     //txtopdMedicine.Text = "0";
                     //txtIPDMedicine.Text = "0";
                     //txtBillable.Text = "0";
                     //txtMsuBillable.Text = "0";
                     //txtDeptConsCost.Text = "0";
                     //txtEmrMedicine.Text = "0";



                  
                   txtOPDBillableIssue.Text="0";
                    txtIPDBillableIssue.Text="0";
                    txtEMRBillableIssue.Text="0";
                    txtGiftBillableIssue.Text="0";
                   txtOPDBillableIssueReturn.Text="0";
                    txtIPDBillableIssueReturn.Text="0";
                    txtEMRBillableIssueReturn.Text="0";
                    txtGiftBillableIssueReturn.Text="0";
                    txtOPDMsuBillableIssue.Text="0";
                   txtIPDMsuBillableIssue.Text="0";
                   txtEmrMsuBillableIssue.Text="0";
                    txtGiftMsuBillableIssue.Text="0";
                    txtOPDMsuBilblssueReturn.Text="0";
                    txtIPDMsuBilblssueReturn.Text="0";
                    txtEMRMsuBilblssueReturn.Text="0";
                    txtGiftMsuBilblssueReturn.Text="0";
                    txtopdMedicine.Text="0";
                    txtIPDMedicine.Text="0";
                    txtEmrMedicine.Text="0";
                    txtDeptConsCost.Text="0";

                 }
                
             }
        }

        private void frmAccessoriesMedicine_Load(object sender, EventArgs e)
        {
        //     string connstring = Utility.GetConnectionString(Utility.Module.ACCMS);

          
        }
    }
}
