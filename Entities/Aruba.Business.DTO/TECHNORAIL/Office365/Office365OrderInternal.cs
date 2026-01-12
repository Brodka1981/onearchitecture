using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class Office365OrderInternal
    {
        public List<OrderCustomerIdentity> OrderCustomerIdentities { get; set; }
        public CustomerContactData OwnerData { get; set; }
        public CustomerContactData OwnerDataLegalRepresentative { get; set; }
        public OrderInternal Order { get; set; }
        public bool? SendMail { get; set; }
        public string VoucherCode { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }

        public Office365OrderInternal() { }

        public Office365OrderInternal(CustomerOrder customerOrder)
        {
            this.OrderCustomerIdentities = customerOrder.OrderCustomerIdentities;
            this.OwnerData = customerOrder.OwnerData;
            this.VoucherCode = customerOrder.Order.VoucherCode;
            this.OwnerDataLegalRepresentative = customerOrder.OwnerDataLegalRepresentative;
            this.CustomerInvoiceIdentity = customerOrder.CustomerInvoiceIdentity;
            this.Order = new OrderInternal(customerOrder.Order);
        }
    }
}
