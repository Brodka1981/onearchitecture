USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsDeactivationPending')
BEGIN
    ALTER TABLE FiberServices ADD IsDeactivationPending BIT NOT NULL DEFAULT(0)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'AreExternalIdsDismissed')
BEGIN
    ALTER TABLE FiberServices ADD AreExternalIdsDismissed BIT NOT NULL DEFAULT(0)
END