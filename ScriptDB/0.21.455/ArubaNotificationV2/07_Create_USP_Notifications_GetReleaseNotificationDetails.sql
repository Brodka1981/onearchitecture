SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetReleaseNotificationDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetReleaseNotificationDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetReleaseNotificationDetails]
	@ReleaseNotificationID INT
AS
BEGIN

		SELECT rn.[ReleaseNotificationID]
			  ,rn.[ReleaseID]
			  , r.[ReleaseName]
			  ,rn.[ServiceTypeCode]
			  ,rn.[NotificationTypeCode]
			  ,rn.[CreatedOnUtc]
			  ,rn.[CreatedBy]
		  FROM    [ReleaseNotifications] rn
	INNER JOIN    [Releases] r
			ON  r.[ReleaseID] = rn.[ReleaseID]
		 WHERE rn.[ReleaseNotificationID] = @ReleaseNotificationID

END
GO

COMMIT TRAN
GO
