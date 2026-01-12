USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnNotCompleted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (104, 'RouterReturnNotCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnAppointed')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (105, 'RouterReturnAppointed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnCompleted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (106, 'RouterReturnCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnPurchased')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (107, 'RouterReturnPurchased')
END