USE [ArubaDelivery]
GO

-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL')
BEGIN
    INSERT INTO FiberServiceTypes(Id, Code, [Description], EnableStopGo, VoiceIncluded, IsMise, InitialVoiceProfileId, IsStaticIpv4Included)
    VALUES (13, 'FIBER_MISE_XL', 'Fibra Aruba PRO XL', 0, 1, 1, 2, 1)
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 50)
BEGIN
    INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId)
    VALUES (50, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 51)
BEGIN
    INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId)
    VALUES (51, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END


-- FiberServiceExtraCostTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 4)
BEGIN
    INSERT INTO FiberServiceExtraCostTypes(FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration, IsAccountable, ParentProductCode)
    VALUES (4, 'Fibra Aruba PRO MISE XL VAT-only amount paid for 36 months', 'FIBER_EXTRA_MISE_VAT', 36, 0, 'FIBER_MISE_XL')
END