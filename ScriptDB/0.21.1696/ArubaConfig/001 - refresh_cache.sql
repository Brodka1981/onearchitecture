USE ArubaConfig

UPDATE CacheManager
SET CacheDate = GETDATE()
WHERE CacheName IN ('GetCatalog')