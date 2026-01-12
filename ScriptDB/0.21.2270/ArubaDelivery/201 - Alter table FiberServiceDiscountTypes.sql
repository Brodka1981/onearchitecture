USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceDiscountTypes') AND [name] = 'IsBundle')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD IsBundle BIT NOT NULL DEFAULT 0
END
