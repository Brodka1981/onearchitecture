SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutServiceType')
	DROP PROCEDURE [dbo].[USP_Notifications_PutServiceType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutServiceType]
	@ServiceTypeID INT,
	@ServiceTypeCode VARCHAR(50),
	@Description NVARCHAR(255),
	@Providers XML,
	@UserName NVARCHAR(50)
AS
BEGIN

	IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	IF (@ServiceTypeID != 0) AND EXISTS (SELECT TOP 1 1 FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode AND [ServiceTypeID] != @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS|This service type code already exists.', 16, 1);
		RETURN;
	END

	DECLARE @now DATETIME = GETUTCDATE()

	BEGIN TRANSACTION
	BEGIN TRY

		DECLARE @temp TABLE (ProviderID INT, Sender NVARCHAR(MAX))
		INSERT INTO @temp (ProviderID, Sender)
		(SELECT
			x.v.value('(ProviderID/text())[1]', 'INT') ProviderID, 
			x.v.value('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
		FROM @Providers.nodes('//DeliveryProvidersCollection/Items/ServiceTypeProvider') x(v))


		IF EXISTS(SELECT TOP 1 1 FROM @temp tmp LEFT JOIN [DeliveryProviders] p on p.[ProviderID] = tmp.[ProviderID] WHERE p.[ProviderID] IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_DELIVERY_PROVIDERS|Some Delivery Providers chosen for this Service Type do not exist.', 16, 1);
			RETURN;
		END


		IF EXISTS(SELECT TOP 1 1 FROM @temp tmp 
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = tmp.[ProviderID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			GROUP BY pt.[ChannelID], p.[CertificationTypeID]
			HAVING COUNT(tmp.ProviderID) > 1)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_DUPLICATE_DELIVERY_CHANNEL|You can specify only one Delivery Provider for Delivery Channel and Certification Type.', 16, 1);
			RETURN;
		END


		/* Prevent Code or Description Edit on _COMMON_ ServiceType */
		IF (@ServiceTypeID != 0)
		BEGIN
			/* Update ServiceType */
			UPDATE  [ServiceTypes]
			   SET  ServiceTypeCode = @ServiceTypeCode
				   ,Description = @Description
				   ,ModifiedBy = @UserName
				   ,ModifiedOnUtc = @now
			 WHERE  ServiceTypeID = @ServiceTypeID
			   AND  (ServiceTypeCode != @ServiceTypeCode OR Description != @Description)
		END


		/* Update ServiceTypeProviders */
		UPDATE p
		   SET p.Sender = tmp.Sender,
			   p.ModifiedBy = @UserName,
			   p.ModifiedOnUtc = @now
		  FROM [ServiceTypeProviders] p 
	INNER JOIN @temp tmp ON tmp.ProviderID = p.ProviderID AND p.ServiceTypeID = @ServiceTypeID
		 WHERE p.Sender != tmp.Sender
		


		/* Insert New ServiceTypeProviders */
		INSERT INTO [ServiceTypeProviders] (ServiceTypeID, ProviderID, Sender, CreatedBy, CreatedOnUtc)
			 SELECT @ServiceTypeID, tmp.ProviderID, tmp.Sender, @UserName, @now
			   FROM @temp tmp
			  WHERE NOT EXISTS(SELECT * 
								 FROM ServiceTypeProviders 
								WHERE ServiceTypeID = @ServiceTypeID 
								  AND ProviderID = tmp.ProviderID)

		
		/* Delete Missing ServiceTypeProviders */
		DELETE [ServiceTypeProviders]
		WHERE ServiceTypeID = @ServiceTypeID AND ProviderID NOT IN (SELECT ProviderID FROM @temp)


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
