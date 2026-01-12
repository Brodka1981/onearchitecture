USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportDataCollections]
(
   @FiberServiceCostSummaryReportInvoiceFileIds NVARCHAR(MAX),
   @ItemDescriptionContains NVARCHAR(200)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @InputFiberServiceCostSummaryReportInvoiceFileIds TABLE
    (
        FiberServiceCostSummaryReportInvoiceFileId INT
    );

    INSERT INTO @InputFiberServiceCostSummaryReportInvoiceFileIds (FiberServiceCostSummaryReportInvoiceFileId)
    SELECT * FROM [dbo].[fn_SplitString](@FiberServiceCostSummaryReportInvoiceFileIds, ',');

    SELECT 
        COALESCE(FS1.IsCgnatEnabled, FS2.IsCgnatEnabled) AS ServiceIsCgnat,
        COALESCE(FS1.FiberServiceOrderCustomerTypeId, FS2.FiberServiceOrderCustomerTypeId) AS CustomerTypeId,
        RDC.FiberServiceCostSummaryReportDataCollectionId,
        RDC.FiberServiceCostSummaryReportInvoiceFileId,
        RDC.ResourceId,
        RDC.WorkOrderId,
        RDC.FWe2eId,
        RDC.OperatorCode,
        RDC.CompetenceDateFrom,
        RDC.CompetenceDateTo,
        RDC.ItemDescription,
        RDC.Amount,
        S.ActivatedOnUtc
    FROM [dbo].[FiberServiceCostSummaryReportDataCollections] RDC

    OUTER APPLY (
        SELECT TOP 1 FS.ServiceId, FS.IsCgnatEnabled, FS.FiberServiceOrderCustomerTypeId
        FROM [dbo].[FiberServices] FS
        WHERE FS.OFResourceId = RDC.ResourceId
    ) FS1_Res

    OUTER APPLY (
        SELECT TOP 1 FS.ServiceId, FS.IsCgnatEnabled, FS.FiberServiceOrderCustomerTypeId
        FROM [dbo].[FiberServices] FS
        WHERE FS.Fwe2eid = RDC.FWe2eId
    ) FS1_Fwe

    OUTER APPLY (
        SELECT 
            COALESCE(FS1_Res.IsCgnatEnabled, FS1_Fwe.IsCgnatEnabled) AS IsCgnatEnabled,
            COALESCE(FS1_Res.FiberServiceOrderCustomerTypeId, FS1_Fwe.FiberServiceOrderCustomerTypeId) AS FiberServiceOrderCustomerTypeId,
            COALESCE(FS1_Res.ServiceId, FS1_Fwe.ServiceId) AS ServiceId
    ) FS1

    OUTER APPLY (
        SELECT TOP 1 FSWO.FiberServiceId
        FROM [dbo].[FiberServiceWorkOrders] FSWO
        WHERE FSWO.OrderCodeOLO = RDC.WorkOrderId
    ) FSWO

    OUTER APPLY (
        SELECT TOP 1 FS.ServiceId, FS.IsCgnatEnabled, FS.FiberServiceOrderCustomerTypeId
        FROM [dbo].[FiberServices] FS
        WHERE FS.ServiceId = FSWO.FiberServiceId
    ) FS2

    LEFT JOIN [dbo].[Services] S ON S.ServiceId = COALESCE(FS1.ServiceId, FS2.ServiceId)

    WHERE 
        RDC.FiberServiceCostSummaryReportInvoiceFileId IN (
            SELECT FiberServiceCostSummaryReportInvoiceFileId 
            FROM @InputFiberServiceCostSummaryReportInvoiceFileIds
        )
        AND (
            @ItemDescriptionContains IS NULL 
            OR RDC.ItemDescription LIKE '%' + @ItemDescriptionContains + '%'
        )
END
