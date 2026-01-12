SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

 -- 12/07/2016 11:31:46 --

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetServiceTypeProviders')
	DROP PROCEDURE [dbo].[USP_Notifications_GetServiceTypeProviders]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetServiceTypeProviders]
	@ServiceTypeID INT
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM ServiceTypes WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service Type does not exist.', 16, 1);
		RETURN;
	END

		SELECT   [ServiceTypeProviderID]
			   , [ServiceTypeID]
			   , [ProviderID]
			   , [Sender]
			   , [CreatedOnUtc]
			   , [CreatedBy]
			   , [ModifiedOnUtc]
			   , [ModifiedBy]
	     FROM    [ServiceTypeProviders]
	    WHERE    [ServiceTypeID] = @ServiceTypeID

END
GO

COMMIT TRAN
GO
