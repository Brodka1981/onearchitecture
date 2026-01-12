USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetExpiringSslCertificateServices]    Script Date: 08/11/2017 16:30:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetExpiringSslCertificateServices]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetExpiringSslCertificateServices] AS' 
END
GO


ALTER PROCEDURE [dbo].[GetExpiringSslCertificateServices]
	@ExpiresToUtc datetime
AS
BEGIN
	IF OBJECT_ID('#TmpServices', 'U') IS NOT NULL
		DROP TABLE #TmpServices 
	IF OBJECT_ID('#TmpServicesRenewed', 'U') IS NOT NULL
		DROP TABLE #TmpServicesRenewed 

    /* Servizi rinnovati */
	SELECT  
		Services.CompanyID, 
		Services.CustomerID, 
		Services.ServiceID, 
		SslCertificateServices.DomainName
	INTO #TmpServicesRenewed 
	FROM 
		SslCertificateServices 
	inner join 
		Services ON SslCertificateServices.ServiceID = [Services].ServiceID

	WHERE ([Services].ServiceStatusID = 2 OR [Services].ServiceStatusID = 15 OR [Services].ServiceStatusID = 1)
	and SslCertificateServices.NotRenew = 0
	and ([Services].ExpiresOnUtc > @ExpiresToUtc OR [Services].ExpiresOnUtc is null)
	order by [Services].ServiceID desc

		 
	SELECT  
		Services.CompanyID, 
		Services.CustomerID, 
		max(Services.ServiceID) as ServiceId, 
		SslCertificateServices.DomainName
	INTO #TmpServices 
	FROM 
		SslCertificateServices 
	inner join 
		Services ON SslCertificateServices.ServiceID = [Services].ServiceID
	WHERE ([Services].ServiceStatusID = 2 OR [Services].ServiceStatusID = 15)
	and SslCertificateServices.NotRenew = 0
	and [Services].ExpiresOnUtc <= @ExpiresToUtc
	and [Services].ExpiresOnUtc >= cast (getdate() as date)
	and SslCertificateServices.DomainName not in ( select DomainName from #TmpServicesRenewed )
	group by DomainName,CompanyId,CustomerID
	--order by [Services].ServiceID desc
	
	Select * from #TmpServices
	

	IF OBJECT_ID('#TmpServices', 'U') IS NOT NULL  
	DROP TABLE #TmpServices  
	IF OBJECT_ID('#TmpServicesRenewed', 'U') IS NOT NULL  
	DROP TABLE #TmpServicesRenewed  

END
GO


