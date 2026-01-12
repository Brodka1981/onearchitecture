SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ResetServiceOrderToProcess')
	DROP PROCEDURE [dbo].[ResetServiceOrderToProcess]
GO

CREATE PROCEDURE [dbo].[ResetServiceOrderToProcess]
	@serviceId INT,
	@orderId INT,
	@error NVARCHAR(MAX) = NULL
AS
BEGIN

	BEGIN TRANSACTION

	BEGIN TRY
		
		UPDATE   [ServiceOrdersToProcess]
		   SET   [InProcessing] = 0
			   , [ProcessingStartedOn] = NULL
			   , [Processed] = 0
			   , [ProcessedDate] = NULL
			   , [FailedRetries] = CASE WHEN @error IS NULL THEN [FailedRetries] ELSE [FailedRetries] + 1 END
			   , Success = (case when @error IS NULL then 1 else 0 end)
		 WHERE   [ServiceId] = @serviceId
		   AND   [OrderId] = @orderId


		IF(@error IS NOT NULL)
		BEGIN
			
			INSERT INTO [dbo].[ServiceOrderProcessingErrors]
					   ([ServiceId]
					   ,[OrderId]
					   ,[ErrorMessage]
					   ,[CreatedOnUtc])
				 VALUES
					   (@serviceId
					   ,@orderId
					   ,@error
					   ,GETUTCDATE())

		END

		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
GO
