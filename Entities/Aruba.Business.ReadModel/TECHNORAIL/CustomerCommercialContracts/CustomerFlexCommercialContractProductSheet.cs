using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerFlexCommercialContractProductSheet
    {
        [Sort("FileName")]
        public string FileName { get; set; }
        public string ObjectId { get; set; }
        [Sort("DateTime")]
        public DateTime DateTime { get; set; }        
    }
}
