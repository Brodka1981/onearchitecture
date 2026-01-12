

USE ArubaMessageBroker
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'ConfigQueue'
                    AND COLUMN_NAME = 'IsVolatile')
BEGIN

	ALTER TABLE dbo.ConfigQueue ADD IsVolatile bit NOT NULL CONSTRAINT DF_ConfigQueue_IsVolatile DEFAULT 0

END

GO