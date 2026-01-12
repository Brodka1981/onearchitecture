USE ArubaDelivery

IF NOT EXISTS (SELECT 1 FROM FiberServiceProcessingLocks WHERE LockId = 'BATCH_RENEW')
	INSERT INTO FiberServiceProcessingLocks (LockId) VALUES ('BATCH_RENEW')

