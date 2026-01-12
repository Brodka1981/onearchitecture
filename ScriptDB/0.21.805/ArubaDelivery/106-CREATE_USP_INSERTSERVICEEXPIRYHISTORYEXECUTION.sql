USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_InsertServiceExpiryHistoryExecution]    Script Date: 07/04/2021 16:09:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_InsertServiceExpiryHistoryExecution')
    DROP PROCEDURE [dbo].[USP_InsertServiceExpiryHistoryExecution]
GO

CREATE PROCEDURE [dbo].[USP_InsertServiceExpiryHistoryExecution]
	@historyID INT,
	@hasErrors BIT
AS
BEGIN

	DECLARE @historyExecutionId INT

	INSERT INTO [dbo].[ServiceExpiryNotificationHistoryExecutionDetail]
           ([ServiceExpiryNotificationHistoryID]
		   ,[HasErrors]
           ,[ExecutionDate])
     VALUES
           (@historyID
		   ,@hasErrors
           ,GETDATE())

	SET @historyExecutionId = SCOPE_IDENTITY()
	SELECT @historyExecutionId
END
GO


