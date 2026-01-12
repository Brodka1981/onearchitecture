use ArubaDelivery
GO

If not exists(Select Name from SslCertificateServiceStatuses where Name = 'Renewing')
	insert into SslCertificateServiceStatuses (SslCertificateServiceStatusID,Name) Values (17,'Renewing') 

If not exists(Select Name from SslCertificateServiceStatuses where Name = 'Renewed')
	insert into SslCertificateServiceStatuses (SslCertificateServiceStatusID,Name) Values (18,'Renewed') 

If not exists(Select Name from SslCertificateServiceStatuses where Name = 'RenewingError')
	insert into SslCertificateServiceStatuses (SslCertificateServiceStatusID,Name) Values (19,'RenewingError') 
	
If not exists(Select Name from SslCertificateServiceStatuses where Name = 'RenewingErrorBlackList')
	insert into SslCertificateServiceStatuses (SslCertificateServiceStatusID,Name) Values (20,'RenewingErrorBlackList') 