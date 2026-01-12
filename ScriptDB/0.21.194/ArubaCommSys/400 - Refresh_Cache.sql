USE ArubaConfig
 
update dbo.CacheManager set CacheDate=GETDATE() where CacheName='GetCatalog'