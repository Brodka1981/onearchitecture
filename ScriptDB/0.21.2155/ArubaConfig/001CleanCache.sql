use ArubaConfig

update CacheManager set
	CacheDate = getdate()
where CacheName = 'GetCountries'