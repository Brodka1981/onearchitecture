Use ARubaDelivery
GO
	
If Not Exists(Select top 1 * from SslCertificateInstallServicesHostingType where SslCertificateInstallServicesHostingTypeID = 10)
BEGIN
	Insert into  SslCertificateInstallServicesHostingType 
	VALUES (10, 'HostingCDN')
END