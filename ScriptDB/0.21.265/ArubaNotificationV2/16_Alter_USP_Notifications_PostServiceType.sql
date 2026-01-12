SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostServiceType')
	DROP PROCEDURE [dbo].[USP_Notifications_PostServiceType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostServiceType]
	@ServiceTypeCode VARCHAR(50),
	@Description NVARCHAR(255),
	@Providers XML,
	@UserName NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN

	IF EXISTS (SELECT TOP 1 1 FROM [ServiceTypes] WHERE ServiceTypeCode = @ServiceTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS|This service type code already exists.', 16, 1);
		RETURN;
	END

	BEGIN TRANSACTION
	BEGIN TRY

		DECLARE @temp TABLE (ProviderID INT, Sender NVARCHAR(MAX))
		INSERT INTO @temp (ProviderID, Sender)
		(SELECT
			x.v.value('(ProviderID/text())[1]', 'INT') ProviderID, 
			x.v.value('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
		FROM @Providers.nodes('//DeliveryProvidersCollection/Items/ServiceTypeProvider') x(v))


		IF EXISTS(SELECT TOP 1 1 FROM @temp tmp LEFT JOIN [DeliveryProviders] p ON p.[ProviderID] = tmp.[ProviderID] WHERE p.[ProviderID] IS NULL)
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


		DECLARE @now DATETIME = GETUTCDATE()

		INSERT INTO [ServiceTypes] (ServiceTypeCode, Description, CreatedBy, CreatedOnUtc)
			 VALUES (@ServiceTypeCode, @Description, @UserName, @now)

		SET @ID = SCOPE_IDENTITY()


		INSERT INTO [ServiceTypeProviders] (ServiceTypeID, ProviderID, Sender, CreatedBy, CreatedOnUtc)
			 SELECT @ID, ProviderID, Sender, @UserName, @now
			   FROM @temp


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
