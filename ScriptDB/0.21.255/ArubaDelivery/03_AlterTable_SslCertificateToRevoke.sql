use ArubaDelivery
GO

if not exists(select 1 from sys.columns where object_id = object_id('SslCertificateToRevoke') and name='ErrorMessage')
BEGIN 

	ALTER TABLE SslCertificateToRevoke ADD ErrorMessage varchar(max) NULL   

END
GO