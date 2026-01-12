SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResourcesByName')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResourcesByName]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetResourcesByName]
	@ResourcesNames NVARCHAR(MAX)
AS
BEGIN
	
	SELECT [ResourceID]
		  ,[ResourceName]
		  ,[ResourceUrl]
		  ,[dbo].[FN_Notifications_GetResourceActiveReleasesXML]([ResourceName]) As [ActiveReleases]
	  FROM [Resources]
	 WHERE [ResourceName] IN (SELECT ID FROM fnSplitter(@ResourcesNames, '|'))

END
GO

COMMIT TRAN
GO
