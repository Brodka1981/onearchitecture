set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Invoice', 
	'SetCustomerAreaInvoiceData', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFInvoice.WFSetCustomerAreaInvoiceData'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SSO', 
	'PostSsoRequest', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFSSO.WFCreateHostingSsoCrypt'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SSO', 
	'PostSsoRequest', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFSSO.WFCreateEsecuritySsoCrypt'

go

commit