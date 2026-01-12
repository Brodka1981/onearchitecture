USE [ArubaDelivery]
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
GO

DECLARE @Count INT
select @Count = COUNT(*)
from SslCertificateRenewLog with(nolock)
WHERE DATEPART(YEAR, StartTime) < 2020

PRINT 'Eliminazione di ' + CAST(@Count AS VARCHAR(100)) + ' records'

DELETE FROM [dbo].[SslCertificateRenewLog]
WHERE DATEPART(YEAR, StartTime) < 2020



