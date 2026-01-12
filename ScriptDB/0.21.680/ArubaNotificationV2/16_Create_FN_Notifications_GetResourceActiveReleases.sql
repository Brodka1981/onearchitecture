SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'FN_Notifications_GetResourceActiveReleases')
	DROP FUNCTION [dbo].[FN_Notifications_GetResourceActiveReleases]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 27-04-2020
-- Description:
-- Returns active Releases in witch is included
-- the specified Resource
-- =============================================
CREATE FUNCTION [dbo].[FN_Notifications_GetResourceActiveReleases] (
	@ResourceName VARCHAR(50)
)
RETURNS @ActiveReleases TABLE ([ReleaseID] INT, [ReleaseName] VARCHAR(100), [CreatedBy] NVARCHAR(50))
AS
BEGIN

	INSERT INTO @ActiveReleases ([ReleaseID], [ReleaseName], [CreatedBy])
		SELECT    DISTINCT
			    r.[ReleaseID]
			  , r.[ReleaseName]
			  , r.[CreatedBy]
		  FROM (SELECT    DISTINCT
						r.[ReleaseID]
					  , r.[ReleaseName]
					  , r.[CreatedBy]
				  FROM    [UsedResources] ur
			INNER JOIN    [NotificationTemplates] t
					ON  t.[NotificationID] = ur.[NotificationID]
				   AND  t.[LanguageID] = ur.[LanguageID]
				   AND  t.[ChannelID] = ur.[ChannelID]
			INNER JOIN    [Notifications] n
					ON  n.[NotificationID] = ur.[NotificationID]
			INNER JOIN    [ServiceTypes] s
					ON  s.[ServiceTypeID] = n.[ServiceTypeID]
			INNER JOIN    [NotificationTypes] nt
					ON nt.[NotificationTypeID] = n.[NotificationTypeID]
			INNER JOIN    [ReleaseNotifications] rn
					ON rn.[ServiceTypeCode] = s.[ServiceTypeCode]
				   AND rn.[NotificationTypeCode] = nt.[NotificationTypeCode]
			INNER JOIN    [Releases] r
					ON  r.[ReleaseID] = rn.[ReleaseID]
				 WHERE  r.[StatusID] != 4 /* Released */
				   AND  r.[StatusID] != 5 /* Aborted */
				   AND  t.[StatusID] != 4 /* Deleted */
				   AND ur.[ResourceName] = @ResourceName

				UNION ALL

				SELECT    DISTINCT
						r.[ReleaseID]
					  , r.[ReleaseName]
					  , r.[CreatedBy]
				  FROM    [MasterTemplateUsedResources] ur
			INNER JOIN    [NotificationTemplates] t
					ON  t.[MasterTemplateID] = ur.[MasterTemplateID]
			INNER JOIN    [Notifications] n
					ON  n.[NotificationID] = t.[NotificationID]
			INNER JOIN    [ServiceTypes] s
					ON  s.[ServiceTypeID] = n.[ServiceTypeID]
			INNER JOIN    [NotificationTypes] nt
					ON nt.[NotificationTypeID] = n.[NotificationTypeID]
			INNER JOIN    [ReleaseNotifications] rn
					ON rn.[ServiceTypeCode] = s.[ServiceTypeCode]
				   AND rn.[NotificationTypeCode] = nt.[NotificationTypeCode]
			INNER JOIN    [Releases] r
					ON  r.[ReleaseID] = rn.[ReleaseID]
				 WHERE  r.[StatusID] != 4 /* Released */
				   AND  r.[StatusID] != 5 /* Aborted */
				   AND  t.[StatusID] != 4 /* Deleted */
				   AND ur.[ResourceName] = @ResourceName
		   ) r

	RETURN;
END
GO

COMMIT TRAN
GO
