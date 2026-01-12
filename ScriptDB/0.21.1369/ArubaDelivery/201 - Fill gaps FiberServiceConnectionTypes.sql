USE [ArubaDelivery]
GO


UPDATE FiberServiceConnectionTypes
SET ProviderProvisioningCode = 'FTTH GPON'
WHERE Code = 'FW_FTTH_GPON' AND ProviderProvisioningCode IS NULL

UPDATE FiberServiceConnectionTypes
SET ProviderProvisioningCode = 'FTTH VULA TI'
WHERE Code = 'FW_FTTH_VULA_TI' AND ProviderProvisioningCode IS NULL

UPDATE FiberServiceConnectionTypes
SET ProviderProvisioningCode = 'VDSL'
WHERE Code = 'FW_VDSL' AND ProviderProvisioningCode IS NULL

UPDATE FiberServiceConnectionTypes
SET ProviderProvisioningCode = 'VDSL VULA TI'
WHERE Code = 'FW_VDSL_VULA_TI' AND ProviderProvisioningCode IS NULL