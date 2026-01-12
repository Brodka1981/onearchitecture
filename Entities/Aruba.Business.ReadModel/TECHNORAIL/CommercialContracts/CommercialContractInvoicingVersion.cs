using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractInvoicingVersion
    {
        public int VersionId { get; set; }
        public bool HasPendingUpgrade { get; set; }
    }
}