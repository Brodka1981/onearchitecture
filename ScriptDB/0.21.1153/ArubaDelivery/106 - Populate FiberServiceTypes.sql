USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, IsMise)
	VALUES (10, 'FIBER_FTTC', 'FTTC Aruba', 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_ALL')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, IsMise)
	VALUES (11, 'FIBER_FTTC_ALL', 'FTTC Aruba All-in', 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_PRO')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, IsMise)
	VALUES (12, 'FIBER_FTTC_PRO', 'FTTC Aruba PRO', 0, 0)
END
