USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO')
BEGIN
    INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, VoiceIncluded, IsMise, IsStaticIpv4Included, InitialVoiceProfileId, DefaultContractDurationMonths)
    VALUES (14, 'FIBER_2024_PRO', 'Fibra Aruba PRO', 1, 1, 0, 1, 3, 18)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_2024_PRO')
BEGIN
    INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, VoiceIncluded, IsMise, IsStaticIpv4Included, InitialVoiceProfileId, DefaultContractDurationMonths)
    VALUES (15, 'FIBER_FTTC_2024_PRO', 'FTTC Aruba PRO', 1, 1, 0, 1, 3, 18)
END