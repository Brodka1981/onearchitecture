USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateServices]    Script Date: 10/01/2018 16:11:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID ( 'GetSslCertificateServices', 'P' ) IS NOT NULL   
    DROP PROCEDURE [dbo].[GetSslCertificateServices];  
GO  

CREATE PROCEDURE GetSslCertificateServices
	@DomainName VARCHAR(512),
	@ServiceID  int
AS
BEGIN
	SELECT 
		t1.ServiceID,  t1.ParentServiceID, t1.CompanyID, t1.CustomerID, 
		t1.ProvisioningTypeID,t1.ActivatedOnUtc, t1.DeactivatedOnUtc, t1.ExpiresOnUtc,   
		t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, 
		t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, 
		t2.Name as ServiceStatus, t3.CSR_ID, t3.CA_Certificate_ID, t3.Certificate_SerialNumber, t3.DomainName, 
		t3.SslCertificateServiceStatusID, t3.GeneratedOnUtc, t3.GeneratingOnUtc, t3.RevokedOnUtc, 
		t3.RevokingOnUtc, t3.SuspendedOnUtc, t3.SuspendingOnUtc, t3.ReactivatedOnUtc, t3.ReactivatingOnUtc,t4.Name as SslCertificateServiceStatus,
		t3.Name,t3.Surname,t3.CodiceFiscale,t3.PartitaIva,t3.Email
	  FROM Services t1
	  join ServiceStatuses t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join SslCertificateServices t3 on t1.ServiceID = t3.ServiceID
	  join SslCertificateServiceStatuses t4 on t3.[SslCertificateServiceStatusID]=t4.[SslCertificateServiceStatusID]
	  where (@DomainName is null or t3.DomainName = @DomainName)
	  and (@ServiceID is null or t3.ServiceID = @ServiceID)
END

GO


