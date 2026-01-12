USE [ArubaNotification]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=145)
BEGIN
	INSERT INTO [dbo].[NotificationTypes] VALUES (145, N'Cloud Expire Device')
END

GO


