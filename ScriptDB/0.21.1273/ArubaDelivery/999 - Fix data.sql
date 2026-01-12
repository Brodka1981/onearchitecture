USE ArubaDelivery

BEGIN TRANSACTION

UPDATE FiberServices 
SET EstimatedDownloadSpeed = TRY_CAST(EstimatedDownloadSpeed AS DECIMAL(5,2)),
	EstimatedUploadSpeed = TRY_CAST(EstimatedUploadSpeed AS DECIMAL(5,2))
WHERE FiberServiceConnectionTypeVariantId IN (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code IN ('VDSL_FW_FTTS','EVDSL_FW_FTTS','VDSL_FW_VULA','EVDSL_FW_VULA'))

-- at this point all values are for sure numerical or null

UPDATE FiberServices SET EstimatedDownloadSpeed = '100.00' WHERE EstimatedDownloadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS')
UPDATE FiberServices SET EstimatedUploadSpeed = '30.00' WHERE EstimatedUploadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS')

UPDATE FiberServices SET EstimatedDownloadSpeed = '200.00' WHERE EstimatedDownloadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS')
UPDATE FiberServices SET EstimatedUploadSpeed = '30.00' WHERE EstimatedUploadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS')

UPDATE FiberServices SET EstimatedDownloadSpeed = '100.00' WHERE EstimatedDownloadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA')
UPDATE FiberServices SET EstimatedUploadSpeed = '20.00' WHERE EstimatedUploadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA')

UPDATE FiberServices SET EstimatedDownloadSpeed = '200.00' WHERE EstimatedDownloadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA')
UPDATE FiberServices SET EstimatedUploadSpeed = '20.00' WHERE EstimatedUploadSpeed IS NULL AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA')

-- at this point all values are numerical 

UPDATE FiberServices SET EstimatedDownloadSpeed = '100.00' WHERE TRY_CAST(EstimatedDownloadSpeed AS DECIMAL(5,2)) > 100 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS')
UPDATE FiberServices SET EstimatedUploadSpeed = '30.00' WHERE TRY_CAST(EstimatedUploadSpeed AS DECIMAL(5,2)) > 30 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS')

UPDATE FiberServices SET EstimatedDownloadSpeed = '200.00' WHERE TRY_CAST(EstimatedDownloadSpeed AS DECIMAL(5,2)) > 200 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS')
UPDATE FiberServices SET EstimatedUploadSpeed = '30.00' WHERE TRY_CAST(EstimatedUploadSpeed AS DECIMAL(5,2)) > 30 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS')

UPDATE FiberServices SET EstimatedDownloadSpeed = '100.00' WHERE TRY_CAST(EstimatedDownloadSpeed AS DECIMAL(5,2)) > 100 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA')
UPDATE FiberServices SET EstimatedUploadSpeed = '20.00' WHERE TRY_CAST(EstimatedUploadSpeed AS DECIMAL(5,2)) > 20 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA')

UPDATE FiberServices SET EstimatedDownloadSpeed = '200.00' WHERE TRY_CAST(EstimatedDownloadSpeed AS DECIMAL(5,2)) > 200 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA')
UPDATE FiberServices SET EstimatedUploadSpeed = '20.00' WHERE TRY_CAST(EstimatedUploadSpeed AS DECIMAL(5,2)) > 20 AND FiberServiceConnectionTypeVariantId = (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA')

-- at this point all values are from correct range

COMMIT