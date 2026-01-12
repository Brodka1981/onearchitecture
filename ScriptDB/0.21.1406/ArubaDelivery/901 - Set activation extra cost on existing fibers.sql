USE ArubaDelivery
GO

BEGIN TRANSACTION 

DECLARE @fibraBaseActivationCostTypeId INT = (SELECT FiberServiceExtraCostTypeId FROM FiberServiceExtraCostTypes WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA')
DECLARE @fibraExtraActivationCostTypeId INT = (SELECT FiberServiceExtraCostTypeId FROM FiberServiceExtraCostTypes WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT')

INSERT INTO FiberServiceAppliedExtraCosts (FiberServiceId, FiberServiceExtraCostTypeId, AppliedDuration)
SELECT 
	FS.ServiceId, 
	@fibraBaseActivationCostTypeId, 
	CASE 
		WHEN S.ActivatedOnUtc IS NULL THEN FS.Duration
		WHEN FS.PendingRenewOrderId IS NOT NULL THEN DATEDIFF(MONTH, S.ActivatedOnUtc, DATEADD(MONTH, FS.Duration, S.ExpiresOnUtc))
		ELSE DATEDIFF(MONTH, S.ActivatedOnUtc, S.ExpiresOnUtc)
	END
FROM FiberServices FS
JOIN [Services] S ON S.ServiceID = FS.ServiceId
JOIN FiberServiceActivationBillingTypes ABT ON ABT.FiberServiceActivationBillingTypeId = FS.ActivationBillingTypeId
LEFT JOIN FiberServiceAppliedExtraCosts AEC ON AEC.FiberServiceId = FS.ServiceId AND AEC.FiberServiceExtraCostTypeId = @fibraBaseActivationCostTypeId
WHERE ABT.Code = 'STD_WA_24M' AND AEC.FiberServiceExtraCostTypeId IS NULL

INSERT INTO FiberServiceAppliedExtraCosts (FiberServiceId, FiberServiceExtraCostTypeId, AppliedDuration)
SELECT 
	FS.ServiceId, 
	@fibraExtraActivationCostTypeId, 
	CASE 
		WHEN S.ActivatedOnUtc IS NULL THEN FS.Duration
		WHEN FS.PendingRenewOrderId IS NOT NULL THEN DATEDIFF(MONTH, S.ActivatedOnUtc, DATEADD(MONTH, FS.Duration, S.ExpiresOnUtc))
		ELSE DATEDIFF(MONTH, S.ActivatedOnUtc, S.ExpiresOnUtc)
	END
FROM FiberServices FS
JOIN [Services] S ON S.ServiceID = FS.ServiceId
JOIN FiberServiceActivationBillingTypes ABT ON ABT.FiberServiceActivationBillingTypeId = FS.ActivationBillingTypeId
LEFT JOIN FiberServiceAppliedExtraCosts AEC ON AEC.FiberServiceId = FS.ServiceId AND AEC.FiberServiceExtraCostTypeId = @fibraExtraActivationCostTypeId
WHERE ABT.Code = 'EXT_WA_24M' AND AEC.FiberServiceExtraCostTypeId IS NULL

COMMIT
