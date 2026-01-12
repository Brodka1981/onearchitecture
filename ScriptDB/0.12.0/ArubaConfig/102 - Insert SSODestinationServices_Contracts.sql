USE ArubaConfig

set XACT_ABORT on
begin tran
go

exec AddOrUpdate_SSODestinationServices 'pay_multiorder', 1, 'Aruba', NULL, NULL, 'GET', 'http://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=%orderId%&tipopagamento=%paymentType%', null, null, null
go

commit