SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTypesBase')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTypesBase]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTypesBase]
AS
BEGIN

	SELECT   nt.NotificationTypeID
		   , nt.NotificationTypeCode
	  FROM   NotificationTypes AS nt

END
GO

COMMIT TRAN
GO
