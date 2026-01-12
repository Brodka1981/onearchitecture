SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_SetDevelopingReleases')
	DROP PROCEDURE [dbo].[USP_Notifications_SetDevelopingReleases]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 13-05-2020
-- Description:
-- Force Releases to "Developing" status
-- and return updated ones
-- =============================================
CREATE PROCEDURE [dbo].[USP_Notifications_SetDevelopingReleases]
	@UserName NVARCHAR(50),
	@Releases XML OUTPUT
AS
BEGIN
	
	/* 
	Parsing @ActiveRelease
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev17/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ActiveReleasesCollection.cs)
	*/
	DECLARE @tmp TABLE ([ReleaseID] INT, [ReleaseName] VARCHAR(100), [CreatedBy] NVARCHAR(50))
	INSERT INTO @tmp ([ReleaseName], [CreatedBy])
	(SELECT
		 x.v.value('(ReleaseName/text())[1]', 'VARCHAR(100)')
		,x.v.value('(CreatedBy/text())[1]', 'NVARCHAR(50)')
	FROM @Releases.nodes('//ActiveReleasesCollection/Items/ActiveRelease') x(v))


	/* Filter the not "Developing" */
	DECLARE @Forced TABLE ([ReleaseID] INT, [ReleaseName] VARCHAR(100), [CreatedBy] NVARCHAR(50))
	INSERT INTO @Forced ([ReleaseID], [ReleaseName], [CreatedBy])
		(SELECT r.[ReleaseID]
			   ,r.[ReleaseName]
			   ,r.[CreatedBy]
		   FROM   @tmp t
	 INNER JOIN   [Releases] r
			 ON r.[ReleaseName] = t.[ReleaseName]
		  WHERE r.[StatusID] != 1 /* Developing */)


	/* Update to Developing Status */
	UPDATE r
	   SET r.[StatusID] = 1 /* Developing */
		  ,r.[ModifiedBy] = @UserName
		  ,r.[ModifiedOnUtc] = GETUTCDATE()
	  FROM   [Releases] r
INNER JOIN   @Forced f
		ON f.[ReleaseID] = r.[ReleaseID]
	 WHERE r.[StatusID] != 1 /* Developing */


	/*
	  Get ActiveRelease XML for ActiveReleasesCollection object
	  (See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev17/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ActiveReleasesCollection.cs)
	*/
	SELECT @Releases = (
		SELECT TOP 1 (
			SELECT [ReleaseName], [CreatedBy] FROM @Forced
			FOR XML PATH('ActiveRelease'), TYPE
		) FOR XML PATH('Items'), ROOT('ActiveReleasesCollection')
	);

END
GO

COMMIT TRAN
GO
