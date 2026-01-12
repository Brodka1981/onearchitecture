
USE [ArubaNotification]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'Notification'
                    AND COLUMN_NAME = 'DefaultSender')
BEGIN

	ALTER TABLE [dbo].[Notification] ADD DefaultSender varchar(255) NULL

END
GO

