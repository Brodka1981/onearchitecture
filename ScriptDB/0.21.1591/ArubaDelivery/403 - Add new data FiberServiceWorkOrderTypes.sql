USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'CgnatActivation')
BEGIN
	INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
	VALUES (19, 'CgnatActivation')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'CgnatDeactivation')
BEGIN
	INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
	VALUES (20, 'CgnatDeactivation')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'CgnatBatchActivation')
BEGIN
	INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
	VALUES (21, 'CgnatBatchActivation')
END