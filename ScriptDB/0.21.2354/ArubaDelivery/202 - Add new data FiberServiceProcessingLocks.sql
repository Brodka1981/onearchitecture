USE [ArubaDelivery]
GO


-- FiberServiceProcessingLocks

IF NOT EXISTS (SELECT 1 FROM FiberServiceProcessingLocks WHERE LockId = 'EINVOICING_PROCESSING')
BEGIN
    INSERT INTO FiberServiceProcessingLocks (LockId, ProcessingId)
    VALUES ('EINVOICING_PROCESSING', 0)
END
