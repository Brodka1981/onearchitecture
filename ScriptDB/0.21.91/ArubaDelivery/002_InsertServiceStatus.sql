USE [ArubaDelivery]
GO
 

if not exists(select [SslCertificateServiceStatusID] from [SslCertificateServiceStatuses] where [SslCertificateServiceStatusID] = 13)
  BEGIN
	  insert into [dbo].[SslCertificateServiceStatuses]([SslCertificateServiceStatusID],[Name])
	  values (13,'ToBeRevoke')
  END
