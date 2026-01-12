USE ArubaConfig

set XACT_ABORT on
begin tran
go

DECLARE @HttpMethod varchar(255) = 'POST'
DECLARE @DestinationUrl varchar(255) = 'https://pagamenti.aruba.it/Home/Default.aspx'
DECLARE @ARUBA varchar(50) = 'Aruba'
DECLARE @ServiceName varchar(255)

SET @ServiceName = 'pay_order_sso_crypt'
exec AddOrUpdate_SSODestinationServices @ServiceName, 1, @ARUBA, 2, @ARUBA, @HttpMethod, @DestinationUrl, null, null, null

SET @ServiceName = 'pay_order'
exec AddOrUpdate_SSODestinationServices @ServiceName, 1, @ARUBA, 2, @ARUBA, @HttpMethod, @DestinationUrl, null, null, null

go



COMMIT 