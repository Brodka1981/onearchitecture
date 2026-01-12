USE ArubaDelivery

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'EnableStopGo' AND Object_ID = Object_ID(N'FiberServiceTypes'))
BEGIN
	ALTER TABLE FiberServiceTypes ADD EnableStopGo BIT DEFAULT 1 NOT NULL;
END