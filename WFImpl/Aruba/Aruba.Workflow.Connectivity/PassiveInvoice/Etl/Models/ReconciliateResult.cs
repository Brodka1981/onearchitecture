using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.GestionePagamentiService;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ReconciliateResult
    {
        public static readonly ReconciliateResult Success = new ReconciliateResult() { Error = null };

        public ErrorCode Error { get; protected set; }

        public string ProcessingError { get; protected set; }

        public PassiveInvoiceReconciliationStatus Status => Error == null
            ? PassiveInvoiceReconciliationStatus.Reconciliated
            : PassiveInvoiceReconciliationStatus.NotReconciliated;

        public static ReconciliateResult FromErrorCode(ErrorCode errorCode)
        {
            return new ReconciliateResult
            {
                Error = errorCode
            };
        }
        
        public bool IsSuccess() => Error == null && string.IsNullOrEmpty(ProcessingError);

        public ReconciliateResult WithProcessingError(string processingError)
        {
            ProcessingError = processingError;
            return this;
        }
    }

    public class ReconciliateRowResult : ReconciliateResult
    {
        public int ItemId { get; private set; }
        public int? TemplateEntryId { get; private set; }
        public decimal? ExpectedUnitPrice { get; private set; }
        public decimal? ExpectedTotalPrice { get; private set; }

        public static ReconciliateRowResult AsSuccess(int itemId)
        {
            return new ReconciliateRowResult
            {
                ItemId = itemId,
                TemplateEntryId = null,
                Error = null
            };
        }

        public static ReconciliateRowResult AsError(int itemId, ErrorCode error)
        {
            return new ReconciliateRowResult
            {
                ItemId = itemId,
                TemplateEntryId = null,
                Error = error
            };
        }

        public ReconciliateRowResult WithTemplateEntryId(int templateEntryId)
        {
            TemplateEntryId = templateEntryId;
            return this;
        }

        public ReconciliateRowResult WithExpectedPrice(decimal expectedUnitPrice, decimal expectedTotalPrice)
        {
            ExpectedUnitPrice = expectedUnitPrice;
            ExpectedTotalPrice = expectedTotalPrice;
            return this;
        }

        public ReconciliateRowResult InheritStepResult(ReconciliateRowResult rowResult)
        {
            if (rowResult == null)
                return this;

            if (IsSuccess()) // Do not allow Error -> Success transition
                Error = rowResult.Error;

            if (rowResult.TemplateEntryId.HasValue)
                TemplateEntryId = rowResult.TemplateEntryId;

            if (rowResult.ExpectedUnitPrice.HasValue)
                ExpectedUnitPrice = rowResult.ExpectedUnitPrice;

            if (rowResult.ExpectedTotalPrice.HasValue)
                ExpectedTotalPrice = rowResult.ExpectedTotalPrice;

            return this;
        }
    }
}
