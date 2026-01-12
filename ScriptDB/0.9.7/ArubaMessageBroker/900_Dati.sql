set XACT_ABORT on
begin tran
go

use ArubaMessageBroker
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'VoucherFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'VoucherAsync', 1, 0, 20

-- MapperWebApiWorkflow
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostVoucherGeneration', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateVoucher'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostVoucherBulkGeneration', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateVoucherBulk'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PutVoucher', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFModifyVoucher'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'DeleteVoucher', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFDeleteVoucher'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostVoucherUniqueForLoginRuleGeneration', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateVoucherUniqueForLoginRule'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostVoucherDiscountUsed', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFCreateVoucherDiscountUsed'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'DeleteVoucherDiscountUsed', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFDeleteVoucherDiscountUsed'

-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Voucher', null, null, null, 'VoucherFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Voucher', null, null, 1, 'VoucherAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit