USE [ArubaDelivery]
GO


DECLARE @KitReportTemplateId INT = (SELECT FiberServiceCostSummaryReportInvoiceFileTemplateId FROM FiberServiceCostSummaryReportInvoiceFileTemplates WHERE [Name] = 'PreProvisioningKit')
DECLARE @ModifiedOnUtc DATETIME = GETUTCDATE()

UPDATE FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems SET UnitAmount = 0.0583, ModifiedOnUtc = @ModifiedOnUtc WHERE UnitAmount <> 0.0583 AND [Name] = 'KitCost' AND FiberServiceCostSummaryReportInvoiceFileTemplateId = @KitReportTemplateId
UPDATE FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems SET UnitAmount = 0.5280, ModifiedOnUtc = @ModifiedOnUtc WHERE UnitAmount <> 0.5280 AND [Name] = 'InternetBandwidthCost' AND FiberServiceCostSummaryReportInvoiceFileTemplateId = @KitReportTemplateId
UPDATE FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems SET UnitAmount = 1.5400, ModifiedOnUtc = @ModifiedOnUtc WHERE UnitAmount <> 1.5400 AND [Name] = 'IpAddressCost' AND FiberServiceCostSummaryReportInvoiceFileTemplateId = @KitReportTemplateId
UPDATE FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems SET UnitAmount = 0.0963, ModifiedOnUtc = @ModifiedOnUtc WHERE UnitAmount <> 0.0963 AND [Name] = 'CgnatCost' AND FiberServiceCostSummaryReportInvoiceFileTemplateId = @KitReportTemplateId
UPDATE FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems SET UnitAmount = 0.1760, ModifiedOnUtc = @ModifiedOnUtc WHERE UnitAmount <> 0.1760 AND [Name] = 'BngLicenseCost' AND FiberServiceCostSummaryReportInvoiceFileTemplateId = @KitReportTemplateId
