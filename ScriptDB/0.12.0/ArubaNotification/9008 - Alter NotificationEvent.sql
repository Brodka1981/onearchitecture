USE [ArubaNotification]
GO



	IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
					WHERE TABLE_NAME = 'NotificationEvent'
						AND COLUMN_NAME = 'ContractCode')
	BEGIN

		ALTER TABLE [dbo].[NotificationEvent] ADD ContractCode varchar(50) NULL

	END
	
	IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
					WHERE TABLE_NAME = 'NotificationEvent'
						AND COLUMN_NAME = 'UniqueContextCode')
	BEGIN

		ALTER TABLE [dbo].[NotificationEvent] ADD UniqueContextCode varchar(50) NULL

	END

