USE [ArubaConfig]
GO

begin tran
go

if not exists(select 1 from CacheManager where CacheName = 'GetCountries') begin
	insert into CacheManager (CacheName, CompanyCode, BrandCode, CacheDate)
	values ('GetCountries', 'ARUBA', null, getdate())
end
else begin
	update CacheManager set 
		CacheDate = getdate()
	where CacheName = 'GetCountries'
end
go

commit
go
