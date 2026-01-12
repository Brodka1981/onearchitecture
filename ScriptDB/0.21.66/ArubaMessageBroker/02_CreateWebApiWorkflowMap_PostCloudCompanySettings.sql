set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'CompanySettings', 
	'PostCloudCompanySettings', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFCompaniesCloud.WFInsertCompanySettings'

go

commit
go