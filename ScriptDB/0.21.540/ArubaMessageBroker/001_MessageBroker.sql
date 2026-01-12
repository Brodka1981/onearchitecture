set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'UserServiceNote', 
	'CreateUserServiceNote', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFCreateUserServiceNote'

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'UserServiceNote', 
	'UpdateUserServiceNote', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateUserServiceNote'

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'UserServiceNote', 
	'DeleteUserServiceNote', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFCustomer.WFDeleteUserServiceNote'

go
commit