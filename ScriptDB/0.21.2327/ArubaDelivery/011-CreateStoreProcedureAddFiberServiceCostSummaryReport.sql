USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[AddFiberServiceCostSummaryReport]
(
   @LastModificationOnUtc DATETIME,
   @Year INT,
   @Month INT,
   @CreatedByUser VARCHAR(50)
)
AS
BEGIN

    INSERT INTO [dbo].[FiberServiceCostSummaryReports]
           ([LastModificationOnUtc]
           ,[ClosedOnUtc]
           ,[Year]
           ,[Month]
           ,[FiberServiceCostSummaryReportStatusId]
           ,[CreatedByUser]
           ,[LastModificationByUser])
     VALUES
           (@LastModificationOnUtc
           ,NULL
           ,@Year
           ,@Month
           ,1
           ,@CreatedByUser
           ,@CreatedByUser)

END
GO


