USE [ArubaDelivery]
GO


-- FiberServiceProcessingLocks

IF NOT EXISTS (SELECT 1 FROM FiberServiceProcessingLocks WHERE LockId = 'PARENTAL_CONTROL_PROVISIONING')
BEGIN
    INSERT INTO FiberServiceProcessingLocks(LockId, ProcessingId)
    VALUES ('PARENTAL_CONTROL_PROVISIONING', 0)
END