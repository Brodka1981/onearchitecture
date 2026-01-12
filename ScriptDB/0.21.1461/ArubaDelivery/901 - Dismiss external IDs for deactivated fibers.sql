USE ArubaDelivery
GO

UPDATE FS
SET FS.AreExternalIdsDismissed = 1
FROM FiberServices FS
JOIN Services S ON S.ServiceID = FS.ServiceId
JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId =  FS.ConnectivityServiceStatusId
JOIN ServiceStatuses SS ON SS.ServiceStatusID = S.ServiceStatusID
WHERE CSS.[Name] = 'Deactivated' AND SS.[Name] = 'Deactivated'
