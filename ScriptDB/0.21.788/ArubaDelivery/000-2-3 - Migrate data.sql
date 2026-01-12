USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceActivationAppointmentStatusId' AND is_nullable = 1)
BEGIN
    EXEC sp_executesql N'
    DECLARE @deliveryNotConfirmed INT = (SELECT FiberServiceActivationAppointmentStatusId FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = ''DeliveryNotConfirmed'')
    DECLARE @deliveryConfirmed INT = (SELECT FiberServiceActivationAppointmentStatusId FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = ''DeliveryConfirmed'')

    UPDATE FiberServices 
    SET FiberServiceActivationAppointmentStatusId = CASE
        WHEN IsActivationAppointmentDateConfirmed = 0 THEN @deliveryNotConfirmed
        WHEN IsActivationAppointmentDateConfirmed = 1 THEN @deliveryConfirmed
    END'
END


-- FiberServiceMigrations

UPDATE FiberServiceMigrations
SET IsProvisioningLockSet = 0
WHERE IsProvisioningLockSet IS NULL

UPDATE FiberServiceMigrations
SET ProvisioningLockId = 0
WHERE ProvisioningLockId IS NULL


-- FiberServiceActivationTypes

DELETE FROM FiberServiceActivationTypes WHERE [Name] = 'Unknown'

UPDATE FiberServiceActivationTypes SET [Name] = 'NewActivation' WHERE [Name] = 'ActivateNew'
UPDATE FiberServiceActivationTypes SET [Name] = 'NonMigrableActivation' WHERE [Name] = 'ActivateAnother'

UPDATE FiberServiceActivationTypes SET IsNewDelivery = 1, IsMigration = 0 WHERE [Name] = 'NewActivation'
UPDATE FiberServiceActivationTypes SET IsNewDelivery = 1, IsMigration = 0 WHERE [Name] = 'NonMigrableActivation'
UPDATE FiberServiceActivationTypes SET IsNewDelivery = 0, IsMigration = 1 WHERE [Name] = 'Migration'


-- FiberServiceEventTypes

UPDATE FiberServiceEventTypes SET IsExternalSource = 0 WHERE IsExternalSource IS NULL
UPDATE FiberServiceEventTypes SET IsExternalSource = 1 WHERE Source IN ('OF', 'WHS', 'O2O')

