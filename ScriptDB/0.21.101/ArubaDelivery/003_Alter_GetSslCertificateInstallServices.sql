USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateInstallServices]    Script Date: 13/11/2017 15:05:36 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateInstallServices]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateInstallServices] AS' 
END
GO


ALTER PROCEDURE [dbo].[GetSslCertificateInstallServices]
	@DomainName varchar(512),
	@SslCertificateInstallServiceHostingTypeID int,
	@ServiceID int,
	@ParentServiceID int
AS
BEGIN 
	SELECT	t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, 
			t1.ProvisioningTypeID, t1.ActivatedOnUtc, t1.DeactivatedOnUtc, 
			t1.ExpiresOnUtc,   t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, 
			t1.OrderID, t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, 
			t2.Name as ServiceStatus, 
			t3.ProvisionedOnUtc, t3.ProvisioningOnUtc,  t3.UnprovisionedOnUtc, t3.UnprovisioningOnUtc, 
			t3.SslCertificateInstallServiceHostingTypeID, t3.SslCertificateInstallServiceStatusID, t3.DomainName as DomainName,
			t4.Name as InstallServiceStatus,t5.Name as HostyngType,
			t3.IdDominio,t3.IdDominioTerzoLivello,t3.IdArticolo 
	  FROM 
		  [ArubaDelivery].[dbo].[Services] t1
		  join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
		  join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t3 on t1.ServiceID = t3.ServiceID
		  join [ArubaDelivery].[dbo].[SslCertificateInstallServiceStatuses] t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
		  join [ArubaDelivery].[dbo].[SslCertificateInstallServicesHostingType] t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
	  where  (@DomainName is null or t3.DomainName = @DomainName)
	  and (@SslCertificateInstallServiceHostingTypeID is null or SslCertificateInstallServiceHostingTypeID = @SslCertificateInstallServiceHostingTypeID)
	  and (@ServiceID is null or t3.ServiceID = @ServiceID)
	  and (@ParentServiceID is null or ParentServiceID = @ParentServiceID)
END
GO


