USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'office365Purchase', 1, 'ARUBA', 2, 'Aruba', 'POST', 'https://cart.aruba.it/SSO/Request?areaName=OneCart.Office365&workflowName=Office365&authToken=%SsoToken%', null, null, null

exec AddOrUpdate_SSODestinationServices 'office365Renew', 1, 'ARUBA', 2, 'Aruba', 'POST', 'https://cart.aruba.it/SSO/Request?areaName=OneCart.Office365&workflowName=Office365Renew&authToken=%SsoToken%&renewInfo=%RenewInfo%', null, null, null

exec AddOrUpdate_SSODestinationServices 'pay_order_sso_crypt', 1, 'ARUBA', 2, 'Aruba', 'GET', 'https://pagamenti.aruba.it/Home/Default.aspx?enc=1&Lang=IT&Crypt=%Crypt%', null, null, null

go

commit