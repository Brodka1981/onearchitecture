SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetReleaseDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetReleaseDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetReleaseDetails]
	@ReleaseName VARCHAR(100)
AS
BEGIN

	 SELECT  [ReleaseID]
			,[ReleaseName]
			,[StatusID]
			,[ReleaseNumber]
			,[Description]
			,[TestQueue]
			,[ExternalUrl]
			,[ScriptVersion]
			,[ReleasedOnUtc]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifiedOnUtc]
			,[ModifiedBy]
	   FROM  [Releases]
	  WHERE	 [ReleaseName] = @ReleaseName

END
GO

COMMIT TRAN
GO
