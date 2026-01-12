USE [ArubaNotification]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=143)
BEGIN
	INSERT INTO [dbo].[NotificationTypes] VALUES (143, N'Account Registration GDPR Mail')
END

GO