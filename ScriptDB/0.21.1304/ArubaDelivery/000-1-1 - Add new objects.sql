USE [ArubaDelivery]
GO


-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MiseVoucherCode')
BEGIN
	ALTER TABLE FiberServices ADD MiseVoucherCode NVARCHAR(255) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MiseVoucherRequestDate')
BEGIN
	ALTER TABLE FiberServices ADD MiseVoucherRequestDate DATETIME NULL
END


-- FiberserviceReminders

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberserviceReminders') AND [name] = 'IsProcessingAborted')
BEGIN
	ALTER TABLE FiberserviceReminders ADD IsProcessingAborted BIT NULL
END