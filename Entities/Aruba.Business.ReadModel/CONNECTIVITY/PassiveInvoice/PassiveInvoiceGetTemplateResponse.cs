using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetTemplateResponse
    {
        public int Id { get; set; }
        public PassiveInvoiceProvider? ProviderId { get; set; }
        public int TemplateTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
        public bool HasEntries { get; set; }
        public bool CanAddEntries { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool WillResetInvoicesOnTemplateEntryCreation { get; set; }
        public bool HasExclusions { get; set; }
    }
}
