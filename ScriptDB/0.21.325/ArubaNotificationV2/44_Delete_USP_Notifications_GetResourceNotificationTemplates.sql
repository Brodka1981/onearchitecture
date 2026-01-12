SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResourceNotificationTemplates')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResourceNotificationTemplates]
GO

COMMIT TRAN
GO
