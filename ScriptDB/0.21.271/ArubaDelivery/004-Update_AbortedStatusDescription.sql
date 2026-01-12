USE [ArubaDelivery]
GO

UPDATE SslCertificateServiceStatuses SET Name = 'Cancelled' WHERE Name = 'Aborted'

GO


