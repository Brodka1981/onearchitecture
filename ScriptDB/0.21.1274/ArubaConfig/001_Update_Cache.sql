BEGIN TRANSACTION
go

USE ArubaConfig
go
   update ArubaConfig.dbo.CacheManager set
	CacheDate = getdate()
where	CacheName = 'GetCatalog'

go

COMMIT TRANSACTION;