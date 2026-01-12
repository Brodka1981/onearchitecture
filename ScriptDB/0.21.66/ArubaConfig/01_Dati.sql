use ArubaConfig
go

if not exists(select 1 from CacheManager where CacheName = 'Sys_WsAdminCompanyAdministrators') begin
	insert into CacheManager (CacheName, CacheDate)
	values ('Sys_WsAdminCompanyAdministrators', getdate())
end
go
