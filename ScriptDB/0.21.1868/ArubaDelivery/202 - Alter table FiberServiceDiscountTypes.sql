USE [ArubaDelivery]
GO


-- FiberServiceDiscountTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'MaxOneTimeAmount')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD MaxOneTimeAmount DECIMAL(18,2) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'IsCustomApply')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD IsCustomApply BIT NOT NULL DEFAULT(0)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'IsApplyHidden')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD IsApplyHidden BIT NOT NULL DEFAULT(0)
END