SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostDeliveryProvider')
	DROP PROCEDURE [dbo].[USP_Notifications_PostDeliveryProvider]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostDeliveryProvider]
	@ProviderTypeID INT,
	@Description NVARCHAR(255),
	@ProviderConfig NVARCHAR(MAX),
	@UserName NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM DeliveryProviderTypes WHERE ProviderTypeID = @ProviderTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN;
	END

	INSERT INTO DeliveryProviders (ProviderTypeID, Description, ProviderConfig, CreatedBy, CreatedOnUtc)
		 VALUES (@ProviderTypeID, @Description, @ProviderConfig, @UserName, GETUTCDATE())
	 
	 SET @ID = SCOPE_IDENTITY()
END
GO

COMMIT TRAN
GO
