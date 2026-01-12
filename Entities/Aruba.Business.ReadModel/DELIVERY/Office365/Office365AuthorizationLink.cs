using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Office365AuthorizationLink
    {
        public System.Guid AuthorizationLinksGuid { get; set; }
        public System.DateTime CreationDate { get; set; }
        public System.DateTime ExpirationDate { get; set; }
        public int ServiceID { get; set; }
        public bool IsValid { get; set; }
        public bool IsUsed { get; set; }
        public Nullable<System.DateTime> UsedDate { get; set; }
    }
}
