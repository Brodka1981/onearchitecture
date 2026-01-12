USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatActivationStarted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (96, 'CgnatActivationStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatActivationCompleted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (97, 'CgnatActivationCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatActivationFailed')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (98, 'CgnatActivationFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatDeactivationStarted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (99, 'CgnatDeactivationStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatDeactivationCompleted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (100, 'CgnatDeactivationCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatDeactivationFailed')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (101, 'CgnatDeactivationFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatTransitionAborted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (102, 'CgnatTransitionAborted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'CgnatActivationNotStarted')
BEGIN
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
	VALUES (103, 'CgnatActivationNotStarted')
END