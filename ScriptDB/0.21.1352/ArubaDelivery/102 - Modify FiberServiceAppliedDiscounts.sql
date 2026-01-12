USE [ArubaDelivery]
GO

-- FiberServiceAppliedDiscounts

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name] = 'FiberServiceAppliedDiscountId')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD FiberServiceAppliedDiscountId INT IDENTITY(1,1)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name] = 'IsCurrent')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD IsCurrent BIT NOT NULL DEFAULT 1
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name] = 'StartDate')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD StartDate DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name] = 'EndDate')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD EndDate DATETIME NULL
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceAppliedDiscounts') AND [name]='IX_FiberServiceAppliedDiscounts_OneOfKindAtTime')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceAppliedDiscounts_OneOfKindAtTime ON FiberServiceAppliedDiscounts(FiberServiceId, DiscountCode) WHERE IsCurrent = 1;
END
GO



IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE CCU ON TC.CONSTRAINT_NAME = CCU.CONSTRAINT_NAME
            WHERE TC.TABLE_NAME = 'FiberServiceAppliedDiscounts' AND TC.CONSTRAINT_NAME = 'PK_FiberServiceAppliedDiscounts' AND CCU.COLUMN_NAME IN ('FiberServiceId', 'DiscountCode'))
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts DROP CONSTRAINT PK_FiberServiceAppliedDiscounts
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE CCU ON TC.CONSTRAINT_NAME = CCU.CONSTRAINT_NAME
                WHERE TC.TABLE_NAME = 'FiberServiceAppliedDiscounts' AND TC.CONSTRAINT_NAME = 'PK_FiberServiceAppliedDiscounts' AND CCU.COLUMN_NAME = 'FiberServiceAppliedDiscountId')
BEGIN
    ALTER TABLE FiberServiceAppliedDiscounts ADD CONSTRAINT PK_FiberServiceAppliedDiscounts PRIMARY KEY (FiberServiceAppliedDiscountId)
END
GO