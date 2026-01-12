USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[AddFiberServiceCostSummaryReportInvoiceFile]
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

INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFiles]
           ([FiberServiceCostSummaryReportId]
           ,[FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Code]
           ,[ReferenceDate]
           ,[FileName]
           ,[UploadedOnUtc]
           ,[FiberServiceCostSummaryReportInvoiceFileStatusId]
           ,[TotalCost]
           ,[ArubaCost]
           ,[SeflowCost]
           ,[UnknownCost])
     VALUES
           (@FiberServiceCostSummaryReportId
           ,@FiberServiceCostSummaryReportInvoiceFileTypeId
           ,@Code
           ,@ReferenceDate
           ,@FileName
           ,@UploadedOnUtc
           ,1
           ,0
           ,0
           ,0
           ,0)

    SET @FiberServiceCostSummaryReportInvoiceFileId = SCOPE_IDENTITY()

END
GO


