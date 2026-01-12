USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'DefaultContractDurationMonths' AND is_nullable = 1)
BEGIN
    ALTER TABLE FiberServiceTypes ALTER COLUMN DefaultContractDurationMonths INT NOT NULL
END