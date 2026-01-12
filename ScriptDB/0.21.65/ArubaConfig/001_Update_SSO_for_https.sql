USE ArubaConfig  

	UPDATE SSODestinationServices
	SET
		DestinationUrl = 'https://cart.cloud.it/Sso/Request'
	WHERE
		ServiceName = 'cloudRecharge'
		
	UPDATE SSODestinationServices
	SET
		DestinationUrl = 'https://cart.cloud.it/SSO/Request?areaName=OneCart.Cloud&workflowName=CloudChargeCredit&authToken=%SsoToken%'
	WHERE
		ServiceName = 'cart.cloud'
	
	UPDATE SSODestinationServices
	SET
		DestinationUrl = 'https://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=%orderId%&tipopagamento=%paymentType%'
	WHERE
		ServiceName = 'pay_multiorder'
		
	UPDATE SSODestinationServices
	SET
		DestinationUrl = 'https://pagamenti.aruba.it/riepilogoordine.aspx?idordine=%orderId%'
	WHERE
		ServiceName = 'pay_order_paypal'
		
	UPDATE SSODestinationServices
	SET
		DestinationUrl = 'https://pagamenti.aruba.it/Home/Default.aspx'
	WHERE
		ServiceName = 'payments'
