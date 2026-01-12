USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'ecommerce-core', 1, 'ARUBA', null, null, 'POST', N'https://ecommerce.aruba.it/sso?loginRedirectUri=%loginRedirectUri%&relativeLoginRedirectUri=%relativeLoginRedirectUri%', null, null, null

exec AddOrUpdate_SSODestinationServices 'ecommerce-core-fallback', 1, 'ARUBA', null, null, 'GET', N'https://ecommerce.aruba.it/shop/%shopName%?referrer=%referrer%&lang=%lang%', null, null, null

go

commit
