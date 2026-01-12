SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaConfig
GO

UPDATE [CacheManager]
SET CacheDate = GETDATE()
WHERE CacheName = 'Sys_RolesAndOperations'

COMMIT