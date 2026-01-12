USE [ArubaConfig]
GO


UPDATE CacheManager
SET CacheDate = GETDATE()
WHERE CacheName IN ('GetCatalog')
