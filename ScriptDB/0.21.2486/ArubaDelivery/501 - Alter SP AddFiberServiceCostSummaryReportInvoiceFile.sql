USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceCostSummaryReportInvoiceFile')
    DROP PROCEDURE [dbo].[AddFiberServiceCostSummaryReportInvoiceFile]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceCostSummaryReportInvoiceFile]
(
    @FiberServiceCostSummaryReportId INT,
    @FiberServiceCostSummaryReportInvoiceFileTypeId INT,
    @Code VARCHAR(250),
    @ReferenceDate DATETIME,
    @FileName VARCHAR(250),
    @UploadedOnUtc DATETIME,
    @FiberServiceCostSummaryReportInvoiceFileId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceCostSummaryReportInvoiceFiles (
        FiberServiceCostSummaryReportId,
        FiberServiceCostSummaryReportInvoiceFileTypeId,
        Code,
        ReferenceDate,
        [FileName],
        UploadedOnUtc,
        FiberServiceCostSummaryReportInvoiceFileStatusId,
        TotalCost,
        ArubaCost,
        SeflowCost,
        EmployeeCost,
        UnknownCost
    )
    VALUES (
        @FiberServiceCostSummaryReportId,
        @FiberServiceCostSummaryReportInvoiceFileTypeId,
        @Code,
        @ReferenceDate,
        @FileName,
        @UploadedOnUtc,
        1,
        0,
        0,
        0,
        0,
        0
    )

    SET @FiberServiceCostSummaryReportInvoiceFileId = SCOPE_IDENTITY()

END
