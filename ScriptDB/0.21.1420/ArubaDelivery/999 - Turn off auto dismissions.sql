USE [ArubaDelivery]
GO


DECLARE @login VARCHAR(50) = '3593124@aruba.it'

UPDATE FS
SET IsAutoSuspensionEnabled = 0,
	IsAutoDeactivationEnabled = 0
FROM FiberServices FS
JOIN [Services] S ON S.ServiceID = FS.ServiceId
WHERE S.[Login] = @login