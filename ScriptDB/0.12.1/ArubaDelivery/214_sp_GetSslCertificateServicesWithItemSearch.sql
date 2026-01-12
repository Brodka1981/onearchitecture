SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateServicesWithItemSearch')
	DROP PROCEDURE dbo.[GetSslCertificateServicesWithItemSearch]
GO

CREATE PROCEDURE [dbo].[GetSslCertificateServicesWithItemSearch]
	@CompanyID Int,
	@DomainName VARCHAR(512),	
	@GeneratingUtcMin DateTime,
	@GeneratingUtcMax DateTime,
	@GeneratedUtcMin DateTime,
	@GeneratedUtcMax DateTime,
	@DisableUtcMin DateTime,
	@DisableUtcMax DateTime,
	@GeneratingBy varchar(128),
	@SslCertificateServiceStatusID int,
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT @TotRec=COUNT(distinct t1.ServiceID)
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  where CompanyID = @CompanyID 
	  AND (@DomainName is null or t3.DomainName=@DomainName)
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  And (@GeneratedUtcMin is null or t3.GeneratedOnUtc>=@GeneratedUtcMin)
	  And (@GeneratedUtcMax is null or t3.GeneratedOnUtc<=@GeneratedUtcMax)
	  And (@DisableUtcMin is null or t1.DeactivatedOnUtc>=@DisableUtcMin)
	  And (@DisableUtcMax is null or t1.DeactivatedOnUtc<=@DisableUtcMax)
	  AND (@GeneratingBy is null or t3.GeneratingBy=@GeneratingBy)
	  AND (@SslCertificateServiceStatusID is null or t3.SslCertificateServiceStatusID=@SslCertificateServiceStatusID)
	  
	  SELECT A.*
		FROM (
	  SELECT t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, t1.ProvisioningTypeID,t1.ActivatedOnUtc, t1.DeactivatedOnUtc,   t1.ExpiresOnUtc,   t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, t3.CSR_ID,t3.DomainName,t3.SslCertificateServiceStatusID,t3.GeneratedOnUtc,t3.GeneratingOnUtc,t3.GeneratingBy, t3.RevokingBy, t3.RevokingOnUtc, t3.RevokedOnUtc, t3.SuspendingBy, t3.SuspendingOnUtc, t3.SuspendedOnUtc, t3.ReactivatingBy, t3.ReactivatingOnUtc, t3.ReactivatedOnUtc, 
	  ROW_NUMBER() OVER ( ORDER BY t1.ServiceID DESC) AS RowNum
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  where   CompanyID = @CompanyID 	
	  AND (@DomainName is null or t3.DomainName=@DomainName)
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  And (@GeneratedUtcMin is null or t3.GeneratedOnUtc>=@GeneratedUtcMin)
	  And (@GeneratedUtcMax is null or t3.GeneratedOnUtc<=@GeneratedUtcMax)
	  And (@DisableUtcMin is null or t1.DeactivatedOnUtc>=@DisableUtcMin)
	  And (@DisableUtcMax is null or t1.DeactivatedOnUtc<=@DisableUtcMax)
	  AND (@GeneratingBy is null or t3.GeneratingBy=@GeneratingBy)
	  AND (@SslCertificateServiceStatusID is null or t3.SslCertificateServiceStatusID=@SslCertificateServiceStatusID)
	  )A
	 WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))	
END
GO


COMMIT TRAN
GO