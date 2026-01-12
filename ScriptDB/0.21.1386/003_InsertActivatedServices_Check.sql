USE ArubaDelivery
GO

SELECT COUNT(*)
	FROM FiberServices fs
	JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId = fs.ServiceId AND fswo.FiberServiceWorkOrderStatusId = 9
	LEFT JOIN FiberServiceMetrics2 fsm ON fsm.ServiceId=fs.ServiceId
	WHERE fsm.ServiceId IS NULL
