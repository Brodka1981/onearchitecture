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
exec USP_AddOrUpdate_ConfigQueue 'DeliveryFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'DeliveryAsync', 1, 0, 20

-- MapperWebApiWorkflow
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateRenovation', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificatesSingle'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit