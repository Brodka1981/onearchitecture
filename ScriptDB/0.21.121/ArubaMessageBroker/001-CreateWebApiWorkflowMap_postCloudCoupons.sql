set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Coupons', 
	'PostCloudCoupons', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WfGenerateAndSendCoupon'

go

commit
go