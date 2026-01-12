USE ArubaDelivery
GO
IF(Not EXISTS(SELECT * FROM SslCertificateInstallServicesHostingType WHERE Name = 'ArubaDrive'))
BEGIN
	Insert Into SslCertificateInstallServicesHostingType  VALUES(7, 'ArubaDrive')
END
