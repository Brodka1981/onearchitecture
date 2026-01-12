USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsAutoSuspensionEnabled')
BEGIN
    ALTER TABLE FiberServices ADD IsAutoSuspensionEnabled BIT NOT NULL DEFAULT(1)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsAutoDeactivationEnabled')
BEGIN
    ALTER TABLE FiberServices ADD IsAutoDeactivationEnabled BIT NOT NULL DEFAULT(1)
END