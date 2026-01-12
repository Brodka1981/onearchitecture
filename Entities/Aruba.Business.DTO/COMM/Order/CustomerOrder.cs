using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CustomerOrder
    {
        public int? ServiceId { get; set; } // popolato se ordine rinnovo o upselling
        public List<OrderCustomerIdentity> OrderCustomerIdentities { get; set; }
        public CustomerContactData OwnerData { get; set; }
        public CustomerContactData OwnerDataLegalRepresentative { get; set; }
        public CustomerContactData InvoiceData { get; set; }
        public Order Order { get; set; }
        public ShipmentDetail ShipmentDetail { get; set; }
        public bool? ForceDefaultVatRate { get; set; }
        public string ConventionCode { get; set; }
        public bool? CanExtendIdentity { get; set; }

        public SelectedPaymentType SelectedPayment { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public CustomerSubAccount SubAccount { get; set; } //DATI SUBACCOUNT per Spid Minori

    }
}
