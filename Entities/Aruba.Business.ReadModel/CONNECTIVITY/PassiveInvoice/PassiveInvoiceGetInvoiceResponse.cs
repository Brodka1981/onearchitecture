using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoiceResponse
    {
        public int Id { get; set; }
        public PassiveInvoiceProvider ProviderId { get; set; }
        public int TemplateId { get; set; }
        public string TemplateName { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public int CurrencyId { get; set; }
        public decimal TotalNoVat { get; set; }
        public decimal VatPercentage { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalVat { get; set; }
        public string FileNamePdf { get; set; }
        public string FileName { get; set; }
        public PassiveInvoiceReconciliationStatus ReconciliationStatusId { get; set; }
        public int? ReconciliationErrorCode { get; set; }
        public string ReconciliationErrorDescription { get; set; }
        public int ItemCount { get; set; }
        public int ReconciliatedItemCount { get; set; }
        public PassiveInvoiceReconciliationExecutionStatus? ExecutionStatusId { get; set; }
        public DateTime? ExecutionStartDate { get; set; }
        public DateTime? ExecutionEndDate { get; set; }
        public int? ExecutionExitCode { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool HasExclusions { get; set; }
    }
}
