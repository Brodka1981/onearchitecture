set XACT_ABORT on
begin tran
go

use ArubaMessageBroker
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- MapperWebApiWorkflow
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PutVoucherCampaign', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFUpdateVoucherCampaign'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit