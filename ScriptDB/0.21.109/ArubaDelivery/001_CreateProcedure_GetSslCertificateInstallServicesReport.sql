USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateInstallServicesReport]    Script Date: 22/12/2016 16:45:37 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateInstallServicesReport]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateInstallServicesReport] AS' 
END
GO




ALTER PROCEDURE [dbo].[GetSslCertificateInstallServicesReport]
	@CompanyID Int,
	@ProvisioningOnUtcMin datetime,
	@ProvisioningOnUtcMax  datetime,
	@SslCertificateInstallServiceStatusesList varchar(200),
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL output
AS
BEGIN 
DECLARE @StatusId TABLE ([ID] INT)

INSERT	 INTO @StatusId ([ID])
SELECT   Item 
FROM   [dbo].[fn_SplitString](@SslCertificateInstallServiceStatusesList, ',')

SELECT @TotRec=COUNT(distinct t3.ServiceID)
 FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t3 on t1.ServiceID = t3.ServiceID
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServiceStatuses] t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServicesHostingType] t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
	  join @StatusId st on st.Id = t4.SslCertificateInstallServiceStatusID
	  where CompanyID = @CompanyID 
	  and (@ProvisioningOnUtcMax is null or t3.ProvisioningOnUtc <= @ProvisioningOnUtcMax)
	  And   (@ProvisioningOnUtcMin is null or t3.ProvisioningOnUtc >= @ProvisioningOnUtcMin)
	  AND NOT EXISTS (SELECT * FROM [ArubaDelivery].[dbo].[SslCertificateInstallServices] t6 WHERE t6.DomainName = t3.DomainName AND t6.ServiceID > t3.ServiceID)

SELECT A.*
		FROM (
	SELECT t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, t1.ProvisioningTypeID, t1.ActivatedOnUtc, t1.DeactivatedOnUtc, t1.ExpiresOnUtc,   t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, t2.Name as ServiceStatus, t3.ProvisionedOnUtc, t3.ProvisioningOnUtc,  t3.UnprovisionedOnUtc, t3.UnprovisioningOnUtc, t3.SslCertificateInstallServiceHostingTypeID, t3.SslCertificateInstallServiceStatusID, t3.DomainName as DomainName, t4.Name as InstallServiceStatus,t5.Name as HostyngType,
	  ROW_NUMBER() OVER ( ORDER BY t3.ServiceID DESC) AS RowNum
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t3 on t1.ServiceID = t3.ServiceID
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServiceStatuses] t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServicesHostingType] t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
	  join @StatusId st on st.Id = t4.SslCertificateInstallServiceStatusID
	  where CompanyID = @CompanyID 
	  and (@ProvisioningOnUtcMax is null or t3.ProvisioningOnUtc <= @ProvisioningOnUtcMax)
	  And   (@ProvisioningOnUtcMin is null or t3.ProvisioningOnUtc >= @ProvisioningOnUtcMin)
	  AND NOT EXISTS (SELECT * FROM [ArubaDelivery].[dbo].[SslCertificateInstallServices] t6 WHERE t6.DomainName = t3.DomainName AND t6.ServiceID > t3.ServiceID)
	   )A
	 WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))	
 
END



GO


