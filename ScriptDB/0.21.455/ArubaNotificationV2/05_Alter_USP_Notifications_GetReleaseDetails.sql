SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetReleaseDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetReleaseDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetReleaseDetails]
	@ReleaseID INT = NULL,
	@ReleaseName VARCHAR(100) = NULL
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
	  WHERE	(@ReleaseID IS NULL OR [ReleaseID] = @ReleaseID)
		AND	(@ReleaseName IS NULL OR [ReleaseName] = @ReleaseName)

END
GO

COMMIT TRAN
GO
