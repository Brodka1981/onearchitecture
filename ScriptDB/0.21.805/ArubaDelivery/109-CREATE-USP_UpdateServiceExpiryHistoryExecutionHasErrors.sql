USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_UpdateServiceExpiryHistoryExecutionDetailHasErrors]    Script Date: 07/04/2021 16:09:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_UpdateServiceExpiryHistoryExecutionDetailHasErrors')
    DROP PROCEDURE [dbo].USP_UpdateServiceExpiryHistoryExecutionDetailHasErrors
GO

CREATE PROCEDURE [dbo].USP_UpdateServiceExpiryHistoryExecutionDetailHasErrors
	@historyExecutionID INT,
	@hasErrors BIT
AS
BEGIN

	UPDATE [dbo].[ServiceExpiryNotificationHistoryExecutionDetail]
		SET [HasErrors] = @hasErrors
		WHERE ServiceExpiryNotificationHistoryExecutionDetailID = @historyExecutionID

	SET @historyExecutionId = SCOPE_IDENTITY()
	SELECT @historyExecutionId
END
GO


