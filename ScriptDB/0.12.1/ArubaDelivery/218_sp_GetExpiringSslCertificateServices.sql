SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetExpiringSslCertificateServices')
	DROP PROCEDURE dbo.GetExpiringSslCertificateServices
GO

CREATE PROCEDURE dbo.GetExpiringSslCertificateServices
	@ExpiresToUtc datetime
AS
BEGIN

	select  [Services].CompanyID, services.CustomerID, [Services].ServiceID, SslCertificateServices.DomainName
	from SslCertificateServices inner join [dbo].[Services] 
	on SslCertificateServices.ServiceID = [Services].ServiceID
	where [Services].ServiceStatusID = 2
	and SslCertificateServices.NotRenew = 0
	and [Services].ExpiresOnUtc <= @ExpiresToUtc
	order by [Services].ServiceID desc
END

GO
COMMIT