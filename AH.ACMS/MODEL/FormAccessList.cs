using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;

namespace AH.ACMS.MODEL
{
    public class FormAccessList
    {
        public string ModuleID { set; get; }
        public string ModuleName { set; get; }
        public string FormID { set; get; }
        public string FormName { set; get; }   
        public string ObjSerial { get; set; }
        public string ObjID { get; set; }
        public string ObjName { get; set; }
        public string ObjType { get; set; }
        public string AuthenticationLevel { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
    }
}
