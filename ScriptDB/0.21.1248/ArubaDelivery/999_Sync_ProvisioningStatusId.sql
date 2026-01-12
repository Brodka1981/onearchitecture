USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @ServiceStatus_Activating INT = 1;
DECLARE @ServiceStatus_Active INT = 2;
DECLARE @ServiceStatus_Deactivating INT = 5;
DECLARE @ServiceStatus_Deactivated INT = 6;
DECLARE @ServiceStatus_ToBeActivated INT = 8;
DECLARE @ServiceStatus_ToBeDeactivated INT = 22;
DECLARE @ServiceStatus_WaitingNpDocuments INT = 23;
DECLARE @ServiceStatus_ActivationNotStarted INT = 24;

DECLARE @ProvisioningStatus_ActivationSuccess INT = 2;
DECLARE @ProvisioningStatus_DeactivationSuccess INT = 9;
DECLARE @ProvisioningStatus_Manual INT = 99;

BEGIN TRANSACTION

-- RequestedFrom should be CA (2) when not a Fiber migration and voice included in offer and voice is a new activation
-- For reference see OPSaveOrderConnectivityFiber.cs:310
--		if (!isMigration && fiberServiceType.IsVoiceIncluded && activationInfo.VoiceActivationType == FiberServiceVoiceActivationType.NewActivation)
UPDATE fsv
	SET RequestedFrom = 2 -- CA
    FROM FiberServices fs
	JOIN FiberServiceTypes fst ON fst.Id=fs.FiberServiceType
	JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId=fs.FiberServiceActivationTypeId
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsv.RequestedFrom = 1 -- Originally from Cart
		AND fsat.IsMigration = 0 -- Not a Fiber migration
		AND fst.VoiceIncluded = 1 -- Voice included in offer
		AND fsv.FiberServiceVoiceActivationTypeId = 1 -- New voice activation

-- -- RequestedFrom Cart (1) for legacy voice included in offer with fiber migation -> Keep NULL
-- UPDATE fsv
-- 	SET FiberServiceVoiceProvisioningStatusId = NULL
--     FROM FiberServices fs
-- 	JOIN FiberServiceTypes fst ON fst.Id=fs.FiberServiceType
-- 	JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId=fs.FiberServiceActivationTypeId
--     JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
--     JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
-- 	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
-- 		AND fsv.RequestedFrom = 1 -- Originally from Cart
-- 		AND fsat.IsMigration = 1 -- Fiber migration
-- 		AND fst.VoiceIncluded = 1 -- Voice included in offer
-- 		AND fsv.FiberServiceVoiceActivationTypeId = 1 -- New voice activation
-- 		AND fsas.ServiceStatusId = @ServiceStatus_ActivationNotStarted

-- Voce da attivare			To be activated/8 -> Manual/99
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Manual
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsas.ServiceStatusId = @ServiceStatus_ToBeActivated

-- In attesa documenti NP	WaitingNpDocuments/23 -> Manual/99
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Manual
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsas.ServiceStatusId = @ServiceStatus_WaitingNpDocuments

-- Voce in attivazione		Activating/1 -> Manual/99
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Manual
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsas.ServiceStatusId = @ServiceStatus_Activating

-- Voce attivata			Active/2 -> ActivationSuccess/2
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_ActivationSuccess
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsas.ServiceStatusId = @ServiceStatus_Active

-- Voce in dismissione		Deactivating/5 or ToBeDeactivated/22 -> Manual/99
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Manual
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsas.ServiceStatusId IN (@ServiceStatus_Deactivating, @ServiceStatus_ToBeDeactivated)

-- Voce dismessa			Deactivated/6 -> Manual/99
UPDATE fsv
	SET FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_DeactivationSuccess
    FROM FiberServices fs
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND fsas.ServiceStatusId = @ServiceStatus_Deactivated

-- Check
SELECT fs.ServiceId, fsas.FiberServiceAdditionalServiceId,
		fsas.ServiceStatusId, fsas.ActivatedOnUtc, fsas.DeactivatedOnUtc, fsas.DeactivationScheduledOnUtc, fsas.PendingWorkOrderId,
		fsv.RequestedFrom, fsv.MessageNetUserId, fsv.MessageNetUri,
		fst.Code, fst.VoiceIncluded
    FROM FiberServices fs
	JOIN FiberServiceTypes fst ON fst.Id=fs.FiberServiceType
	JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId=fs.FiberServiceActivationTypeId
    JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
    JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE fsv.FiberServiceVoiceProvisioningStatusId IS NULL -- Old voices
		AND NOT (fsas.ServiceStatusId=24 AND fsv.RequestedFrom=2) -- VoiceIncluded activation not requested, correct = NULL
		AND NOT (fsas.ServiceStatusId IN (25)) -- UserCreation, unsync state from develop

COMMIT TRANSACTION
