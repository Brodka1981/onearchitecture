
USE [ArubaDelivery]
GO

if not exists(select * from [dbo].[SslCertificateInstallServicesHostingType] where SslCertificateInstallServicesHostingTypeID = 4)
	insert into [dbo].[SslCertificateInstallServicesHostingType] (SslCertificateInstallServicesHostingTypeID,Name) values (4,'Basekit')