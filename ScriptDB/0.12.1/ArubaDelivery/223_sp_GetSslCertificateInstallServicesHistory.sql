SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateInstallServicesHistory')
	DROP PROCEDURE GetSslCertificateInstallServicesHistory
GO

CREATE PROCEDURE GetSslCertificateInstallServicesHistory
	@ParentServiceID int,
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN 
	SET NOCOUNT ON;
	
	SELECT @TotRec = COUNT(*) 
	FROM (SELECT distinct t1.ServiceID,
		t1.ParentServiceID,
		t1.CompanyID, 
		t1.CustomerID, 
		t1.ProvisioningTypeID, 
		t1.ActivatedOnUtc, 
		t1.DeactivatedOnUtc, 
		t1.ExpiresOnUtc, 
		t1.ClassOfServiceID, 
		t1.Quantity, 
		t1.ServiceStatusID, 
		t1.OrderID,	
		t1.ServiceDeliveryStatusID,
		t2.Name as ServiceStatus,
		t3.ProvisionedOnUtc as ServiceDeliveryOnUtc,	
		t3.ProvisionedOnUtc, 
		t3.ProvisioningOnUtc,
		t3.UnprovisionedOnUtc,
		t3.UnprovisioningOnUtc,
		t3.SslCertificateInstallServiceHostingTypeID,
		t3.SslCertificateInstallServiceStatusID,
		t3.DomainName as DomainName,
		t4.Name as InstallServiceStatus,
		t5.Name as HostyngType,
		t6.ServiceDeliveryMessage
		FROM Services t1
		INNER JOIN ServiceStatuses t2 on t1.ServiceStatusID =t2.ServiceStatusID
		INNER JOIN SslCertificateInstallServicesHistory t3 on t1.ServiceID = t3.ServiceID
		INNER JOIN SslCertificateInstallServiceStatuses t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
		INNER JOIN SslCertificateInstallServicesHostingType t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
		INNER JOIN ServicesHistory t6 on t1.ServiceID = t6.ServiceID
		WHERE (@ParentServiceID is null or t1.ParentServiceID = @ParentServiceID)
	) TEMPCOUNT
	
	
	SELECT TEMPPAGINATION.*
	FROM
	( 
		SELECT *, ROW_NUMBER() OVER ( ORDER BY ServiceID DESC) AS RowNum
		FROM (
			SELECT
			distinct t1.ServiceID,
			t1.ParentServiceID,
			t1.CompanyID, 
			t1.CustomerID, 
			t1.ProvisioningTypeID, 
			t1.ActivatedOnUtc, 
			t1.DeactivatedOnUtc, 
			t1.ExpiresOnUtc, 
			t1.ClassOfServiceID, 
			t1.Quantity, 
			t1.ServiceStatusID, 
			t1.OrderID,	
			t1.ServiceDeliveryStatusID,
			t2.Name as ServiceStatus,
			t3.ProvisionedOnUtc as ServiceDeliveryOnUtc,	
			t3.ProvisionedOnUtc, 
			t3.ProvisioningOnUtc,
			t3.UnprovisionedOnUtc,
			t3.UnprovisioningOnUtc,
			t3.SslCertificateInstallServiceHostingTypeID,
			t3.SslCertificateInstallServiceStatusID,
			t3.DomainName as DomainName,
			t4.Name as InstallServiceStatus,
			t5.Name as HostyngType,
			t6.ServiceDeliveryMessage
			FROM Services t1
			INNER JOIN ServiceStatuses t2 on t1.ServiceStatusID =t2.ServiceStatusID
			INNER JOIN SslCertificateInstallServicesHistory t3 on t1.ServiceID = t3.ServiceID
			INNER JOIN SslCertificateInstallServiceStatuses t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
			INNER JOIN SslCertificateInstallServicesHostingType t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
			INNER JOIN ServicesHistory t6 on t1.ServiceID = t6.ServiceID
			WHERE (@ParentServiceID is null or t1.ParentServiceID = @ParentServiceID)
		) TEMPCOUNT
	) TEMPPAGINATION
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
	AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))

END
GO

COMMIT TRAN
GO