USE ArubaDelivery
GO

UPDATE FS
SET FS.IsDeactivationPending = 1
FROM FiberServices FS
JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId =  FS.ConnectivityServiceStatusId
WHERE FS.MigratedOutOnUtc IS NOT NULL AND CSS.[Name] <> 'Deactivated'
