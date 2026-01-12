using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DeliveryServiceOrder
    {
        public DeliveryServiceOrder()
        {
            Lines = new List<DeliveryServiceOrderLine>();
        }

        public string       MultiOrderId { get; set; }
        public int          Id { get; set; }
        public int          OrderItemId { get; set; }
        public string       Description { get; set; }
        public DateTime?    CreatedOn { get; set; }
        public DateTime?    ExpirationDate { get; set; }
        public bool         IsCanceled { get; set; }
        public Enums.SubjectLegalType RegistryCustomerTypeId { get; set; }
        public int          RegistryCustomerId { get; set; }
        public string       CustomerFirstName { get; set; }
        public string       CustomerLastNameOrBusinessName { get; set; }
        public string       CustomerFiscalCode { get; set; }
        public string       CustomerVatNo { get; set; }
        public string       CustomerAddress { get; set; }
        public string       CustomerZipCode { get; set; }
        public string       CustomerMunicipality { get; set; }
        public string       CustomerProvince { get; set; }
        public string       CustomerCountry { get; set; }
        public string       CustomerEmail { get; set; }
        public string       CustomerPhone { get; set; }
        public List<DeliveryServiceOrderLine> Lines { get; set; }
        public string ConventionCode { get; set; }
    }
}
