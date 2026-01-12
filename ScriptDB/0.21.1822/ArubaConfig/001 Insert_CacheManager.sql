use ArubaConfig
IF NOT EXISTS(select * from CacheManager where CacheName = 'GetActivePromotions')
BEGIN
		INSERT into ArubaConfig.dbo.CacheManager 
		values ('GetActivePromotions','ARUBA',null,GETUTCDATE())
END
