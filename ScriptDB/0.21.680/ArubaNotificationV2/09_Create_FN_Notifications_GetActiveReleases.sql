SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'FN_Notifications_GetActiveReleases')
	DROP FUNCTION [dbo].[FN_Notifications_GetActiveReleases]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 22-04-2020
-- Description:
-- Returns active Releases in witch is included
-- the specified Notification
-- =============================================
CREATE FUNCTION [dbo].[FN_Notifications_GetActiveReleases] (
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50)
)
RETURNS @ActiveReleases TABLE ([ReleaseID] INT, [ReleaseName] VARCHAR(100), [CreatedBy] NVARCHAR(50))
AS
BEGIN

	INSERT INTO @ActiveReleases ([ReleaseID], [ReleaseName], [CreatedBy])
		SELECT  DISTINCT
			    r.[ReleaseID]
			  , r.[ReleaseName]
			  , r.[CreatedBy]
		  FROM    [Releases] r
	INNER JOIN    [ReleaseNotifications] rn
			ON rn.[ReleaseID] = r.[ReleaseID]
		 WHERE  r.[StatusID] != 4 /* Released */
		   AND  r.[StatusID] != 5 /* Aborted */
		   AND rn.[ServiceTypeCode] = @ServiceTypeCode
		   AND rn.[NotificationTypeCode] = @NotificationTypeCode

	RETURN;
END
GO

COMMIT TRAN
GO
