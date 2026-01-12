USE ArubaDelivery

IF EXISTS (SELECT * FROM sys.columns WHERE Name = N'EnableStopGo' AND Object_ID = Object_ID(N'FiberServiceTypes'))
BEGIN
	UPDATE FiberServiceTypes SET EnableStopGo = 0 WHERE Code = 'FIBER_MISE_ALL' OR Code = 'FIBER_PRO';
END