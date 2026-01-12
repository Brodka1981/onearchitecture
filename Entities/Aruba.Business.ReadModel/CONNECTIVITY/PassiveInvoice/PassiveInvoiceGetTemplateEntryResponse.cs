using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetTemplateEntryResponse
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public PassiveInvoiceProvider ProviderId { get; set; }
        public PassiveInvoiceEntryType EntryTypeId { get; set; }
        public int EntryId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime ValidityStart { get; set; }
        public DateTime ValidityEnd { get; set; }
        public decimal UnitPrice { get; set; }
        public int Priority { get; set; }
        public int CurrencyId { get; set; }
        public List<PassiveInvoiceGetTemplateEntryMatchCriteriaResponse> MatchCriterias { get; set; }
        public List<PassiveInvoiceTemplateEntryCheckCriteriaResponse> CheckCriterias { get; set; }
        public List<int> ExclusionIds { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
        public bool CanEdit { get; set; }
        public bool WillResetInvoicesOnUpdate { get; set; }
        public bool CanDelete { get; set; }
    }

    public class PassiveInvoiceGetTemplateEntryMatchCriteriaResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class PassiveInvoiceTemplateEntryCheckCriteriaResponse
    {
        public int CheckCriteriaId { get; set; }
        public List<PassiveInvoiceTemplateEntryCheckCriteriaParameterResponse> Parameters { get; set; }
    }

    public class PassiveInvoiceTemplateEntryCheckCriteriaParameterResponse
    {
        public int ParameterId { get; set; }
        public List<int> Values { get; set; }
    }
}
