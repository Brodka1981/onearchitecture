USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateInstallServicesHistory]    Script Date: 30.12.2016 16:44:50 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateInstallServicesHistory]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateInstallServicesHistory] AS' 
END
GO


ALTER PROCEDURE [dbo].[GetSslCertificateInstallServicesHistory]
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
		--t3.ProvisionedOnUtc,
		CASE WHEN t3.SslCertificateInstallServiceStatusID in (1) THEN NULL ELSE t3.ProvisionedOnUtc END AS ProvisionedOnUtc, 
		t3.ProvisioningOnUtc,
		--t3.UnprovisionedOnUtc,
		CASE WHEN t3.SslCertificateInstallServiceStatusID in (1,2,3) THEN NULL ELSE t3.UnprovisionedOnUtc END AS UnprovisionedOnUtc,
		--t3.UnprovisioningOnUtc,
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
			or (t6.ServiceStatusID = 12 and t3.SslCertificateInstallServiceStatusID = 6)) and
			(t6.HistoryOnUtc between [dbo].[fn_GetPrevHistoryOnUtc](t3.ServiceID, t3.HistoryOnUtc) and [dbo].[fn_GetNextHistoryOnUtc](t3.ServiceID, t3.HistoryOnUtc)))
		WHERE (@ParentServiceID is null or t1.ParentServiceID = @ParentServiceID)
	) TEMPCOUNT
	
	
	SELECT TEMPPAGINATION.*
	FROM
	( 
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
			--t3.ProvisionedOnUtc,
			CASE WHEN t3.SslCertificateInstallServiceStatusID in (1) THEN NULL ELSE t3.ProvisionedOnUtc END AS ProvisionedOnUtc, 
			t3.ProvisioningOnUtc,
			--t3.UnprovisionedOnUtc,
			CASE WHEN t3.SslCertificateInstallServiceStatusID in (1,2,3) THEN NULL ELSE t3.UnprovisionedOnUtc END AS UnprovisionedOnUtc,
			--t3.UnprovisioningOnUtc,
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
				or (t6.ServiceStatusID = 12 and t3.SslCertificateInstallServiceStatusID = 6)) and
				(t6.HistoryOnUtc between [dbo].[fn_GetPrevHistoryOnUtc](t3.ServiceID, t3.HistoryOnUtc) and [dbo].[fn_GetNextHistoryOnUtc](t3.ServiceID, t3.HistoryOnUtc)))
			WHERE (@ParentServiceID is null or t1.ParentServiceID = @ParentServiceID)
		) TEMPCOUNT
	) TEMPPAGINATION
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
	AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))

END

GO