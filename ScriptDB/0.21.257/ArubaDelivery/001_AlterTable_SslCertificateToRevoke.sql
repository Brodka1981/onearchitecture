use [ArubaDelivery]
GO

if not exists(select 1 from sys.columns where object_id = object_id('SslCertificateToRevoke') and name='SkipEmailNotification')
BEGIN 

	ALTER TABLE SslCertificateToRevoke ADD SkipEmailNotification int NOT NULL default 0  
END
GO