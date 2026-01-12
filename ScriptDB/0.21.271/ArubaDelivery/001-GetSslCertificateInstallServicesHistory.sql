USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateInstallServicesHistory]    Script Date: 10/01/2018 12:54:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID ( 'GetSslCertificateInstallServicesHistory', 'P' ) IS NOT NULL   
    DROP PROCEDURE [dbo].[GetSslCertificateInstallServicesHistory];  
GO 

CREATE PROCEDURE [dbo].[GetSslCertificateInstallServicesHistory]
	@ParentServiceID int,
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN 
	SET NOCOUNT ON;
	
	DECLARE @TempTable TABLE (ServiceId int, ParentServiceId int, CompanyID int, CustomerID int, ProvisioningTypeID int, ActivatedOnUtc datetime, 
	DeactivatedOnUtc datetime, ExpiresOnUtc datetime, ClassOfServiceID int, Quantity int, ServiceStatusID int, OrderID int, ServiceDeliveryStatusID int,
	ServiceStatus nvarchar(50), ServiceDeliveryOnUtc datetime, ProvisionedOnUtc datetime, ProvisioningOnUtc datetime, UnprovisionedOnUtc datetime, 
	UnprovisioningOnUtc datetime, SslCertificateInstallServiceHostingTypeID int, SslCertificateInstallServiceStatusID int,
	DomainName varchar(512), InstallServiceStatus nvarchar(50), HostyngType nvarchar(50), ServiceDeliveryMessage varchar(max), 
	SslCertificateInstallServicesHistoryOnUtc datetime, ServicesHistoryOnUtc datetime, RowNum BIGINT)
	
	INSERT INTO @TempTable(ServiceId, ParentServiceId, CompanyID, CustomerID, ProvisioningTypeID, ActivatedOnUtc, DeactivatedOnUtc, ExpiresOnUtc, ClassOfServiceID,
	Quantity, ServiceStatusID, OrderID, ServiceDeliveryStatusID, ServiceStatus, ServiceDeliveryOnUtc, ProvisionedOnUtc, ProvisioningOnUtc, UnprovisionedOnUtc, 
	UnprovisioningOnUtc, SslCertificateInstallServiceHostingTypeID, SslCertificateInstallServiceStatusID, DomainName,
	InstallServiceStatus, HostyngType, ServiceDeliveryMessage, SslCertificateInstallServicesHistoryOnUtc, ServicesHistoryOnUtc, RowNum)
	SELECT *, ROW_NUMBER() OVER (ORDER BY ServiceID DESC, SslCertificateInstallServicesHistoryOnUtc DESC, ServicesHistoryOnUtc DESC) AS RowNum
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
			CASE WHEN t3.SslCertificateInstallServiceStatusID in (1) THEN NULL ELSE t3.ProvisionedOnUtc END AS ProvisionedOnUtc, 
			t3.ProvisioningOnUtc,
			CASE WHEN t3.SslCertificateInstallServiceStatusID in (1,2,3) THEN NULL ELSE t3.UnprovisionedOnUtc END AS UnprovisionedOnUtc,
			CASE WHEN t3.SslCertificateInstallServiceStatusID in (1,2) THEN NULL ELSE t3.UnprovisioningOnUtc END AS UnprovisioningOnUtc,
			t3.SslCertificateInstallServiceHostingTypeID,
			t3.SslCertificateInstallServiceStatusID,
			t3.DomainName as DomainName,
			t4.Name as InstallServiceStatus,
			t5.Name as HostyngType,
			t6.ServiceDeliveryMessage,
			t3.HistoryOnUtc as SslCertificateInstallServicesHistoryOnUtc,
			t6.HistoryOnUtc as ServicesHistoryOnUtc
			FROM Services t1
			INNER JOIN ServiceStatuses t2 on t1.ServiceStatusID =t2.ServiceStatusID
			INNER JOIN SslCertificateInstallServicesHistory t3 on t1.ServiceID = t3.ServiceID
			INNER JOIN SslCertificateInstallServiceStatuses t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
			INNER JOIN SslCertificateInstallServicesHostingType t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
			INNER JOIN ServicesHistory t6 on (
				t1.ServiceID = t6.ServiceID and
				((t6.ServiceStatusID = 1 and t3.SslCertificateInstallServiceStatusID = 1)
				or (t6.ServiceStatusID = 2 and t3.SslCertificateInstallServiceStatusID = 2)
				or (t6.ServiceStatusID = 5 and t3.SslCertificateInstallServiceStatusID = 3)
				or (t6.ServiceStatusID = 6 and t3.SslCertificateInstallServiceStatusID = 4)
				or (t6.ServiceStatusID = 11 and t3.SslCertificateInstallServiceStatusID = 5)
				or (t6.ServiceStatusID = 12 and t3.SslCertificateInstallServiceStatusID = 6)))
			WHERE (@ParentServiceID is null or t1.ParentServiceID = @ParentServiceID)
		) TEMPCOUNT

	SELECT @TotRec = COUNT(*) FROM @TempTable

	SELECT * FROM @TempTable
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
	AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))

END

GO


