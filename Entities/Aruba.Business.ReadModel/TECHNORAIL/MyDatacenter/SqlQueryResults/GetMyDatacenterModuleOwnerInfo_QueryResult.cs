using System;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetMyDatacenterModuleOwnerInfo_QueryResult
    {
        public Nullable<int> IdLogin { get; set; }
        public string Login { get; set; }
        public Nullable<int> IDAnagrafica { get; set; }
        public int IDModulo { get; set; }
        public string NomeModulo { get; set; }
        public bool IsActivated { get; set; }
        public Nullable<int> FrequenzaAutoRinnovo { get; set; }
        public Nullable<int> ModuleType { get; set; }
        public Nullable<bool> AutoRenew { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
