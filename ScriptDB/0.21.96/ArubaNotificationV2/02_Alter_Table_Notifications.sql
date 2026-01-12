SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO


IF (EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'Notifications'
	AND COLUMN_NAME = 'Sender'))
BEGIN
	
	EXEC (
	'INSERT INTO [dbo].[NotificationSenders]
	([NotificationID]
	,[ProviderTypeID]
	,[Sender]
	,[CreatedOnUtc]
	,[CreatedBy])
	SELECT
		[NotificationID],
		1 As [ProviderTypeID],
		[Sender],
		ISNULL([ModifiedOnUtc], [CreatedOnUtc]) As [CreatedOnUtc],
		ISNULL([ModifiedBy], [CreatedBy]) As [CreatedBy]
	FROM [Notifications]
	WHERE [Sender] IS NOT NULL AND [Sender] != ''''
	ORDER BY [NotificationID]')

	ALTER TABLE [dbo].[Notifications] DROP COLUMN [Sender];
END
GO


COMMIT
GO
