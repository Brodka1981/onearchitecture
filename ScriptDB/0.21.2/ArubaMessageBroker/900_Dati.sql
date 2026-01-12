set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PutTemplateAndVoucher', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFUpdateVoucherTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostTemplateAndVoucher', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFCreateVoucherTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostGenerateTemplateVoucher', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateTemplateVoucher'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'DeleteTemplate', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFDeleteTemplate'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit