USE [ArubaDelivery]
GO
If object_id('[dbo].[GetSslCertificateInstallErrors]') is not null drop procedure [dbo].[GetSslCertificateInstallErrors]
GO
CREATE PROCEDURE GetSslCertificateInstallErrors(
	  @DateFrom datetime = null
	, @DateTo datetime = null
	, @Domain varchar(255) = null
) AS
--declare @DateFrom datetime = '20191001', @DateTo datetime = null, @Domain varchar(255) = null -- www.idrive.srl

if @Domain = '' select @Domain = null

select s.ServiceID
	, DomainInstall = s.DomainName
	, s.SslCertificateInstallServiceStatusID
	, s.SslCertificateInstallServiceHostingTypeID
	, HostingType = ht.Name
	, s.ProvisioningOnUtc
	, h.ParentServiceID
	, DomainName = ss.DomainName
	, ss.Certificate_SerialNumber
FROM ( -- get only last installation for domain
	select DomainName, ServiceID = Max(ServiceID)
	from SslCertificateInstallServices
	group by DomainName
) l 
join SslCertificateInstallServices s on l.DomainName = s.DomainName and l.ServiceID = s.ServiceID
join SslCertificateInstallServicesHostingType ht on ht.SslCertificateInstallServicesHostingTypeID = s.SslCertificateInstallServiceHostingTypeID
join [Services] h on h.ServiceId = s.ServiceID
join SslCertificateServices ss on ss.ServiceID = h.ParentServiceID
where s.SslCertificateInstallServiceStatusID = 5
	and (@Domain is null or s.DomainName = @Domain)
	and (@DateFrom  is null or s.ProvisioningOnUtc >= @DateFrom)
	and (@DateTo  is null or s.ProvisioningOnUtc <= @DateTo)
order by s.DomainName
GO
