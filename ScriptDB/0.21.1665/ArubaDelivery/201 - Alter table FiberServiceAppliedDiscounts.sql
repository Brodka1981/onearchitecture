USE [ArubaDelivery]
GO


-- FiberServiceAppliedDiscounts

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name] = 'VoucherCode')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD VoucherCode NVARCHAR(255) NULL
END