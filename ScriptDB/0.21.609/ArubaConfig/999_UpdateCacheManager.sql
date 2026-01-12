USE [ArubaConfig]
GO

	update CacheManager set 
		CacheDate = getdate()
	where CacheName = 'GetCatalog'

go
