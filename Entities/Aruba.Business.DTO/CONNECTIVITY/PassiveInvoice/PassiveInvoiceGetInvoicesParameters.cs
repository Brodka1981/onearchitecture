using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoicesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public PassiveInvoiceProvider? ProviderId { get; set; }
        public int? TemplateTypeId { get; set; }
        public string Number { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public decimal? TotalNoVatStart { get; set; }
        public decimal? TotalNoVatEnd { get; set; }
        public int? ReconciliationStatusId { get; set; }
        public int? ExecutionStatusId { get; set; }
        public string FileNamePdf { get; set; }
        public bool? HasExclusions { get; set; }
    }
}
