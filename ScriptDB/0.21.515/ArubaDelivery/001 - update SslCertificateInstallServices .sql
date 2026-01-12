 USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetAllOffice365Items]    Script Date: 16/10/2015 16:17:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

update SslCertificateInstallServices
  set DomainName = case SslCertificateInstallServiceHostingTypeID when 1 then 'win' else 'lnx' end + SUBSTRING(DomainName, 4, len(DomainName) - 3)
  from SslCertificateInstallServices   ssl1
  join Services s1 on ssl1.ServiceID = s1.ServiceID
  where DomainName like 'www.%' 
  and IdArticolo in (59, 4177)
  and not exists (
	select 1
	from SslCertificateInstallServices ssl2
	join Services s2 on ssl2.ServiceID = s2.ServiceID
	where ssl2.DomainName = case ssl1.SslCertificateInstallServiceHostingTypeID when 1 then 'win' else 'lnx' end + SUBSTRING(ssl1.DomainName, 4, len(ssl1.DomainName) - 3)
	and ssl2.SslCertificateInstallServiceHostingTypeID = ssl1.SslCertificateInstallServiceHostingTypeID
	and s2.ParentServiceID =  s1.ParentServiceID
	and ssl2.IdArticolo =  ssl1.IdArticolo
  )
  GO

   update SslCertificateInstallServices
  set DomainName = case SslCertificateInstallServiceHostingTypeID when 1 then 'win.' else 'lnx.' end + DomainName
  from SslCertificateInstallServices  ssl1
  join Services s1 on ssl1.ServiceID = s1.ServiceID
  where DomainName not like 'lnx.%' 
  and DomainName not like 'win.%' 
  and IdArticolo in (625)  
   and not exists (
	select 1
	from SslCertificateInstallServices ssl2
	 join Services s2 on ssl2.ServiceID = s2.ServiceID
	where ssl2.DomainName = case ssl1.SslCertificateInstallServiceHostingTypeID when 1 then 'win.' else 'lnx.' end + ssl1.DomainName
	and ssl2.SslCertificateInstallServiceHostingTypeID = ssl1.SslCertificateInstallServiceHostingTypeID
	and s2.ParentServiceID =  s1.ParentServiceID
	and ssl2.IdArticolo =  ssl1.IdArticolo
  )
  GO
