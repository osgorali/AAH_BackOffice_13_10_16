using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace AH.ModuleController.UI.ACCMS.MyClass
{
    public static class util
    {
        public static string GetConnectionString(util.Module module)
        {
            string str = "";
            // string pws = "aghit", db = "tserver";
            string pws = "aghitxyz", db = "ahdb";
            switch (module)
            {

                case util.Module.Admin:
                    str = "User ID=agh_acms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.RegMIS:
                    str = "User ID=agh_pat_reg; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.IPDMIS:
                    str = "User ID=agh_ipd; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.OPDMIS:
                    str = "User ID=agh_opd; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.DMSMIS:
                    str = "User ID=agh_dms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.HRMMIS:
                    str = "User ID=agh_hrm; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.DRSMIS:
                    str = "User ID=agh_drs; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.PRMIS:
                    str = "User ID=agh_prms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.RPTMIS:
                    str = "User ID=agh_rptms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ACCMS:
                    str = "User ID=agh_accms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ACMS:
                    str = "User ID=agh_acms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ADMIS:
                    str = "User ID=agh_adms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.PHRMIS:
                    str = "User ID=agh_phrms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.APMS:
                    str = "User ID=agh_apms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.INVMS:
                    str = "User ID=agh_invms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.OPRMIS:
                    str = "User ID=agh_ipd; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ATMS:
                    str = "User ID=agh_atms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.FnBMS:
                    str = "User ID=agh_fnbms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.EPMS:
                    str = "User ID=agh_dms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.PBS:
                    str = "User ID=agh_accms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.MIS:
                    str = "User ID=agh_Mis; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.EP:
                    str = "User ID=agh_hrm; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ACCMSNEW:
                    str = "User ID=agh_accms_new; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.MRD:
                    str = "User ID=agh_accms_new; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.BB:
                    str = "User ID=agh_accms_new; password=" + pws + "; Data Source=" + db + ";;";
                    break;
                case util.Module.TMSH:
                    str = "User ID=agh_Tmsh; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.CPMS:
                    str = "User ID=agh_cpms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.FIN:
                    str = "User ID=agh_fin; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.ONLINE_APMS:
                    str = "User ID=agh_online_apms; password=" + pws + "; Data Source=" + db + ";";
                    break;
                case util.Module.LAB_INTERFACE:
                    str = "User ID=agh_lab_intgr; password=operation71; Data Source=" + db + ";";
                    break;
                case util.Module.PAYROLL:
                    str = "User ID=agh_payroll; password=" + pws + "; Data Source=" + db + ";";
                    break;
            }
            return str;
        }
        public enum Module
        {
            Admin,
            RegMIS,
            IPDMIS,
            OPDMIS,
            DMSMIS,
            HRMMIS,
            DRSMIS,
            PRMIS,
            RPTMIS,
            ACCMS,
            ACMS,
            ADMIS,
            PHRMIS,
            APMS,
            INVMS,
            OPRMIS,
            NWMS,
            ATMS,
            FnBMS,
            DIETMIS,
            EPMS,
            HKMS,
            PBS,
            MIS,
            EP,
            ACCMSNEW,
            MRD,
            BB,
            TMSH,
            CPMS,
            FIN,
            ONLINE_APMS,
            LAB_INTERFACE,
            PAYROLL
        }
        public static string Decrypt(string cipherString, string key)
        {
            bool flag = true;
            byte[] inputBuffer = Convert.FromBase64String(cipherString);
            byte[] numArray;
            if (flag)
            {
                MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
                numArray = cryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(key));
                cryptoServiceProvider.Clear();
            }
            else
                numArray = Encoding.UTF8.GetBytes(key);
            TripleDESCryptoServiceProvider cryptoServiceProvider1 = new TripleDESCryptoServiceProvider();
            cryptoServiceProvider1.Key = numArray;
            cryptoServiceProvider1.Mode = CipherMode.ECB;
            cryptoServiceProvider1.Padding = PaddingMode.PKCS7;
            byte[] bytes = cryptoServiceProvider1.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
            cryptoServiceProvider1.Clear();
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
