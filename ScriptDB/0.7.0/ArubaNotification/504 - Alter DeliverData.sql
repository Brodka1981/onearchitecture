
USE [ArubaNotification]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'DeliverData'
                    AND COLUMN_NAME = 'Sender')
BEGIN

	ALTER TABLE [dbo].[DeliverData] ADD Sender varchar(255) NULL

END
GO