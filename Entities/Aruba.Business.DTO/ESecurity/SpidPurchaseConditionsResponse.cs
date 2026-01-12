using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity
{
    public class SpidPurchaseConditionsResponse: RenewLockingCondition
    {
        public int ServiceID { get; set; }
        public int? ItemArticleID { get; set; }
        
    }
}
