USE [ArubaDelivery]
GO

-- FiberServiceReminders

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceReminders') AND [name] = 'ReminderContext' AND is_nullable = 1)
BEGIN
	ALTER TABLE FiberServiceReminders ALTER COLUMN ReminderContext VARCHAR(255) NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes i
				JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
				JOIN sys.columns col ON col.object_id = i.object_id AND col.column_id = ic.column_id 
				WHERE col.[name] = 'ReminderContext' AND i.[name] = 'PK_FiberServiceReminders' AND i.is_primary_key = 1)
BEGIN
	ALTER TABLE FiberServiceReminders DROP CONSTRAINT PK_FiberServiceReminders

	ALTER TABLE FiberServiceReminders ADD CONSTRAINT PK_FiberServiceReminders PRIMARY KEY CLUSTERED (FiberServiceId, ReminderCode, ReminderContext)
END