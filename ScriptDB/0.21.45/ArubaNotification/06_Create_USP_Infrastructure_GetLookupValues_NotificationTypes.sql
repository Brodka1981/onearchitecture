USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetLookupValues_NotificationTypes')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetLookupValues_NotificationTypes]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetLookupValues_NotificationTypes]	
AS
BEGIN

	SELECT [NotificationTypeID],[NotificationTypeDescription]
	  FROM [NotificationTypes]

END
GO

COMMIT TRAN
