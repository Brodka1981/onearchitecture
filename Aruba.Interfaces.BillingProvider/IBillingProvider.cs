using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.Billing.DTO;

namespace Aruba.Interfaces.BillingProvider
{
    public interface IBillingProvider
    {
        void InsertOrder(Order order);
        void InsertOrderPayment(OrderPayment orderPayment);  
    }
}
