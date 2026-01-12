using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetMatchCriteria
    {
        public int PassiveInvoiceMatchCriteriaId { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public PassiveInvoiceEntryType PassiveInvoiceEntryTypeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
    }
}
