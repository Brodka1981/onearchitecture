SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaNotification]
GO


DELETE [NotificationTemplateAttachments] WHERE [NotificationID] IN (
	SELECT [NotificationID] FROM [Notification] WHERE [NotificationTypeID] IN (72,77,92,93)
)

DELETE [NotificationTemplate] WHERE [NotificationID] IN (
	SELECT [NotificationID] FROM [Notification] WHERE [NotificationTypeID] IN (72,77,92,93)
)

DELETE [Parameters] WHERE [NotificationID] IN (
	SELECT [NotificationID] FROM [Notification] WHERE [NotificationTypeID] IN (72,77,92,93)
)

DELETE [Notification] WHERE [NotificationTypeID] IN (72,77,92,93)

DELETE [NotificationTypes] WHERE [NotificationTypeID] IN (72,77,92,93)

DELETE [ServiceTypes] WHERE [ServiceTypeID] = 33


COMMIT
GO
