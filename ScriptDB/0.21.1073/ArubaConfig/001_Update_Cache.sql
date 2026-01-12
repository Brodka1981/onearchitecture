BEGIN TRANSACTION
go

USE ArubaConfig
go
   update ArubaConfig.dbo.CacheManager set
	CacheDate = getdate()
where	CacheName = 'Sys_RolesAndOperations'

go

COMMIT TRANSACTION;