set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Customer', 
	'PutServiceBillingData', 
	null, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateServiceBillingData'

go

commit
go