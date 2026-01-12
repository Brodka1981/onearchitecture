SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResourceDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResourceDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetResourceDetails]
	@ResourceID INT
AS
BEGIN
	
	IF (NOT EXISTS (SELECT * FROM [Resources] where [ResourceID] = @ResourceID))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END


	SELECT r.[ResourceID]
	      ,r.[ResourceName]
		  ,r.[ResourceUrl]
		  ,r.[CreatedOnUtc]
		  ,r.[CreatedBy]
		  ,r.[ModifiedOnUtc]
		  ,r.[ModifiedBy]
		  ,  [dbo].[FN_Notifications_GetResourceActiveReleasesXML](r.[ResourceName]) As [ActiveReleases]
	  FROM   [Resources] r 
	 WHERE r.[ResourceID] = @ResourceID

END
GO

COMMIT TRAN
GO
