using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SetFlexibleContractResult
    {
        public SysIntDTO SysIntCallback { get; set; }
    }

    public class SysIntDTO
    {
        public SysIntRef @ref { get; set; }
        public string login { get; set; }
        public string registryId { get; set; }
        public string aru { get; set; }
        public string xCorrelationId { get; set; }
        public string contractCode { get; set; }
        public string contractVersion { get; set; }
        public DateTime? validFrom { get; set; }
        public DateTime? validTo { get; set; }
        public SysIntError error { get; set; }
    }

    public class SysIntRef
    {
        public string id { get; set; }
    }

    public class SysIntError
    {
        public string code { get; set; }
        public string description { get; set; }
    }

    public class SysIntCallbackResult
    {
        public object CallbackResponse { get; set; }
    }

}
