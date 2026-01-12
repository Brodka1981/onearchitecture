set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Order', 
	'PutOrderItemDetails', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFUpdateCloudOrderItemDetail'

go

commit
go