using System.Collections.Generic;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;

namespace Aruba.Business.DTO.ESecurity
{
    public class SetPaymentOnOrdersInConventionParameters
    {
        public List<OrderToPay> ListOrdersToPay { get; set; }
    }
}
