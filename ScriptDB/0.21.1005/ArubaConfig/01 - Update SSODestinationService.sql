USE ArubaConfig

set XACT_ABORT on

DECLARE @HttpMethod varchar(255) = 'POST'
DECLARE @DestinationUrl varchar(255) = 'https://managehosting.aruba.it/areaclienti/check.asp'
DECLARE @ARUBA varchar(50) = 'Aruba'
DECLARE @ServiceName varchar(255) = 'hosting-ca'

exec AddOrUpdate_SSODestinationServices @ServiceName, 1, @ARUBA, null, null, @HttpMethod, @DestinationUrl, null, null, null
go
