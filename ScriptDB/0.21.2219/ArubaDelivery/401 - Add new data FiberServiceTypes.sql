USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_PACPAL')
BEGIN
    INSERT INTO FiberServiceTypes (Id, Code, [Description], EnableStopGo, VoiceIncluded, IsMise, IsStaticIpv4Included, InitialVoiceProfileId, DefaultContractDurationMonths)
    VALUES (16, 'FIBER_PACPAL', 'Fibra Connessione PAC/PAL', 0, 0, 0, 1, 1, 12)
END
