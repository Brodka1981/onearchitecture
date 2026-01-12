set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Customer', 
	'PutServiceOwnerData', 
	null, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateServiceOwnerData'

go

commit
go