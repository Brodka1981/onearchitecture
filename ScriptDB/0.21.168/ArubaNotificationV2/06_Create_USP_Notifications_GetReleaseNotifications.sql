SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetReleaseNotifications')
	DROP PROCEDURE [dbo].[USP_Notifications_GetReleaseNotifications]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetReleaseNotifications]
	@ReleaseID INT
AS
BEGIN

	 SELECT  [ReleaseNotificationID]
			,[ReleaseID]
			,[ServiceTypeCode]
			,[NotificationTypeCode]
			,[CreatedOnUtc]
			,[CreatedBy]
	   FROM  [ReleaseNotifications]
	  WHERE	 [ReleaseID] = @ReleaseID

END
GO

COMMIT TRAN
GO
