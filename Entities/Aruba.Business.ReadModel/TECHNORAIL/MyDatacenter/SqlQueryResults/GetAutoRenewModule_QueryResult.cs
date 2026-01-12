using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetAutoRenewModule_QueryResult
    {
        public int IDModulo { get; set; }
        public int ModuleType { get; set; }
        public string Nome { get; set; }
        public string NomeCustom { get; set; }
        public bool Attivo { get; set; }
        public Nullable<bool> AutoRenew { get; set; }
        public Nullable<int> FrequenzaAutoRinnovo { get; set; }
        public Nullable<int> DeviceID { get; set; }
    }
}
