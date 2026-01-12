USE [ArubaDelivery]
GO

DELETE FROM SslCertificateServiceStatuses
      WHERE SslCertificateServiceStatusID = 11
	  AND Name = 'Failed'
GO


