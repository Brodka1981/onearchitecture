USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure GetAndLockServiceOrderToProcessByServiceID   Script Date: 30/01/2017 10:10:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAndLockServiceOrderToProcessByServiceID')
   EXEC('CREATE PROCEDURE GetAndLockServiceOrderToProcessByServiceID AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE GetAndLockServiceOrderToProcessByServiceID
	@ServiceID INT
AS
BEGIN

	BEGIN TRANSACTION
	BEGIN TRY
	
		DECLARE @now DATETIME = GETUTCDATE()
		DECLARE @eligibile TABLE(ServiceId INT NOT NULL, 
								 OrderId INT NOT NULL, 
								 ClassOfServiceID INT NOT NULL, 
								 ProvisioningTypeID INT NOT NULL)

		INSERT	 INTO @eligibile (ServiceId, OrderId, ClassOfServiceID, ProvisioningTypeID)
		SELECT   TOP 1 
				 stp.ServiceId
			   , stp.OrderId
			   , srv.ClassOfServiceID
			   , cls.ProvisioningTypeID
		  FROM   ServiceOrdersToProcess AS stp WITH (UPDLOCK, READPAST)
	INNER JOIN   Services AS srv ON srv.ServiceID = stp.ServiceId
	INNER JOIN   ClassesOfService AS cls ON  cls.ClassOfServiceID = srv.ClassOfServiceID
		 WHERE   stp.Processed = 0
		   AND   stp.InProcessing = 0
		   AND   stp.ServiceID = @ServiceID
	  ORDER BY   stp.LastPeekedOn ASC, stp.ServiceId ASC

  
		UPDATE  ServiceOrdersToProcess
		   SET  InProcessing = 1,
				ProcessingStartedOn = @now,
				LastPeekedOn = @now,
				PeekedRetries = PeekedRetries + 1
		  FROM  ServiceOrdersToProcess AS processing
	INNER JOIN  @eligibile AS toBeLocked
			ON  toBeLocked.ServiceId = processing.ServiceId
		   AND  toBeLocked.OrderId = processing.OrderId


		SELECT  ServiceId,
				OrderId,
				ClassOfServiceID,
				ProvisioningTypeID
		  FROM  @eligibile


		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH
	
END
