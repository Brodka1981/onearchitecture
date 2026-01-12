SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'MarkServiceOrderAsProcessed')
	DROP PROCEDURE [dbo].[MarkServiceOrderAsProcessed]
GO

CREATE PROCEDURE [dbo].[MarkServiceOrderAsProcessed]
	@serviceId INT,
	@orderId INT
AS
BEGIN

	UPDATE   [ServiceOrdersToProcess]
		SET   [InProcessing] = 0
			, [Processed] = 1
			, [ProcessedDate] = GETUTCDATE()
			, Success = 1
		WHERE   [ServiceId] = @serviceId
		AND   [OrderId] = @orderId

END
GO

COMMIT TRAN
GO
