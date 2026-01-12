set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Authentication', 
	'PostChangePassword', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFChangePassword'

go
commit