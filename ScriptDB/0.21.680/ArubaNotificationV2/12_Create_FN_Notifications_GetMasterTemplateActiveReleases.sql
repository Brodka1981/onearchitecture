SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'FN_Notifications_GetMasterTemplateActiveReleases')
	DROP FUNCTION [dbo].[FN_Notifications_GetMasterTemplateActiveReleases]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 24-04-2020
-- Description:
-- Returns active Releases in witch is included
-- the specified MasterTemplate
-- =============================================
CREATE FUNCTION [dbo].[FN_Notifications_GetMasterTemplateActiveReleases] (
	@MasterTemplateID INT
)
RETURNS @ActiveReleases TABLE ([ReleaseID] INT, [ReleaseName] VARCHAR(100), [CreatedBy] NVARCHAR(50))
AS
BEGIN

	INSERT INTO @ActiveReleases ([ReleaseID], [ReleaseName], [CreatedBy])
		SELECT    DISTINCT
			    r.[ReleaseID]
			  , r.[ReleaseName]
			  , r.[CreatedBy]
		  FROM    [MasterTemplates] m
	INNER JOIN    [NotificationTemplates] t
			ON  t.[MasterTemplateID] = m.[MasterTemplateID]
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
		   AND  m.[MasterTemplateID] = @MasterTemplateID

	RETURN;
END
GO

COMMIT TRAN
GO
