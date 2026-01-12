USE [ArubaDelivery]
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
GO

DECLARE @Count INT
select @Count = COUNT(*)
from SslCertificateToRevoke with(nolock)

PRINT 'Aggiornamento di ' + CAST(@Count AS VARCHAR(100)) + ' records'
