USE [ArubaDelivery]
GO

-- FiberServiceSvlansProvisioning

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceSvlansProvisioning') AND [name] = 'FiberServiceSvlanProvisioningId')
BEGIN
	ALTER TABLE FiberServiceSvlansProvisioning ALTER COLUMN FiberServiceSvlanProvisioningId INT NOT NULL
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE CCU ON TC.CONSTRAINT_NAME = CCU.CONSTRAINT_NAME
            WHERE TC.TABLE_NAME = 'FiberServiceSvlansProvisioning' AND TC.CONSTRAINT_NAME = 'PK_FiberServiceSvlansProvisioning' AND CCU.COLUMN_NAME = 'ProvisioningOrderCode')
BEGIN
    ALTER TABLE FiberServiceSvlansProvisioning DROP CONSTRAINT PK_FiberServiceSvlansProvisioning
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE CCU ON TC.CONSTRAINT_NAME = CCU.CONSTRAINT_NAME
                WHERE TC.TABLE_NAME = 'FiberServiceSvlansProvisioning' AND TC.CONSTRAINT_NAME = 'PK_FiberServiceSvlansProvisioning' AND CCU.COLUMN_NAME = 'FiberServiceSvlanProvisioningId')
BEGIN
    ALTER TABLE FiberServiceSvlansProvisioning ADD CONSTRAINT PK_FiberServiceSvlansProvisioning PRIMARY KEY (FiberServiceSvlanProvisioningId)
END