using System;
using System.Collections.Generic;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;

namespace Aruba.Business.DTO.ESecurity
{
    public class PaymentOrdersResultParameters
    {
        public List<OrderToPay> ListElaborations { get; set; }
        public ClassOfService? ClassOfService { get; set; }
        public DateTime? FromDate { get; set; }
    }
}
