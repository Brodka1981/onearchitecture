using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Aruba.Business.ReadModel
{
    public class SetMyDatacenterAutoRenewResult
    {
        public List<SetMyDatacenterAutoRenewItemResult> Items { get; set; }
        public bool SendMail { get; set; }
        public bool Success { get; set; }

        //constructor
        public SetMyDatacenterAutoRenewResult()
        {
            Items = new List<SetMyDatacenterAutoRenewItemResult>();
            Success = false;
            SendMail = true;
        }
    }

    public class SetMyDatacenterAutoRenewItemResult
    {
        public bool Success { get; set; }
        public string UserName { get; set; }
        public int CustomerID { get; set; }
        public int ModuleID { get; set; }
        public string ModuleName { get; set; }
        public Enums.MyDatacenterModuleType ModuleType { get; set; }
    }
}
