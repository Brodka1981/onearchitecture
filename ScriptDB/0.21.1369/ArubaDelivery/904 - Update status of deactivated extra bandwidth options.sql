USE ArubaDelivery
GO

UPDATE FSAS
SET FSAS.ServiceStatusId = 6, -- deactivated
	FSAS.DeactivatedOnUtc = CAST(FSWO.EndDateUtc AS DATE)
FROM FiberServices FS
JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = (SELECT MAX(FSWO2.FiberServiceWorkOrderId) FROM FiberServiceWorkOrders FSWO2 WHERE FSWO2.FiberServiceId = FS.ServiceId AND FSWO2.FiberServiceWorkOrderTypeId = 3)
JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceId = FS.ServiceId
JOIN FiberServiceAdditionalServiceTypes FSAST ON FSAST.FiberServiceAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId
WHERE FS.ConnectivityServiceStatusId = 7 AND FSAST.IsExtraBandwidth = 1 AND FSAS.ServiceStatusId = 2 AND FSWO.EndDateUtc IS NOT NULL

UPDATE FSAS
SET FSAS.ServiceStatusId = 5, -- deactivating
	FSAS.DeactivatedOnUtc = NULL
FROM FiberServices FS
JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = (SELECT MAX(FSWO2.FiberServiceWorkOrderId) FROM FiberServiceWorkOrders FSWO2 WHERE FSWO2.FiberServiceId = FS.ServiceId AND FSWO2.FiberServiceWorkOrderTypeId = 3)
JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceId = FS.ServiceId
JOIN FiberServiceAdditionalServiceTypes FSAST ON FSAST.FiberServiceAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId
WHERE FS.ConnectivityServiceStatusId = 7 AND FSAST.IsExtraBandwidth = 1 AND FSAS.ServiceStatusId = 2 AND FSWO.FiberServiceWorkOrderStatusId = 18 -- DeactivationStarted

-- check:
-- SELECT FS.ServiceId, FS.OFResourceId, FSWO.FiberServiceWorkOrderStatusId, FSAS.AdditionalServiceTypeId, FSAS.ServiceStatusId
-- FROM FiberServices FS
-- JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = (SELECT MAX(FSWO2.FiberServiceWorkOrderId) FROM FiberServiceWorkOrders FSWO2 WHERE FSWO2.FiberServiceId = FS.ServiceId AND FSWO2.FiberServiceWorkOrderTypeId = 3)
-- JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceId = FS.ServiceId
-- JOIN FiberServiceAdditionalServiceTypes FSAST ON FSAST.FiberServiceAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId
-- WHERE FS.ConnectivityServiceStatusId = 7 AND FSAST.IsExtraBandwidth = 1
