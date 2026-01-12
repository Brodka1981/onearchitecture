USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationRequestedOnUtc')
BEGIN
    EXEC sp_executesql N'
        CREATE TABLE #serviceActivationInfo
        (
            FiberServiceId INT NOT NULL,
            ActivationRequestedOnUtc DATETIME NOT NULL
        )

        INSERT INTO #serviceActivationInfo(FiberServiceId, ActivationRequestedOnUtc)
        SELECT FS.ServiceId, MAX(FSO.RequestDateUtc)
        FROM FiberServices FS
        JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
        JOIN FiberServiceOperations FSO ON FSO.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId
        JOIN FiberServiceEventTypes FSET ON FSET.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
        WHERE FSET.[Name] = ''ActivationRequestSent'' AND FSO.ResponseSuccess = 1
        GROUP BY FS.ServiceId

        UPDATE FS
        SET FS.ActivationRequestedOnUtc = sai.ActivationRequestedOnUtc
        FROM FiberServices FS
        JOIN #serviceActivationInfo sai ON sai.FiberServiceId = FS.ServiceId
        WHERE FS.ActivationRequestedOnUtc IS NULL'
END