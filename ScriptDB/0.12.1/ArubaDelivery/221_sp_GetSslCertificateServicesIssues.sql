SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateServicesIssues')
	DROP PROCEDURE dbo.GetSslCertificateServicesIssues
GO

CREATE PROCEDURE [dbo].GetSslCertificateServicesIssues
	@ServiceID Int
AS
BEGIN
  select  t1.ServiceID, t1.ParentServiceID, t1.ProvisioningTypeID, t1.ServiceDeliveryStatusID
	FROM [ArubaDelivery].[dbo].[Services] t1
	join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
   where t1.ServiceID = @ServiceID
union 
  select  t2.ServiceID, t2.ParentServiceID, t2.ProvisioningTypeID, t2.ServiceDeliveryStatusID
    FROM [ArubaDelivery].[dbo].[Services] t2
    join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t4 on t2.ServiceID = t4.ServiceID
   where t2.ParentServiceID = @ServiceID
END
GO

COMMIT TRAN
GO