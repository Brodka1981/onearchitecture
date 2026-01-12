USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'DefaultContractDurationMonths')
BEGIN
    ALTER TABLE FiberServiceTypes ADD DefaultContractDurationMonths INT NULL -- CHANGE TO NOT NULL
END