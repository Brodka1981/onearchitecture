set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'CompanySettings', 
	'PutCloudCompanySettings', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFCompaniesCloud.WFUpdateCompanySettings'

go

commit
go