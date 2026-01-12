SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplatesBase')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplatesBase]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplatesBase]
AS
BEGIN
	
	SELECT [MasterTemplateID]
		 , [MasterTemplateName]
	  FROM [MasterTemplates]
	 WHERE [StatusID] != 4 /* Deleted */

END
GO

COMMIT TRAN
GO
