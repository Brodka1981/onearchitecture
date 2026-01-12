SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetDeliveryProviderDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviderDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviderDetails]
	@ProviderID INT
AS
BEGIN
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [ProviderID] = @ProviderID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER|Delivery provider does not exist.', 16, 1);
		RETURN;
	END

	SELECT [ProviderID]
		  ,[ProviderTypeID]
		  ,[Name]
		  ,[Description]
		  ,[ProviderConfig]
		  ,[CertificationTypeID]
		  ,[CreatedOnUtc]
		  ,[CreatedBy]
		  ,[ModifiedOnUtc]
		  ,[ModifiedBy]
	  FROM [DeliveryProviders]
	 WHERE [ProviderID] = @ProviderID
END
GO

COMMIT TRAN
GO
