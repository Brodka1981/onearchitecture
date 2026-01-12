using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetTemplate
    {
        public int PassiveInvoiceTemplateId { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public int PassiveInvoiceTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool HasExclusions { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
    }
}
