USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('[dbo].[GetSslCertificateServices]') IS NOT NULL
BEGIN
	DROP PROC [dbo].[GetSslCertificateServices]
END

GO
CREATE PROCEDURE [dbo].[GetSslCertificateServices] (@DomainName VARCHAR(512), @ServiceID  int) AS
BEGIN
SELECT
    t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, 
    t1.ProvisioningTypeID, t1.ActivatedOnUtc, t1.DeactivatedOnUtc, t1.ExpiresOnUtc,   
    t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, 
    -- <SWHD-1526> Display last error for errors only
    --t1.ServiceDeliveryMessage, 
    ServiceDeliveryMessage = case when t2.Name like '%Error' and t1.ServiceDeliveryMessage is null
        then (select top 1 ServiceDeliveryMessage from ServicesHistory where ServiceID = t3.ServiceID order by HistoryOnUtc desc) -- get last error message
        else t1.ServiceDeliveryMessage end,
    -- </SWHD-1526>
    t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, 
    t2.Name as ServiceStatus, t3.CSR_ID, t3.CA_Certificate_ID, t3.Certificate_SerialNumber, t3.DomainName, 
    t3.SslCertificateServiceStatusID, t3.GeneratedOnUtc, t3.GeneratingOnUtc, t3.RevokedOnUtc, 
    t3.RevokingOnUtc, t3.SuspendedOnUtc, t3.SuspendingOnUtc, t3.ReactivatedOnUtc, t3.ReactivatingOnUtc,t4.Name as SslCertificateServiceStatus,
    t3.Name, t3.Surname, t3.CodiceFiscale, t3.PartitaIva, t3.Email, t3.NotRenew,
	cmp.Name as CompanyName, 
	CertType.SslCertificateTypeID as CertificateTypeID,
	CertType.SslCertificateTypeShortname as CertificateTypeShortName
FROM Services t1
join ServiceStatuses t2 on t1.ServiceStatusID = t2.ServiceStatusID
join SslCertificateServices t3 on t1.ServiceID = t3.ServiceID
join SslCertificateServiceStatuses t4 on t3.SslCertificateServiceStatusID =t4.SslCertificateServiceStatusID
JOIN Companies cmp on t1.CompanyID = cmp.ID
JOIN SslCertificateTypes CertType ON t3.SslCertificateTypeID = CertType.SslCertificateTypeID
where (@DomainName is null or t3.DomainName = @DomainName)
    and (@ServiceID is null or t3.ServiceID = @ServiceID)

END