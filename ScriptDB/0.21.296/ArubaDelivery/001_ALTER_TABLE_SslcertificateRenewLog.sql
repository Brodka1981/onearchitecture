use ArubaDelivery

GO

IF NOT EXISTS ( SELECT * FROM sys.columns
				WHERE object_id = OBJECT_ID(N'[dbo].[SslcertificateRenewLog]')
				AND name = 'HasError')
BEGIN

alter table SslcertificateRenewLog add HasError bit not null DEFAULT 0

end

IF NOT EXISTS ( SELECT * FROM sys.columns
				WHERE object_id = OBJECT_ID(N'[dbo].[SslcertificateRenewLog]')
				AND name = 'Error')
BEGIN

alter table SslcertificateRenewLog add Error varchar(MAX) null

end



