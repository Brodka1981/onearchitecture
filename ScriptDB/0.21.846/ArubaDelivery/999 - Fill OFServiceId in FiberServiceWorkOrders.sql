USE ArubaDelivery
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

-- update activation in progress work orders that have Radius/ACS processing pending or done (because revert can happen)
UPDATE FSWO
SET FSWO.OFServiceId = FS.OFServiceId
FROM FiberServiceWorkOrders FSWO
JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
JOIN [Services] S ON S.ServiceID = FS.ServiceId
JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
WHERE 
	FSWOS.[Name] IN ('ActivationAccepted', 'ActivationAcceptSuspended', 'ActivationCompleted')
	AND S.ActivatedOnUtc IS NULL
	AND FS.OFServiceId IS NOT NULL
	AND FS.ServiceId IN
	(
		SELECT FSWO2.FiberServiceId
		FROM FiberServiceOperations FSO2
		JOIN FiberServiceWorkOrders FSWO2 ON FSWO2.FiberServiceWorkOrderId = FSO2.FiberServiceWorkOrderId
		WHERE FSO2.FiberServiceEventTypeId = 4 AND FSO2.ProcessingSuccess = 1 -- accettato ok
		GROUP BY FSWO2.FiberServiceId
		HAVING COUNT(1) = 1
	)
	AND FSWO.OFServiceId IS NULL

-- update activation in progress work orders that have Radius/ACS revert processing pending
UPDATE FSWO
SET FSWO.OFServiceId = FS.OFServiceId
FROM FiberServiceWorkOrders FSWO
JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
WHERE 
	FSWOS.[Name] IN ('ActivationCancelled', 'ActivationCompleteFailed')
	AND (FSWO.IsRadiusProcessed IS NOT NULL OR FSWO.IsAcsProcessed IS NOT NULL)
	AND FS.OFServiceId IS NOT NULL
	AND FS.ServiceId IN
	(
		SELECT FSWO2.FiberServiceId
		FROM FiberServiceOperations FSO2
		JOIN FiberServiceWorkOrders FSWO2 ON FSWO2.FiberServiceWorkOrderId = FSO2.FiberServiceWorkOrderId
		WHERE FSO2.FiberServiceEventTypeId = 4 AND FSO2.ProcessingSuccess = 1 -- accettato ok
		GROUP BY FSWO2.FiberServiceId
		HAVING COUNT(1) = 1
	)
	AND FSWO.OFServiceId IS NULL

-- update all deactivation work orders
UPDATE FSWO
SET FSWO.OFServiceId = FS.OFServiceId
FROM FiberServiceWorkOrders FSWO
JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
WHERE 
	FSWO.FiberServiceWorkOrderTypeId = 3 -- deactivation
	AND FS.OFServiceId IS NOT NULL
	AND FSWO.OFServiceId IS NULL

COMMIT
