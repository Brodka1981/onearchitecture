USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[AddFiberServiceCostSummaryReportDataCollection]
(
           @FiberServiceCostSummaryReportInvoiceFileId INT,
           @ResourceId VARCHAR(50),
           @WorkOrderId VARCHAR(50),
           @FWe2eId VARCHAR(50),
		   @OperatorCode VARCHAR(50),
		   @ComptenceDateFrom DATETIME,
	       @ComptenceDateTo DATETIME,
           @ItemDescription VARCHAR(250),
           @Amount DECIMAL(18,4)
)
AS
BEGIN

    INSERT INTO [dbo].[FiberServiceCostSummaryReportDataCollections]
           ([FiberServiceCostSummaryReportInvoiceFileId]
           ,[ResourceId]
           ,[WorkOrderId]
           ,[FWe2eId]
		   ,[OperatorCode]
		   ,[CompetenceDateFrom]
	       ,[CompetenceDateTo]
           ,[ItemDescription]
           ,[Amount])
     VALUES
           (@FiberServiceCostSummaryReportInvoiceFileId
           ,@ResourceId
           ,@WorkOrderId
		   ,@FWe2eId
		   ,@OperatorCode
		   ,@ComptenceDateFrom
	       ,@ComptenceDateTo
           ,@ItemDescription
           ,@Amount)

END
GO


