using Aruba.Business.ReadModel.TECHNORAIL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsAutoRenewService : BaseServiceRenewItem
    {
        public int IDServizioAddebitoAutomatico { get; set; }
        //public int ServiceType { get; set; }  //commentata proprietà della classe SmsAutoRenewService perché aggiunta la stessa nella classe base BaseServiceRenewItem
        public int ServiceID { get; set; }
        public Nullable<System.DateTime> LastPayDate { get; set; }
        public System.DateTime CreationDate { get; set; }
        public bool Enabled { get; set; }
        public System.DateTime LastEnabledOrDisabledDate { get; set; }
        public bool Blocked { get; set; }
        public Nullable<int> AutoRenewIDVarianteArticolo { get; set; }
        public Nullable<int> AutoRenewLimit { get; set; }
        public int IDSmsMobyt { get; set; }
        public string UsernameMobyt { get; set; }
        
    }
}
