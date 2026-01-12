using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.DELIVERY.ESecurity
{
    public class GetSpidChildAccountsResult
    {
        public IEnumerable<SpidChildAccount> ChildAccounts { get; set; }
    }

    public class SpidChildAccount
    {
        public int ServiceId { get; set; }
        public string Nome { get; set; }
        public string ParentIdentityId { get; set; }
    }
}
