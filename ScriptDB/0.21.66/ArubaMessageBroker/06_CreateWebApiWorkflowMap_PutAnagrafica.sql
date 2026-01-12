set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Customer', 
	'PutAnagrafica', 
	null, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateAnagrafica'

go

commit
go