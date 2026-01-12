USE [ArubaConfig]
GO

begin tran

if not exists(select * from CacheManager where CacheName = 'GetCountries')
	begin
		INSERT INTO [dbo].[CacheManager]
			   ([CacheName]
			   ,[CompanyCode]
			   ,[BrandCode]
			   ,[CacheDate])
		 VALUES
			   ('GetCountries'
			   ,'ARUBA'
			   ,NULL
			   ,getdate())
end	

update CacheManager set
	CacheDate = getdate()
where CacheName = 'GetCountries'

GO

commit tran