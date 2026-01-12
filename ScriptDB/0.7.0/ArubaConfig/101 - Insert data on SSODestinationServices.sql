USE ArubaConfig

set XACT_ABORT on
begin tran
go

-- exec AddOrUpdate_SSODestinationServices 'pay_order_authenticated', 1, 'Aruba', NULL, NULL, 'POST', 'https://pagamenti.aruba.it/Home/Default.aspx', null, null, null

exec AddOrUpdate_SSODestinationServices 'pay_order_creditcard', 1, 'Aruba', NULL, NULL, 'GET', 'http://hosting.aruba.it/Domini/pay.asp?idordine=%orderId%', null, null, null

exec AddOrUpdate_SSODestinationServices 'pay_order_paypal', 1, 'Aruba', NULL, NULL, 'GET', 'http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=%orderId%', null, null, null

exec AddOrUpdate_SSODestinationServices 'cartdedicatedservers', 1, 'Aruba', NULL, NULL, 'POST', 'https://cart.aruba.it/Start/Aruba/DedicatedServer/it/?CategoryCode=%categoryCode%', null, null, null

exec AddOrUpdate_SSODestinationServices 'cartdedicatedserversrenew', 1, 'Aruba', NULL, NULL, 'POST', 'https://cart.aruba.it/Start/Aruba/DedicatedServerRenew/it/', null, null, null

exec AddOrUpdate_SSODestinationServices 'webmail_customerArea', 1, 'Aruba', NULL, NULL, 'GET', 'http://webmail.aruba.it', null, null, null

exec AddOrUpdate_SSODestinationServices 'customerarea_SD', 1, 'Aruba', NULL, NULL, 'GET', 'https://serverdedicati.aruba.it/ToSDRenew.aspx?paramCrypt=%tipoServer%|%login%|%SsoToken%|%idServer%|%idOrdine%|%idOfferta%', null, null, null

-- exec AddOrUpdate_SSODestinationServices 'renew_hosting', 1, 'Aruba', NULL, NULL, 'POST', 'https://managehosting.aruba.it/Rinnovi/CheckRinnovo.asp', null, null, null

exec AddOrUpdate_SSODestinationServices 'payments', 1, 'Aruba', NULL, NULL, 'GET', 'http://pagamenti.aruba.it/Home/Default.aspx', null, null, null

exec AddOrUpdate_SSODestinationServices 'invoices', 1, 'Aruba', NULL, NULL, 'GET', 'http://fatture.aruba.it/', null, null, null

exec AddOrUpdate_SSODestinationServices 'customercare', 1, 'Aruba', NULL, NULL, 'GET', 'http://assistenza.aruba.it/Main/Default.aspx', null, null, null

exec AddOrUpdate_SSODestinationServices 'customercareOld', 1, 'Aruba', NULL, NULL, 'GET', 'http://serverdedicati.aruba.it/assistenza', null, null, null

exec AddOrUpdate_SSODestinationServices 'datacenter_commercial_chat', 1, 'Aruba', NULL, NULL, 'GET', 'http://commerciale.aruba.it/Chat/frmClientPreChat.aspx?config=4', null, null, null

exec AddOrUpdate_SSODestinationServices 'datacenter_commercial_newticket', 1, 'Aruba', NULL, NULL, 'GET', 'http://commerciale.aruba.it/Main/frmNewTicket.aspx', null, null, null

exec AddOrUpdate_SSODestinationServices 'changePassword', 1, 'Aruba', NULL, NULL, 'POST', 'https://gestioneaccessi.aruba.it/User-Detect.ashx', null, null, null

go

commit