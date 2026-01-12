set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'CloudComputing', 
	'SetBloccoFatturazione', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFSetBloccoFatturazione'

go

commit
go