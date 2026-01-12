set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'OperatorFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'OperatorAsync', 1, 0, 5

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostCommercialContract', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFInsertCommercialContract'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommercialContract', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFUpdateCommercialContract'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'DeleteCommercialContract', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFDeleteCommercialContract'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostGenerateCommercialContractOrders', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFSaveOrderCommercialContract'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostCancelContractMultiorder', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCancelMultiorderCommercialContracts'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostContractEvasion', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFContractEvasion'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostAssignServiceResources', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFAssignCommercialContractServiceResources'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostContractRenew', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFContractRenew'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerCommercialContract', 'PostContractRenew', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFContractRenew'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerCommercialContract', 'PutCommercialContractAutomaticRenewal', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFSetContractAutoRenew'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommercialContractAttachmentAndNote', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFUpdateCommercialContractAttachmentAndNote'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommercialContractStatus', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFUpdateCommercialContractStatus'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostDuplicateCommercialContract', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFDuplicateCommercialContract'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostImportIntranetOperators', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFImportIntranetOperators'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', null, null, null, 'OperatorFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', null, null, 1, 'OperatorAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit