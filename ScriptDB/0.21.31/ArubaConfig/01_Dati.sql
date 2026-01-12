use ArubaConfig
go

if not exists(select 1 from CacheManager where CacheName = 'Sys_RolesAndOperations') begin
	insert into CacheManager (CacheName, CacheDate)
	values ('Sys_RolesAndOperations', getdate())
end
go

if not exists(select 1 from CacheManager where CacheName = 'Sys_MessageBrokerProducerConfigs') begin
	insert into CacheManager (CacheName, CacheDate)
	values ('Sys_MessageBrokerProducerConfigs', getdate())
end
go
