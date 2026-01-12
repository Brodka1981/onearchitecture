SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateServicesHistory')
	DROP PROCEDURE GetSslCertificateServicesHistory
GO

CREATE PROCEDURE GetSslCertificateServicesHistory
	@ServiceID  int,
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
	
	SELECT @TotRec=COUNT(distinct t1.ServiceID)
	  FROM ServicesHistory t1
	  join ServiceStatuses t2 on t1.ServiceStatusID =t2.ServiceStatusID
	  join SslCertificateServicesHistory t3 on t1.ServiceID = t3.ServiceID
	  join SslCertificateServiceStatuses t4 on t3.SslCertificateServiceStatusID =t4.SslCertificateServiceStatusID
	  where (@ServiceID is null or t3.ServiceID = @ServiceID)

	SELECT A.*
		FROM (  
	SELECT t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, t1.ProvisioningTypeID,t1.ActivatedOnUtc, t1.DeactivatedOnUtc, t1.ExpiresOnUtc, t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, t2.Name as ServiceStatus, t3.CSR_ID, t3.CA_Certificate_ID, t3.Certificate_SerialNumber, t3.DomainName, t3.SslCertificateServiceStatusID, t3.GeneratedOnUtc, t3.GeneratingOnUtc, t3.RevokedOnUtc, t3.RevokingOnUtc, t3.SuspendedOnUtc, t3.SuspendingOnUtc, t3.ReactivatedOnUtc, t3.ReactivatingOnUtc,t4.Name as SslCertificateServiceStatus, ROW_NUMBER() OVER ( ORDER BY t1.ServiceID DESC) AS RowNum
	  FROM ServicesHistory t1
	  join ServiceStatuses t2 on t1.ServiceStatusID =t2.ServiceStatusID
	  join SslCertificateServicesHistory t3 on t1.ServiceID = t3.ServiceID
	  join SslCertificateServiceStatuses t4 on t3.SslCertificateServiceStatusID =t4.SslCertificateServiceStatusID
	  where (@ServiceID is null or t3.ServiceID = @ServiceID)
	)A
	 WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))  
END
GO

COMMIT TRAN
GO