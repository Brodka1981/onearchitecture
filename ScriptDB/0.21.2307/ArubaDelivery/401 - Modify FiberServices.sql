USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServices') AND [name] = 'BillingRateId' AND is_nullable = 1)
BEGIN
    ALTER TABLE FiberServices ALTER COLUMN BillingRateId INT NOT NULL
END
