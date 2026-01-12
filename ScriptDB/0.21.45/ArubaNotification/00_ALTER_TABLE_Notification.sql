USE [ArubaNotification]

BEGIN TRAN

IF ((SELECT CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'Notification'
	AND COLUMN_NAME = 'Description') = -1)
BEGIN
	ALTER TABLE [dbo].[Notification] ALTER COLUMN [Description] NVARCHAR(250) NOT NULL;
END

IF (NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplate'
	AND COLUMN_NAME = 'CreatedOnUtc'))
BEGIN
	ALTER TABLE [dbo].[NotificationTemplate] ADD [CreatedOnUtc] DATETIME NULL;
	ALTER TABLE [dbo].[NotificationTemplate] ADD [CreatedBy] NVARCHAR(64) NULL;
	ALTER TABLE [dbo].[NotificationTemplate] ADD [ModifiedOnUtc] DATETIME NULL;
	ALTER TABLE [dbo].[NotificationTemplate] ADD [ModifiedBy] NVARCHAR(64) NULL;
	
	EXEC (
	'UPDATE [dbo].[NotificationTemplate]
	   SET [dbo].[NotificationTemplate].[CreatedOnUtc] = [n].[CreatedOnUtc],
		   [dbo].[NotificationTemplate].[CreatedBy] = [n].[CreatedBy],
		   [dbo].[NotificationTemplate].[ModifiedOnUtc] = [n].[ModifiedOnUtc],
		   [dbo].[NotificationTemplate].[ModifiedBy] = [n].[ModifiedBy]
	  FROM [dbo].[Notification] n JOIN [dbo].[NotificationTemplate] nt ON ([n].NotificationID = [nt].[NotificationID])')
END
GO

COMMIT TRAN
GO
