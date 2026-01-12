using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerOrderInternal
    {
        public List<OrderCustomerIdentity> OrderCustomerIdentities { get; set; }
        public CustomerContactData OwnerData { get; set; }
        public CustomerContactData OwnerDataLegalRepresentative { get; set; }
        public OrderInternal Order { get; set; }
        public bool? SendMail { get; set; }

        public CustomerOrderInternal() { }

        public CustomerOrderInternal(CustomerOrder customerOrder)
        {
            this.OrderCustomerIdentities = customerOrder.OrderCustomerIdentities;
            this.OwnerData = customerOrder.OwnerData;
            this.OwnerDataLegalRepresentative = customerOrder.OwnerDataLegalRepresentative;
            this.Order = new OrderInternal(customerOrder.Order);
        }

        public CustomerOrderInternal(OrderToDedicatedServerOrderMappingResult customerOrder)
        {            
            this.Order = new OrderInternal(customerOrder);
        }

        

    }
}
