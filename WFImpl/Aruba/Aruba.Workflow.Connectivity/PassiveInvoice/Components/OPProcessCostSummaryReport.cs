using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPProcessCostSummaryReport : OperationBase<DTO.PassiveInvoiceProcessCostSummaryReportRequest, ReadModel.PassiveInvoiceProcessCostSummaryReportResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceProcessCostSummaryReportRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private Dictionary<int, FiberServiceCostSummaryReportInvoiceFileTemplate> templatesByType;

        public OPProcessCostSummaryReport(DTO.PassiveInvoiceProcessCostSummaryReportRequest parameter)
            : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceProcessCostSummaryReportResult();

            try
            {
                deliveryModelInterface.SetFiberServiceCostSummaryReportStatus(Parameter.CostSummaryReportId, FiberServiceCostSummaryReportStatuses.Processing);

                var templates = deliveryReadModelInterface
                    .GetFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData: true);

                templatesByType = templates
                    .SelectMany(t => (t.FiberServiceCostSummaryReportInvoiceFileTypeIds ?? Enumerable.Empty<int>())
                        .Select(typeId => new { typeId, template = t }))
                    .GroupBy(entry => entry.typeId)
                    .ToDictionary(group => group.Key, group => group.First().template);

                var allInvoiceFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFiles(Parameter.CostSummaryReportId);

                var fixedTemplates = templates.Where(t => t.IsFixedAmountTemplate).ToList();
                if (fixedTemplates.Any())
                {
                    foreach (var template in fixedTemplates)
                    {
                        var sourceFiles = allInvoiceFiles
                            .Where(w => template.SourceFiberServiceCostSummaryReportInvoiceFileTypeIds != null &&
                                        template.SourceFiberServiceCostSummaryReportInvoiceFileTypeIds.Contains(w.FiberServiceCostSummaryReportInvoiceFileTypeId))
                            .ToList();

                        ProcessFixedAmountTemplate(template, sourceFiles);
                    }

                    allInvoiceFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFiles(Parameter.CostSummaryReportId);
                }

                var fixedTemplateFiles = allInvoiceFiles
                    .Where(w =>
                    {
                        FiberServiceCostSummaryReportInvoiceFileTemplate template;
                        return templatesByType.TryGetValue((int)w.FiberServiceCostSummaryReportInvoiceFileTypeId, out template)
                               && template != null
                               && template.IsFixedAmountTemplate;
                    })
                    .ToList();

                var reportInvoiceFilesToProcess = allInvoiceFiles
                    .Where(w => w.CostSummaryReportInvoiceFileStatus != FiberServiceCostSummaryReportInvoiceFileStatuses.Processing)
                    .Concat(fixedTemplateFiles)
                    .Distinct()
                    .ToList();

                foreach (var invoice in reportInvoiceFilesToProcess)
                {
                    try
                    {
                        ProcessInvoiceFile(invoice);
                    }
                    catch (Exception)
                    {
                        deliveryModelInterface.SetFiberServiceCostSummaryReportInvoiceFileStatus(
                            invoice.CostSummaryReportInvoiceFileId,
                            FiberServiceCostSummaryReportInvoiceFileStatuses.ProcessedWithErrors);
                    }
                }

                int processedCount = deliveryReadModelInterface
                    .GetFiberServiceCostSummaryReportInvoiceFiles(Parameter.CostSummaryReportId)
                    .Count(w => w.CostSummaryReportInvoiceFileStatus == FiberServiceCostSummaryReportInvoiceFileStatuses.Processed);

                var totalProcessableFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileTypesCount();

                bool allFilesProcessed = processedCount == totalProcessableFiles;

                var finalStatus = allFilesProcessed ? FiberServiceCostSummaryReportStatuses.Processed : FiberServiceCostSummaryReportStatuses.PartiallyProcessed;
                deliveryModelInterface.SetFiberServiceCostSummaryReportStatus(Parameter.CostSummaryReportId, finalStatus);
            }
            catch (Exception ex)
            {
                deliveryModelInterface.SetFiberServiceCostSummaryReportStatus(Parameter.CostSummaryReportId, FiberServiceCostSummaryReportStatuses.ProcessedWithErrors);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_PROCESSCOSTSUMMARYREPORT, ex);
            }
            finally
            {
                deliveryModelInterface.SetFiberServiceCostSummaryReportModified(Parameter.CostSummaryReportId, Parameter.OperatorName);
            }
        }

        private void ProcessFixedAmountTemplate(FiberServiceCostSummaryReportInvoiceFileTemplate template, List<PassiveInvoiceFiberServiceCostSummaryReportInvoice> sourceInvoiceFiles)
        {
            if (template == null || !template.IsFixedAmountTemplate)
                return;

            if (template.FixedItems == null || !template.FixedItems.Any())
                return;

            if (template.SourceFiberServiceCostSummaryReportInvoiceFileTypeIds == null || !template.SourceFiberServiceCostSummaryReportInvoiceFileTypeIds.Any())
                return;

            if (sourceInvoiceFiles == null || sourceInvoiceFiles.Count == 0)
                return;

            var invoiceFileIds = string.Join(",", sourceInvoiceFiles.Select(s => s.CostSummaryReportInvoiceFileId));
            if (string.IsNullOrWhiteSpace(invoiceFileIds))
                return;

            int costSummaryReportInvoiceFileId = 0;
            var fixedTemplateDataCollections = new List<FiberServiceCostSummaryReportDataCollection>();

            try
            {
                var dataCollectionsToProcess = deliveryReadModelInterface.GetFiberServiceCostSummaryReportDataCollections(invoiceFileIds, template.FixedAmountBillingObject);

                if (dataCollectionsToProcess == null || !dataCollectionsToProcess.Any())
                    return;

                deliveryModelInterface.BeginTransaction();
                var summaryReport = deliveryReadModelInterface.GetFiberServiceCostSummaryReport(Parameter.CostSummaryReportId);

                var templateTypeId = GetPrimaryFiberServiceCostSummaryReportInvoiceFileTypeId(template);

                deliveryModelInterface.DeleteFiberServiceCostSummaryReportInvoiceFile(
                    summaryReport.CostSummaryReportId,
                    templateTypeId);

                costSummaryReportInvoiceFileId = InsertFixedTemplateInvoiceFile(template, summaryReport.Year, summaryReport.Month, templateTypeId);

                foreach (var data in dataCollectionsToProcess)
                {
                    foreach (var fixedItem in template.FixedItems)
                    {
                        if (!ShouldIncludeFixedItem(fixedItem, data, summaryReport.Year, summaryReport.Month))
                            continue;

                        fixedTemplateDataCollections.Add(GetDataCollection(
                            data.OperatorCode,
                            data.ResourceId,
                            fixedItem.Name,
                            fixedItem.UnitAmount,
                            summaryReport.Year,
                            summaryReport.Month,
                            costSummaryReportInvoiceFileId));
                    }
                }

                if (fixedTemplateDataCollections.Any())
                {
                    deliveryModelInterface.ImportFiberServiceCostSummaryReportDataCollection(fixedTemplateDataCollections);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                if (costSummaryReportInvoiceFileId != 0)
                {
                    deliveryModelInterface.SetFiberServiceCostSummaryReportInvoiceFileStatus(
                        costSummaryReportInvoiceFileId,
                        FiberServiceCostSummaryReportInvoiceFileStatuses.ProcessedWithErrors);
                }

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_PROCESSCOSTSUMMARYREPORT, ex);
            }
        }

        private int GetPrimaryFiberServiceCostSummaryReportInvoiceFileTypeId(FiberServiceCostSummaryReportInvoiceFileTemplate template)
        {
            if (template == null)
            {
                throw new WorkflowOperationException(
                    MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_PROCESSCOSTSUMMARYREPORT,
                    new InvalidOperationException("Fixed amount template is not available."));
            }

            var typeId = template.FiberServiceCostSummaryReportInvoiceFileTypeIds?.FirstOrDefault() ?? 0;

            if (typeId <= 0)
            {
                throw new WorkflowOperationException(
                    MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_PROCESSCOSTSUMMARYREPORT,
                    new InvalidOperationException(
                        string.Format("FiberServiceCostSummaryReportInvoiceFileTemplate '{0}' is not associated with any invoice file type.",
                            string.IsNullOrWhiteSpace(template.Name) ? "UNKNOWN" : template.Name)));
            }

            return typeId;
        }

        private FiberServiceCostSummaryReportDataCollection GetDataCollection(string operatorCode, string resourceId, string itemDescription, decimal amount, int year, int month, int fileId)
          {
              var fromDate = new DateTime(year, month, 1);
              var toDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));
  
              return new FiberServiceCostSummaryReportDataCollection()
            {
                FiberServiceCostSummaryReportInvoiceFileId = fileId,
                ResourceId = resourceId,
                WorkOrderId = null,
                FWe2eId = null,
                OperatorCode = operatorCode,
                CompetenceDateFrom = fromDate,
                CompetenceDateTo = toDate,
                ItemDescription = itemDescription,
                  Amount = amount
              };
          }

        private bool ShouldIncludeFixedItem(FiberServiceCostSummaryReportInvoiceFileTemplateFixedItem fixedItem, FiberServiceCostSummaryReportDataCollection data, int year, int month)
        {
            if (fixedItem == null)
                return false;

            if (fixedItem.RequiresCgnat.HasValue)
            {
                var isCgnat = data.ServiceIsCgnat == true;
                if (fixedItem.RequiresCgnat.Value != isCgnat)
                {
                    return false;
                }
            }

            if (fixedItem.MaxMonthsFromActivation.HasValue)
            {
                if (!data.ActivatedOnUtc.HasValue)
                {
                    return false;
                }

                var activated = data.ActivatedOnUtc.Value;
                var monthsDifference = (year - activated.Year) * 12 + month - activated.Month;

                if (monthsDifference > fixedItem.MaxMonthsFromActivation.Value)
                {
                    return false;
                }
            }

            return true;
        }
  
        private int InsertFixedTemplateInvoiceFile(FiberServiceCostSummaryReportInvoiceFileTemplate template, int year, int month, int templateTypeId)
        {
            if (templateTypeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(templateTypeId));
            }

            var referenceDate = new DateTime(year, month, 1);
            var templateName = template?.Name ?? "FixedTemplate";
            var fileName = string.Format("{0}_{1} {2}", templateName, referenceDate.ToString("MMMM", new CultureInfo("it-IT")), year);
            var code = fileName;

            return deliveryModelInterface.AddFiberServiceCostSummaryReportInvoiceFile(
                Parameter.CostSummaryReportId,
                templateTypeId,
                code,
                referenceDate,
                fileName,
                DateTime.UtcNow);
        }

        private void ProcessInvoiceFile(PassiveInvoiceFiberServiceCostSummaryReportInvoice invoice)
        {
            deliveryModelInterface.SetFiberServiceCostSummaryReportInvoiceFileStatus(invoice.CostSummaryReportInvoiceFileId, FiberServiceCostSummaryReportInvoiceFileStatuses.Processing);

            var dataCollections = deliveryReadModelInterface.GetFiberServiceCostSummaryReportDataCollections(invoice.CostSummaryReportInvoiceFileId.ToString());

            decimal arubaCost = 0, seflowCost = 0, employeeCost = 0, unknownCost = 0, totalCost = 0;

            foreach (var data in dataCollections)
            {
                totalCost += data.Amount;

                switch (data.CustomerType)
                {
                    case FiberServiceOrderCustomerType.Customer:
                    case FiberServiceOrderCustomerType.FondazioneUgoBordoni:
                        arubaCost += data.Amount;
                        break;

                    case FiberServiceOrderCustomerType.PianetaFibra:
                        seflowCost += data.Amount;
                        break;

                    case FiberServiceOrderCustomerType.Employee:
                        employeeCost += data.Amount;
                        break;

                    default:
                        unknownCost += data.Amount;
                        break;
                }
            }

            deliveryModelInterface.SetFiberServiceCostSummaryReportInvoiceFileProcessed(invoice.CostSummaryReportInvoiceFileId,
                totalCost: totalCost,
                arubaCost: arubaCost,
                seflowCost: seflowCost,
                employeeCost: employeeCost,
                unknownCost: unknownCost
            );

            deliveryModelInterface.SetFiberServiceCostSummaryReportInvoiceFileStatus(invoice.CostSummaryReportInvoiceFileId, FiberServiceCostSummaryReportInvoiceFileStatuses.Processed);
        }

        public override void Reverse()
        {
        }
    }
}
