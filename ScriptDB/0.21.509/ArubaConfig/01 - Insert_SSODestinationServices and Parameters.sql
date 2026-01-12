USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'connectivityPurchase', 1, 'ARUBA', 2, 'Aruba', 'POST', 'https://cart.aruba.it/Sso/Request?areaName=OneCart.Connectivity&workflowName=Connectivity', null, null, null

exec AddOrUpdate_SSODestinationServices 'connectivityRenew', 1, 'ARUBA', 2, 'Aruba', 'POST', 'https://cart.aruba.it/Sso/Request?areaName=OneCart.Connectivity&workflowName=ConnectivityRenew&renewInfo=%RenewInfo%', null, null, null

exec AddOrUpdate_SSODestinationParameters 'connectivityPurchase', 1, 'ARUBA', 2, 'Aruba', 'AuthenticationInfo', '%authenticationInfo%', null

exec AddOrUpdate_SSODestinationParameters 'connectivityRenew', 1, 'ARUBA', 2, 'Aruba', 'AuthenticationInfo', '%authenticationInfo%', null

exec AddOrUpdate_SSODestinationParameters 'connectivityRenew', 1, 'ARUBA', 2, 'Aruba', 'RenewInfo', '%renewInfo%', null

go

commit