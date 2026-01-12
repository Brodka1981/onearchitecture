USE [ArubaConfig]
GO

UPDATE [dbo].[CacheManager]
   SET [CacheDate] = GetDate()
 WHERE CacheName like 'GetCatalog'
GO
