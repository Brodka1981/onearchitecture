SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'FN' AND name = 'FN_Notifications_GetResourceActiveReleasesXML')
	DROP FUNCTION [dbo].[FN_Notifications_GetResourceActiveReleasesXML]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 27-04-2020
-- Description:
-- Returns an XML that represents an array of 
-- active Releases in witch is included
-- the specified Resource
-- =============================================
CREATE FUNCTION [dbo].[FN_Notifications_GetResourceActiveReleasesXML] (
	@ResourceName VARCHAR(50)
)
RETURNS XML
AS
BEGIN
	
	DECLARE @ActiveReleases XML;

	/*
	  Get ActiveRelease XML for ActiveReleasesCollection object
	  (See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev17/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ActiveReleasesCollection.cs)
	*/
	SELECT @ActiveReleases = (
		SELECT TOP 1 (
			SELECT [ReleaseName], [CreatedBy] FROM [dbo].[FN_Notifications_GetResourceActiveReleases](@ResourceName)
			FOR XML PATH('ActiveRelease'), TYPE
		) FOR XML PATH('Items'), ROOT('ActiveReleasesCollection')
	);

	RETURN @ActiveReleases;
END
GO

COMMIT TRAN
GO
