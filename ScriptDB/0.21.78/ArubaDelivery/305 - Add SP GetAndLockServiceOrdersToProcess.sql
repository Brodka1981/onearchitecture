SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAndLockServiceOrdersToProcess')
	DROP PROCEDURE [dbo].[GetAndLockServiceOrdersToProcess]
GO

CREATE PROCEDURE [dbo].[GetAndLockServiceOrdersToProcess]
	@lockCount INT = 1,
	@serviceClasses NVARCHAR(MAX) = NULL,
	@autoLockExpirationInMinutes INT = 120
AS
BEGIN

	SET NOCOUNT ON

	BEGIN TRANSACTION

	BEGIN TRY
	
		DECLARE @now DATETIME = GETUTCDATE()
		DECLARE @eligibile TABLE([ServiceId] INT NOT NULL, 
								 [OrderId] INT NOT NULL, 
								 [ClassOfServiceID] INT NOT NULL, 
								 [ClassOfServiceDescription] VARCHAR(1000), 
								 [ProvisioningTypeID] INT NOT NULL)
		DECLARE @srvClasses TABLE (ID INT)

		INSERT	 INTO @srvClasses (ID)
		SELECT   Item 
		  FROM   [dbo].[fn_SplitString](@serviceClasses, ',')

		INSERT	 INTO @eligibile ([ServiceId], [OrderId], [ClassOfServiceID], [ClassOfServiceDescription], [ProvisioningTypeID])
		SELECT   TOP (ISNULL(@lockCount, 0)) 
				 processing.[ServiceId]
			   , processing.[OrderId]
			   , srv.[ClassOfServiceID]
			   , cls.[Description] AS [ClassOfServiceDescription]
			   , cls.[ProvisioningTypeID]
		  FROM   [ServiceOrdersToProcess] AS processing WITH (UPDLOCK, READPAST)
		  JOIN   [Services] AS srv ON srv.ServiceID = processing.ServiceId
		  JOIN   [ClassesOfService] AS cls ON  cls.ClassOfServiceID = srv.ClassOfServiceID
		 WHERE   ISNULL(processing.[Processed], 0) = 0
		   AND   (    ISNULL(processing.[InProcessing], 0) = 0
				   OR (processing.[InProcessing] = 1 AND DATEDIFF(MINUTE, ISNULL(processing.[ProcessingStartedOn], @now), @now) >= @autoLockExpirationInMinutes))
		   AND   (NOT EXISTS (SELECT TOP 1 ID FROM @srvClasses) OR cls.ClassOfServiceID IN (SELECT ID FROM @srvClasses))
	  ORDER BY   processing.LastPeekedOn ASC
  
		UPDATE   [ServiceOrdersToProcess]
		   SET   [InProcessing] = 1
			   , [ProcessingStartedOn] = @now
			   , [LastPeekedOn] = @now
		  FROM   [ServiceOrdersToProcess] AS processing
	INNER JOIN   @eligibile AS toBeLocked
			ON   toBeLocked.[ServiceId] = processing.[ServiceId]
		   AND   toBeLocked.[OrderId] = processing.[OrderId]

		SELECT   [ServiceId]
		       , [OrderId]
			   , [ClassOfServiceID]
			   , [ClassOfServiceDescription]
			   , [ProvisioningTypeID]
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
