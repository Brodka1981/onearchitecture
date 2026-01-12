USE [ArubaNotification]
GO

DECLARE @notificationDescription NVARCHAR(50) = N'Commercial Contract Upgrade Orders Saved'
DECLARE @notificationId INT = (SELECT [NotificationId] FROM [dbo].[Notification] WHERE [Description] = @notificationDescription)

DECLARE @parameterTypeDescription NVARCHAR(8) = N'string'
DECLARE @parameterTypeId INT = (SELECT [ParameterTypeID] FROM [dbo].[ParameterTypes] WHERE Description = @parameterTypeDescription)

DECLARE @modifiedBy NVARCHAR(50) = N'system'
DECLARE @parameterName NVARCHAR(50) = N'LOGIN'

IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterName)
BEGIN
	INSERT INTO [dbo].[Parameters]
	VALUES (@notificationId, @parameterName, @parameterTypeId, 1, GETDATE(), @modifiedBy, null, null)
END