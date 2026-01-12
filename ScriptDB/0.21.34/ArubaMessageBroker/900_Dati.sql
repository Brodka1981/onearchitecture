set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'CloudFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'CloudAsync', 1, 0, 5

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderCloudRechargeCredit', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSaveOrderCloud'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Cloud', null, null, null, 'CloudFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Cloud', null, null, 1, 'CloudAsync'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'ToggleSmsTresholdLimitAlert', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFToggleSmsTresholdAlert'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'ResetPassword', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFResetPassword'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'PutUserContacts', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFUpdateUserContacts'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'PutCloudTresholdLimitAmount', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFUpdateCloudTresholdLimitAmount'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'CreateFriendCode', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFCreateFriendCode'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerAreaCloud', 'PutSharedFriendCode', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSetSharedFriendCode'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit