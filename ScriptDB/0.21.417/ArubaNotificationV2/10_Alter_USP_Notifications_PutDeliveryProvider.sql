SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutDeliveryProvider')
	DROP PROCEDURE [dbo].[USP_Notifications_PutDeliveryProvider]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutDeliveryProvider]
	@ProviderID INT,
	@ProviderTypeID INT,
	@Name VARCHAR(50),
	@Description NVARCHAR(255),
	@ProviderConfig NVARCHAR(MAX),
	@CertificationTypeID INT,
	@UserName NVARCHAR(50)
AS
BEGIN

	IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [ProviderID] = @ProviderID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER|Delivery provider does not exist.', 16, 1);
		RETURN
	END

	IF EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [Name] = @Name AND [ProviderID] != @ProviderID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_DELIVERY_PROVIDER_NAME_ALREADY_EXISTS|Delivery provider already exists for the same name.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviderTypes] WHERE [ProviderTypeID] = @ProviderTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [CertificationTypes] WHERE [CertificationTypeID] = @CertificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE|Certification type does not exist.', 16, 1);
		RETURN;
	END

	UPDATE   [DeliveryProviders]
	   SET   [ProviderTypeID] = @ProviderTypeID
		   , [Name] = @Name
		   , [Description] = @Description
		   , [ProviderConfig] = @ProviderConfig
		   , [CertificationTypeID] = @CertificationTypeID
		   , [ModifiedBy] = @UserName
		   , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE   [ProviderID] = @ProviderID

END
GO

COMMIT TRAN
GO
