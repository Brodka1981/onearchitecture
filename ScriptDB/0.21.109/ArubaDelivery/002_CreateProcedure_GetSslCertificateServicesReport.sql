USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateServicesReport]    Script Date: 22/12/2016 16:46:34 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateServicesReport]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateServicesReport] AS' 
END
GO



ALTER PROCEDURE [dbo].[GetSslCertificateServicesReport]
	@CompanyID Int,
	@GeneratingUtcMin DateTime,
	@GeneratingUtcMax DateTime,
	@SslCertificateServiceStatusesList varchar(200),
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @StatusId TABLE ([ID] INT)

	INSERT	 INTO @StatusId ([ID])
	SELECT   Item 
	FROM   [dbo].[fn_SplitString](@SslCertificateServiceStatusesList, ',')


	SELECT @TotRec=COUNT(distinct t1.ServiceID)
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  join @StatusId st on st.ID = t3.SslCertificateServiceStatusID 
	  where CompanyID = @CompanyID
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  AND NOT EXISTS (SELECT * FROM [ArubaDelivery].[dbo].[SslCertificateServices] t4 WHERE t4.DomainName = t3.DomainName AND t4.ServiceID > t3.ServiceID)
	  
	  
	  SELECT A.*
		FROM (
	  SELECT t1.ServiceID, t1.ParentServiceID, t1.CompanyID, t1.CustomerID, t1.ProvisioningTypeID,t1.ActivatedOnUtc, t1.DeactivatedOnUtc,   t1.ExpiresOnUtc,   t1.ClassOfServiceID, t1.Quantity, t1.ServiceStatusID, t1.OrderID, t1.ServiceDeliveryMessage, t1.ServiceDeliveryStatusID, t1.ServiceDeliveryOnUtc, t3.CSR_ID,t3.DomainName,t3.SslCertificateServiceStatusID,t3.GeneratedOnUtc,t3.GeneratingOnUtc,t3.GeneratingBy, t3.RevokingBy, t3.RevokingOnUtc, t3.RevokedOnUtc, t3.SuspendingBy, t3.SuspendingOnUtc, t3.SuspendedOnUtc, t3.ReactivatingBy, t3.ReactivatingOnUtc, t3.ReactivatedOnUtc, 
	  ROW_NUMBER() OVER ( ORDER BY t1.ServiceID DESC) AS RowNum
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  join @StatusId st on st.ID = t3.SslCertificateServiceStatusID 
	  where CompanyID = @CompanyID
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  AND NOT EXISTS (SELECT * FROM [ArubaDelivery].[dbo].[SslCertificateServices] t4 WHERE t4.DomainName = t3.DomainName AND t4.ServiceID > t3.ServiceID)
	  )A
	 WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))	
END


GO


