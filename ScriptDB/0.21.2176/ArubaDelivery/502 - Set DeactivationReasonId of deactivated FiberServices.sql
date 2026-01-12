USE [ArubaDelivery]

DECLARE @DeactivationReasonNotAvailable INT = (SELECT FiberServiceDeactivationReasonId FROM FiberServiceDeactivationReasons WHERE [Name] = 'NotAvailable')
DECLARE @DeactivationReasonMigration INT = (SELECT FiberServiceDeactivationReasonId FROM FiberServiceDeactivationReasons WHERE [Name] = 'Migration')
DECLARE @ConnectivityServiceStatusDeactivated INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'Deactivated')


UPDATE FiberServices
SET DeactivationReasonId = @DeactivationReasonMigration
WHERE DeactivationReasonId IS NULL AND ConnectivityServiceStatusId = @ConnectivityServiceStatusDeactivated AND MigratedOutOnUtc IS NOT NULL


UPDATE FiberServices
SET DeactivationReasonId = @DeactivationReasonNotAvailable
WHERE DeactivationReasonId IS NULL AND ConnectivityServiceStatusId = @ConnectivityServiceStatusDeactivated
