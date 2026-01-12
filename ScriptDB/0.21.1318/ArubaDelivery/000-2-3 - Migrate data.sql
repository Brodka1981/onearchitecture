USE [ArubaDelivery]
GO

-- FiberServiceTypes

UPDATE FiberServiceTypes
SET IsStaticIpv4Included = 1
WHERE Code IN ('FIBER_PRO', 'FIBER_MISE_ALL', 'FIBER_FTTC_PRO')


DECLARE @defaultVoiceProfileId INT = (SELECT FiberServiceVoiceProfileId FROM FiberServiceVoiceProfiles WHERE IsDefault = 1)
UPDATE FiberServiceTypes
SET InitialVoiceProfileId = @defaultVoiceProfileId
WHERE InitialVoiceProfileId IS NULL AND Code IN ('FIBER_2022', 'FIBER_2022_WHITEAREA', 'FIBER_2022_ALL', 'FIBER_2022_ALL_WHITEAREA', 'FIBER_MISE_ALL', 'FIBER_PRO', 'FIBER_FTTC', 'FIBER_FTTC_ALL', 'FIBER_FTTC_PRO')


-- FiberServiceExtraCostTypes

UPDATE FiberServiceExtraCostTypes
SET ParentProductCode = 'FIBER_MISE_ALL'
WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT' AND ApplyDuration = 18