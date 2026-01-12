set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SchedaProduct', 
	'InsertSchedaProduct', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFInsertSchedaProduct'
	
exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SchedaProduct', 
	'UpdateSchedaProduct', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFUpdateSchedaProduct'
	
exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SchedaProduct', 
	'DeleteSchedaProduct', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFDeleteSchedaProduct'
	
go

commit
go