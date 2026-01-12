USE [ArubaConfig]
GO

begin tran
go

if not exists(select 1 from CacheManager where CacheName = 'GetCatalog') begin
	insert into CacheManager (CacheName, CompanyCode, BrandCode, CacheDate)
	values ('GetCatalog', 'ARUBA', null, getdate())
end
else begin
	update CacheManager set 
		CacheDate = getdate()
	where CacheName = 'GetCatalog'
end
go

commit
go
