SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'FN' AND name = 'FN_Notifications_GetMasterTemplateActiveReleasesXML')
	DROP FUNCTION [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML]
GO

-- =============================================
-- Author:		Alessio Badini
-- Create date: 22-04-2020
-- Description:
-- Returns an XML that represents an array of 
-- active Releases in witch is included
-- the specified MasterTemplate
-- =============================================
CREATE FUNCTION [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML] (
	@MasterTemplateID INT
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
			SELECT [ReleaseName], [CreatedBy] FROM [dbo].[FN_Notifications_GetMasterTemplateActiveReleases](@MasterTemplateID)
			FOR XML PATH('ActiveRelease'), TYPE
		) FOR XML PATH('Items'), ROOT('ActiveReleasesCollection')
	);

	RETURN @ActiveReleases;
END
GO

COMMIT TRAN
GO
