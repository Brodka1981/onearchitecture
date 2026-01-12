SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutScopedServiceType')
	DROP PROCEDURE [dbo].[USP_Notifications_PutScopedServiceType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutScopedServiceType]
	@ServiceTypeID INT,
	@Description NVARCHAR(255),
	@Providers XML,
	@UserName NVARCHAR(50)
AS
BEGIN

	DECLARE @now DATETIME = GETUTCDATE()

	IF NOT EXISTS(SELECT * FROM [ServiceTypes] WHERE ServiceTypeID = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	DECLARE @RC INT
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;

	BEGIN TRANSACTION
	BEGIN TRY
		
		DECLARE @temp TABLE (ProviderID INT, Sender NVARCHAR(MAX))
		INSERT INTO @temp (ProviderID, Sender)
		(SELECT
			x.v.value('(ProviderID/text())[1]', 'INT') ProviderID, 
			x.v.value('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
		FROM @Providers.nodes('//DeliveryProvidersCollection/Items/ServiceTypeProvider') x(v))

		
		IF EXISTS(SELECT * FROM @temp tmp LEFT JOIN DeliveryProviders p on p.ProviderID = tmp.ProviderID WHERE p.ProviderID IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_DELIVERY_PROVIDERS|Some Delivery Providers chosen for this Service Type do not exist.', 16, 1);
			RETURN;
		END


		IF EXISTS(SELECT * FROM @temp tmp LEFT JOIN ServiceTypeProviders p ON p.ProviderID = tmp.ProviderID AND p.ServiceTypeID = @ServiceTypeID WHERE p.ProviderID IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS|Some Service Type Providers do not exist.', 16, 1);
			RETURN;
		END


		/* Prevent Code or Description Edit on _COMMON_ ServiceType */
		IF (@ServiceTypeID != 0)
		BEGIN
			/* Update ServiceType */
			UPDATE  [ServiceTypes]
			   SET  Description = @Description
				   ,ModifiedBy = @UserName
				   ,ModifiedOnUtc = @now
			 WHERE  ServiceTypeID = @ServiceTypeID
			   AND  Description != @Description
		END


		/* Update ServiceTypeProviders */
		UPDATE p
		   SET p.Sender = tmp.Sender,
			   p.ModifiedBy = @UserName,
			   p.ModifiedOnUtc = @now
		  FROM [ServiceTypeProviders] p 
	INNER JOIN @temp tmp ON tmp.ProviderID = p.ProviderID AND p.ServiceTypeID = @ServiceTypeID
		 WHERE p.Sender != tmp.Sender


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
