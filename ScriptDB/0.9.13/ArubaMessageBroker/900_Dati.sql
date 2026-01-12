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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Voucher', 'PostVoucherCampaign', 1, 'Aruba.Workflow.ArubaWF.Voucher', 'Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFCreateVoucherCampaign'



-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit