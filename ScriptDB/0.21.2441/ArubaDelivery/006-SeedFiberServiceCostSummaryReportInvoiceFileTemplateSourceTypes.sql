USE [ArubaDelivery]
GO

SET NOCOUNT ON;
GO

DECLARE @PreProvisioningTemplateId INT =
(
    SELECT TOP 1 FiberServiceCostSummaryReportInvoiceFileTemplateId
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE UPPER(Name) = 'PREPROVISIONINGKIT'
          AND FiberServiceProviderId = 1
    );

IF @PreProvisioningTemplateId IS NOT NULL
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        SourceFiberServiceCostSummaryReportInvoiceFileTypeId
    )
    SELECT
        @PreProvisioningTemplateId,
        SRC.SourceFiberServiceCostSummaryReportInvoiceFileTypeId
    FROM (VALUES (13), (14), (15)) AS SRC(SourceFiberServiceCostSummaryReportInvoiceFileTypeId)
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes AS DEST
        WHERE DEST.FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND DEST.SourceFiberServiceCostSummaryReportInvoiceFileTypeId = SRC.SourceFiberServiceCostSummaryReportInvoiceFileTypeId
    );
END
GO
