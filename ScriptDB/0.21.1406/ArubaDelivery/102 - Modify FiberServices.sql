USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContractEndDate')
BEGIN
    ALTER TABLE FiberServices ADD ContractEndDate DATETIME NULL
END