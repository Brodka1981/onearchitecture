UPDATE ArubaConfig.dbo.CacheManager
SET    CacheDate = GETDATE() 
WHERE  CacheName='GetActivePromotions' AND CompanyCode='ARUBA'