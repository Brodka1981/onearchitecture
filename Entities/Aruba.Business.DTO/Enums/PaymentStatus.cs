using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{  
    public enum PaymentStatus
    {
        Received = 1,
        Associated = 2,
        Duplicated = 3,
        OrderAlreadyPaid = 4
    }
   
}
