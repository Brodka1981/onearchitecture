SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationObfuscatedParameters')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationObfuscatedParameters]
GO

COMMIT TRAN
GO
