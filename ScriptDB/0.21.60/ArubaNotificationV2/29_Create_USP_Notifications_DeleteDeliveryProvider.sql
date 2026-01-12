SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteDeliveryProvider')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteDeliveryProvider]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteDeliveryProvider]
	@ProviderID INT
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM DeliveryProviders WHERE [ProviderID] = @ProviderID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER|Delivery Provider does not exist.', 16, 1);
		RETURN;
	END

    IF EXISTS(SELECT * FROM [ServiceTypeProviders] WHERE [ProviderID] = @ProviderID)
	BEGIN
         RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_DELIVERY_PROVIDER_SERVICE_TYPE_PROVIDERS_EXIST|Cannot delete Delivery Provider because Service Type Providers still exist.', 16, 1);
         RETURN;
    END

	DELETE [DeliveryProviders] WHERE [ProviderID] = @ProviderID

END
GO

COMMIT TRAN
GO
