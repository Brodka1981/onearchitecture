SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationParameters')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationParameters]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationParameters]
	@NotificationEventID INT
AS
BEGIN
	
	SELECT [ParameterName], [ParameterValue], [ParameterTypeID], [ToObfuscate]
	  FROM [NotificationEventParameters]
	 WHERE [NotificationEventID] = @NotificationEventID

END
GO

COMMIT TRAN
GO
