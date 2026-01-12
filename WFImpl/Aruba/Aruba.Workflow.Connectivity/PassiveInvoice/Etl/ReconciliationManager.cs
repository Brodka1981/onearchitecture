using System;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl
{
    public class ReconciliationManager
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private readonly List<PassiveInvoiceEntryBoundsStyle> entryBoundsStyles;
        private readonly List<PassiveInvoiceGetCheckCriteria> checkCriterias;
        private readonly ConcurrentDictionary<int, ICheckCriteriaChecker> checkerCache; // CheckCriteriaId => ICheckCriteriaChecker

        private PassiveInvoiceGetInvoice invoice;
        private List<PassiveInvoiceGetInvoiceItem> items;
        private PassiveInvoiceGetTemplate template;
        private HashSet<int> invoiceSumExcludedItemsId;

        public ReconciliationManager(DELIVERY_ModelInterface deliveryModelInterface, DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            entryBoundsStyles = deliveryReadModelInterface.PassiveInvoiceGetEntryBoundsStyles();
            checkCriterias = deliveryReadModelInterface.PassiveInvoiceGetCheckCriterias();
            checkerCache = new ConcurrentDictionary<int, ICheckCriteriaChecker>();
        }

        public ReconciliateResult ReconciliateInvoice(int invoiceId)
        {
            invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(invoiceId);
            items = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(invoiceId);
            template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(invoice.PassiveInvoiceTemplateId);

            invoiceSumExcludedItemsId = new HashSet<int>();

            var itemMatches = deliveryReadModelInterface.PassiveInvoiceTryGetItemsMatch(invoiceId, null)
                .GroupBy(k => k.PassiveInvoiceItemId);
            var rowResults = new List<ReconciliateRowResult>();

            foreach (var itemMatch in itemMatches)
            {
                rowResults.Add(ReconciliateFirstInvoiceItem(itemMatch));
            }

            var headerResult = ReconciliateInvoiceHeader(rowResults);
            var finalResult = UpdateDbRecords(headerResult, rowResults);

            return finalResult;
        }

        private ReconciliateRowResult ReconciliateFirstInvoiceItem(IGrouping<int, PassiveInvoiceTryGetItemMatch> itemMatches)
        {
            var lastResult = ReconciliateRowResult.AsError(itemMatches.Key, ErrorCodes.R1_NoMatchFound);

            foreach (var itemMatch in itemMatches)
            {
                lastResult = ReconciliateInvoiceItem(itemMatch);
                if (lastResult.IsSuccess())
                {
                    return lastResult;
                }
            }

            return lastResult;
        }

        private ReconciliateRowResult ReconciliateInvoiceItem(PassiveInvoiceTryGetItemMatch itemMatch)
        {
            var result = CheckInvoiceItemMatch(itemMatch);
            if (result != null)
            {
                return result;
            }

            return CheckInvoiceItem(itemMatch);
        }

        private ReconciliateRowResult CheckInvoiceItemMatch(PassiveInvoiceTryGetItemMatch itemMatch) // R1
        {
            if (itemMatch.MatchedEntryId == null)
            {
                return ReconciliateRowResult.AsError(itemMatch.PassiveInvoiceItemId, ErrorCodes.R1_NoMatchFound);
            }

            return null;
        }

        private ReconciliateRowResult CheckInvoiceItem(PassiveInvoiceTryGetItemMatch itemMatch) // R2 + R3
        {
            var item = items.First(x => x.PassiveInvoiceItemId == itemMatch.PassiveInvoiceItemId);
            var entry = deliveryReadModelInterface.PassiveInvoiceGetEntry(itemMatch.MatchedEntryId.Value);
            var exclusions = deliveryReadModelInterface.PassiveInvoiceGetExclusionsByTemplateEntryId(itemMatch.MatchedTemplateEntryId.Value);

            var itemHelper = new ReconciliationItemHelper(itemMatch, item, entry, entryBoundsStyles);
            var result = ReconciliateRowResult.AsSuccess(item.PassiveInvoiceItemId)
                .WithTemplateEntryId(itemMatch.MatchedTemplateEntryId.Value);

            // Date
            result.InheritStepResult(itemHelper.CheckInvoiceItemDate());
            if (!result.IsSuccess())
            {
                return result;
            }

            // Currency
            if (invoice.CurrencyId != entry.CurrencyId)
            {
                result.InheritStepResult(ReconciliateRowResult.AsError(item.PassiveInvoiceItemId, ErrorCodes.R2_CurrencyMismatch));
                return result;
            }

            // Price
            if (!exclusions.IsExcluded(ExclusionIds.ItemPriceCheck))
            {
                result.InheritStepResult(itemHelper.CheckInvoiceItemPrice());
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            if (exclusions.IsExcluded(ExclusionIds.ExcludeItemPriceFromInvoice))
            {
                invoiceSumExcludedItemsId.Add(item.PassiveInvoiceItemId);
            }

            // Check criteria (R3)
            if (!exclusions.IsExcluded(ExclusionIds.CheckCriteria))
            {
                result.InheritStepResult(CheckInvoiceItemCheckCriterias(itemMatch, item));
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            return result;
        }

        private ReconciliateRowResult CheckInvoiceItemCheckCriterias(PassiveInvoiceTryGetItemMatch itemMatch, PassiveInvoiceGetInvoiceItem item)
        {
            var workContext = new WorkContext(deliveryModelInterface, deliveryReadModelInterface);
            var result = ReconciliateRowResult.AsSuccess(itemMatch.PassiveInvoiceItemId);

            var checkCriteriaParameters = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntryCheckCriteriaParameters(itemMatch.MatchedTemplateEntryId.Value);
            var checkCriteriaParameterValues = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues(itemMatch.MatchedTemplateEntryId.Value);

            var invoiceItemContext = new InvoiceItemContext(template, item, -1, null);
            var serviceId = CheckerHelpers.GetFiberServiceId(workContext, invoiceItemContext);
            if (!serviceId.HasValue)
            {
                return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_ServiceNotFound);
            }

            var itemCheckCriterias = checkCriteriaParameters
                .Select(x => x.PassiveInvoiceCheckCriteriaId)
                .Distinct()
                .Join(checkCriterias, lk => lk, rk => rk.PassiveInvoiceCheckCriteriaId, (left, right) => right)
                .Where(x => !x.IsImplicit);
            foreach (var checkCriteria in itemCheckCriterias)
            {
                var checker = checkerCache.GetOrAdd(checkCriteria.PassiveInvoiceCheckCriteriaId, checkCriteriaId =>
                    CheckCriteriaCheckerFactory.GetCheckerFromCheckCriteriaId(checkCriteriaId, workContext));

                var parametersInfo = checkCriteriaParameters
                    .Where(parameter => parameter.PassiveInvoiceCheckCriteriaId == checkCriteria.PassiveInvoiceCheckCriteriaId)
                    .Select(parameter => new ParameterInfo(parameter.PassiveInvoiceCheckCriteriaParameterId, parameter.PassiveInvoiceProviderId,
                        parameter.PassiveInvoiceCheckCriteriaParameterType, parameter.Name, parameter.Kind,
                        checkCriteriaParameterValues
                            .Where(value => value.PassiveInvoiceCheckCriteriaParameterId == parameter.PassiveInvoiceCheckCriteriaParameterId)
                            .Select(value => value.PassiveInvoiceCheckCriteriaValueId)
                            .ToList()))
                    .ToDictionary(k => k.ParameterType, v => v);

                invoiceItemContext = new InvoiceItemContext(template, item, serviceId.Value, parametersInfo);
                result.InheritStepResult(checker.Check(invoiceItemContext));
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            return result;
        }

        private ReconciliateResult ReconciliateInvoiceHeader(List<ReconciliateRowResult> rowResults)
        {
            // R4
            var hasItemsNotReconciliated = rowResults.Any(x => !x.IsSuccess());
            if (hasItemsNotReconciliated)
            {
                return ReconciliateResult.FromErrorCode(ErrorCodes.R4_EntryNotMatched);
            }

            // R5
            var currentTotal = items
                .Where(x => !invoiceSumExcludedItemsId.Contains(x.PassiveInvoiceItemId))
                .Sum(x => x.Quantity * x.UnitPrice);
            if (invoice.TotalNoVat != currentTotal)
            {
                return ReconciliateResult.FromErrorCode(ErrorCodes.R5_EntriesTotalPriceMismatch);
            }

            return ReconciliateResult.Success;
        }

        private ReconciliateResult UpdateDbRecords(ReconciliateResult headerResult, List<ReconciliateRowResult> rowResults)
        {
            deliveryModelInterface.BeginTransaction();

            try
            {
                deliveryModelInterface.PassiveInvoiceUpdateInvoiceReconciliationStatus(invoice.PassiveInvoiceId,
                    headerResult.Status, headerResult.Error?.Code, headerResult.Error?.Description);

                foreach (var rowResult in rowResults)
                {
                    deliveryModelInterface.PassiveInvoiceUpdateInvoiceItemReconciliationStatus(rowResult.ItemId,
                        rowResult.TemplateEntryId,
                        rowResult.Status, rowResult.Error?.Code, rowResult.Error?.Description,
                        rowResult.ExpectedUnitPrice, rowResult.ExpectedTotalPrice);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                headerResult = ReconciliateResult.FromErrorCode(ErrorCodes.R9_DbUpdateError)
                    .WithProcessingError(ex.ToString());
                
                deliveryModelInterface.RollbackTransactionSafe();
            }

            return headerResult;
        }

    }
}
