SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplateVersion')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateVersion]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateVersion]
	@MasterTemplateHistoryID INT
AS
BEGIN

	  SELECT [MasterTemplateHistoryID]
			,[MasterTemplateID]
			,[MasterTemplateName]
			,[Description]
			,[StatusID]
			,[TemplateContent]
			,[Note]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifiedOnUtc]
			,[ModifiedBy]
		FROM [MasterTemplateHistory]
	   WHERE [MasterTemplateHistoryID] = @MasterTemplateHistoryID

END
GO

COMMIT TRAN
GO
