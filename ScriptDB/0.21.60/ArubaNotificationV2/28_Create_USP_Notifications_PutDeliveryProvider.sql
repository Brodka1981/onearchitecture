SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutDeliveryProvider')
	DROP PROCEDURE [dbo].[USP_Notifications_PutDeliveryProvider]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutDeliveryProvider]
	@ProviderID INT,
	@ProviderTypeID INT,
	@Description NVARCHAR(255),
	@ProviderConfig NVARCHAR(MAX),
	@UserName NVARCHAR(50)
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM DeliveryProviders WHERE ProviderID = @ProviderID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER|Delivery provider does not exist.', 16, 1);
		RETURN
	END

	IF NOT EXISTS(SELECT * FROM DeliveryProviderTypes WHERE ProviderTypeID = @ProviderTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN
	END

	UPDATE   DeliveryProviders
	   SET   ProviderTypeID = @ProviderTypeID 
		   , Description = @Description 
		   , ProviderConfig = @ProviderConfig
		   , ModifiedBy = @UserName
		   , ModifiedOnUtc = GETUTCDATE()
	 WHERE   ProviderID = @ProviderID

END
GO

COMMIT TRAN
GO
