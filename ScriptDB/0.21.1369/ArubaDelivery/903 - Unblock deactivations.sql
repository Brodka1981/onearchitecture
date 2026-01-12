USE ArubaDelivery
GO

UPDATE FSWO
SET FSWO.EndDateUtc = FSO.RequestDateUtc,
	FSWO.FiberServiceWorkOrderStatusId = 19 -- DeactivationCompleted
FROM FiberServices FS
JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = (SELECT MAX(FSWO2.FiberServiceWorkOrderId) FROM FiberServiceWorkOrders FSWO2 WHERE FSWO2.FiberServiceId = FS.ServiceId AND FSWO2.FiberServiceWorkOrderTypeId = 3)
JOIN FiberServiceOperations FSO ON FSO.FiberServiceOperationId = (SELECT MAX(FSO2.FiberServiceOperationId) FROM FiberServiceOperations FSO2 WHERE FSO2.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId AND FSO2.FiberServiceEventTypeId = 15 AND FSO2.ResponseSuccess = 1) -- deactivation request correctly sent 
WHERE FS.ConnectivityServiceStatusId = 7 AND FSWO.FiberServiceWorkOrderStatusId = 18 -- DeactivationStarted
