USE ArubaDelivery
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'VoiceIncluded' AND Object_ID = Object_ID(N'FiberServiceTypes'))
BEGIN
	ALTER TABLE FiberServiceTypes ADD VoiceIncluded BIT DEFAULT 0 NOT NULL;
END
GO

UPDATE FiberServiceTypes SET VoiceIncluded = 1 WHERE Code IN ('FIBER_2022_ALL', 'FIBER_2022_ALL_WHITEAREA', 'FIBER_PRO', 'FIBER_MISE_ALL');