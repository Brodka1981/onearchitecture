USE ArubaDelivery

BEGIN TRANSACTION

-- for services with activation work orders in consistent state:

UPDATE FS
SET ActivationWorkOrderId = (
	SELECT TOP 1 FiberServiceWorkOrderId
	FROM FiberServiceWorkOrders
	WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1
	ORDER BY CompletionDateUtc DESC, (CASE WHEN EndDateUtc IS NULL THEN 0 ELSE 1 END), EndDateUtc DESC
)
FROM FiberServices FS
WHERE ActivationWorkOrderId IS NULL
	AND (SELECT COUNT(1) FROM FiberServiceWorkOrders WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND EndDateUtc IS NULL) <= 1 -- max 1 activation work order in progress
	AND (SELECT COUNT(1) FROM FiberServiceWorkOrders WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND CompletionDateUtc IS NOT NULL) <= 1 -- max 1 completed activation work order

-- for services with activation work orders in not consistent state (for some reason):

UPDATE FS
SET ActivationWorkOrderId = (
	SELECT MAX(FiberServiceWorkOrderId)
	FROM FiberServiceWorkOrders
	WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND CompletionDateUtc IS NOT NULL
)
FROM FiberServices FS
WHERE ActivationWorkOrderId IS NULL
	AND (SELECT COUNT(1) FROM FiberServiceWorkOrders WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND CompletionDateUtc IS NOT NULL) > 1 -- more than 1 activation work order in progress

UPDATE FS
SET ActivationWorkOrderId = (
	SELECT MAX(FiberServiceWorkOrderId)
	FROM FiberServiceWorkOrders
	WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND EndDateUtc IS NULL
)
FROM FiberServices FS
WHERE ActivationWorkOrderId IS NULL
	AND (SELECT COUNT(1) FROM FiberServiceWorkOrders WHERE FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1 AND EndDateUtc IS NULL) > 1 -- more than 1 completed activation work order

COMMIT
