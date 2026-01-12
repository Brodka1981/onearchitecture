USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'cloudDetails', 1, 'Aruba', NULL, NULL, 'GET', 'https://admin.dc1.computing.cloud.it', null, null, null
go

exec AddOrUpdate_SSODestinationServices 'token', 1, 'Aruba', NULL, NULL, 'POST', 'http://', null, null, null
go

commit