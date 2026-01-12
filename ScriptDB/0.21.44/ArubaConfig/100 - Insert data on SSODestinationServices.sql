USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'tokenfromsms', 1, 'ARUBA', NULL, NULL, 'POST', 'http://', null, null, null

go

commit