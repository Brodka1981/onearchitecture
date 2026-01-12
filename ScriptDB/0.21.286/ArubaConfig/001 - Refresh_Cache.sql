USE ArubaConfig

update dbo.CacheManager set CacheDate=GETDATE() where CacheName='Sys_RolesAndOperations'