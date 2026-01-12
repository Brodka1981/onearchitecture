USE [ArubaConfig]

set XACT_ABORT on
begin tran
go
/*
exec AddOrUpdate_SSODestinationParameters 'pay_order_authenticated', 1, 'Aruba', NULL, NULL, 'UserLogin', '%username%'

exec AddOrUpdate_SSODestinationParameters 'pay_order_authenticated', 1, 'Aruba', NULL, NULL, 'UserPwd', '%password%'

exec AddOrUpdate_SSODestinationParameters 'pay_order_authenticated', 1, 'Aruba', NULL, NULL, 'IDOrdine', '%orderId%'

exec AddOrUpdate_SSODestinationParameters 'pay_order_authenticated', 1, 'Aruba', NULL, NULL, 'TipoPagamento', '%paymentType%'
*/

exec AddOrUpdate_SSODestinationParameters 'cartdedicatedserversrenew', 1, 'Aruba', NULL, NULL, 'RenewInfo', '%renewInfo%'

exec AddOrUpdate_SSODestinationParameters 'cartdedicatedserversrenew', 1, 'Aruba', NULL, NULL, 'AuthenticationInfo', '%authenticationInfo%'

exec AddOrUpdate_SSODestinationParameters 'cartdedicatedservers', 1, 'Aruba', NULL, NULL, 'AuthenticationInfo', '%authenticationInfo%'

/*
exec AddOrUpdate_SSODestinationParameters 'customerarea_SD', 1, 'Aruba', NULL, NULL, 'Origine', 'LeftFormLogin'

exec AddOrUpdate_SSODestinationParameters 'customerarea_SD', 1, 'Aruba', NULL, NULL, 'Textbox1', '%username%'

exec AddOrUpdate_SSODestinationParameters 'customerarea_SD', 1, 'Aruba', NULL, NULL, 'Textbox2', '%password%'



exec AddOrUpdate_SSODestinationParameters 'renew_hosting', 1, 'Aruba', NULL, NULL, 'Lang', 'IT'

exec AddOrUpdate_SSODestinationParameters 'renew_hosting', 1, 'Aruba', NULL, NULL, 'RedirectTo', '%redirectTo%'

exec AddOrUpdate_SSODestinationParameters 'renew_hosting', 1, 'Aruba', NULL, NULL, 'Login', '%username%'

exec AddOrUpdate_SSODestinationParameters 'renew_hosting', 1, 'Aruba', NULL, NULL, 'Password', '%password%'


exec AddOrUpdate_SSODestinationParameters 'payments', 1, 'Aruba', NULL, NULL, 'UserLogin', '%username%'

exec AddOrUpdate_SSODestinationParameters 'payments', 1, 'Aruba', NULL, NULL, 'UserPwd', '%password%'


exec AddOrUpdate_SSODestinationParameters 'customercare', 1, 'Aruba', NULL, NULL, 'ctl00$CustomerLogin1$user_name', '%username%'

exec AddOrUpdate_SSODestinationParameters 'customercare', 1, 'Aruba', NULL, NULL, 'ctl00$CustomerLogin1$user_paswd', '%password%'
*/

exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'RedirectUrl', '%RedirectUrl%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'Company', '%Company%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'Token', '%Token%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'Username', '%Username%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'IsUserChoice', '%IsUserChoice%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'UserAction', '%UserAction%'
exec AddOrUpdate_SSODestinationParameters 'changePassword', 1, 'Aruba', NULL, NULL, 'Language', '%Language%'
go

commit