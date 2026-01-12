using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.AttivazioniResults
{
    public class LicensePleskResult
    {
        public DateTime UpdateDate { get; set; }
        public List<string> AdditionalKeysNumbers { get; set; }
        public string MainKeyNumber { get; set; }
        public int ResultCode { get; set; }
        public string ProductKey { get; set; }
        public string ResultDesc { get; set; }
        public DateTime expirationDate { get; set; }
        public List<int> featurePlansList { get; set; }
    }
}
