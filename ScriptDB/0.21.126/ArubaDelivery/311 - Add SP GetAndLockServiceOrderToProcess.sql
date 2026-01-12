SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAndLockServiceOrderToProcess')
	DROP PROCEDURE [dbo].[GetAndLockServiceOrderToProcess]
GO

CREATE PROCEDURE [dbo].[GetAndLockServiceOrderToProcess]
	@peekedDate DATETIME = NULL,
	@serviceClasses NVARCHAR(MAX) = NULL,
	@autoLockExpirationInMinutes INT = 120
AS
BEGIN

	BEGIN TRANSACTION

	BEGIN TRY
	
		DECLARE @now DATETIME = GETUTCDATE()

		IF(@peekedDate IS NULL) SET @peekedDate = @now


		DECLARE @eligibile TABLE([ServiceId] INT NOT NULL, 
								 [OrderId] INT NOT NULL, 
								 [ClassOfServiceID] INT NOT NULL, 
								 [ProvisioningTypeID] INT NOT NULL)

		DECLARE @srvClasses TABLE ([ID] INT)

		INSERT	 INTO @srvClasses ([ID])
		SELECT   Item 
		  FROM   [dbo].[fn_SplitString](@serviceClasses, ',')


		INSERT	 INTO @eligibile ([ServiceId], [OrderId], [ClassOfServiceID], [ProvisioningTypeID])
		SELECT   TOP (1) 
				 stp.[ServiceId]
			   , stp.[OrderId]
			   , srv.[ClassOfServiceID]
			   , cls.[ProvisioningTypeID]
		  FROM   [ServiceOrdersToProcess] AS stp WITH (UPDLOCK, READPAST)
		  JOIN   [Services] AS srv ON srv.[ServiceID] = stp.[ServiceId]
		  JOIN   [ClassesOfService] AS cls ON  cls.[ClassOfServiceID] = srv.[ClassOfServiceID]
		 WHERE   stp.[Processed] = 0
		   AND   (stp.[InProcessing] = 0
				   OR (stp.[InProcessing] = 1 AND (stp.[ProcessingStartedOn] IS NULL
							OR DATEDIFF(MINUTE, stp.[ProcessingStartedOn], @now) >= @autoLockExpirationInMinutes)
					  )
				 )
		   AND   (cls.[ClassOfServiceID] IN (SELECT [ID] FROM @srvClasses))
		   AND   (stp.[LastPeekedOn] IS NULL OR stp.[LastPeekedOn] < @peekedDate)
	  ORDER BY   stp.[LastPeekedOn] ASC, stp.[ServiceId] ASC


  
		UPDATE   [ServiceOrdersToProcess]
		   SET   [InProcessing] = 1
			   , [ProcessingStartedOn] = @now
			   , [LastPeekedOn] = @now
			   , [PeekedRetries] = [PeekedRetries] + 1
		  FROM   [ServiceOrdersToProcess] AS processing
	INNER JOIN   @eligibile AS toBeLocked
			ON   toBeLocked.[ServiceId] = processing.[ServiceId]
		   AND   toBeLocked.[OrderId] = processing.[OrderId]


		SELECT   [ServiceId]
		       , [OrderId]
			   , [ClassOfServiceID]
			   , [ProvisioningTypeID]
			   , @peekedDate AS [PeekedDate]
		  FROM   @eligibile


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
