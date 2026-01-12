USE [ArubaDelivery]
GO

-- FiberServices

DECLARE @ConnectivityServiceStatusId INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'Deactivated')
DECLARE @FiberServiceWorkOrderTypeId INT = (SELECT FiberServiceWorkOrderTypeId FROM FiberServiceWorkOrderTypes WHERE [Name] = 'Deactivation')

UPDATE FS
SET FS.DeactivationRequestedOnUtc = SubQ.StartDateUtc
FROM FiberServices FS
JOIN (SELECT FS.ServiceId, CAST(MIN(FSWO.StartDateUtc) AS DATE) AS StartDateUtc
      FROM FiberServices FS
      JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
      WHERE FS.ConnectivityServiceStatusId = @ConnectivityServiceStatusId AND FSWO.FiberServiceWorkOrderTypeId = @FiberServiceWorkOrderTypeId
      GROUP BY FS.ServiceId) AS SubQ ON SubQ.ServiceId = FS.ServiceId
WHERE FS.DeactivationRequestedOnUtc IS NULL AND FS.ConnectivityServiceStatusId = @ConnectivityServiceStatusId