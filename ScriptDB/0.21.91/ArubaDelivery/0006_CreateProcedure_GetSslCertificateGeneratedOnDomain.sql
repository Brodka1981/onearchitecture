USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateGeneratedOnDomain]    Script Date: 28/11/2016 15:45:11 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateGeneratedOnDomain]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateGeneratedOnDomain] AS' 
END
GO


ALTER PROCEDURE [dbo].[GetSslCertificateGeneratedOnDomain]
	@CompanyID int,
	@UtcMin  datetime,
	@UtcMax  datetime
AS
BEGIN

	--SELECT 
	--	GeneratedOnUtc,
	--	DomainName,
	--	scs1.ServiceID  FROM [dbo].SslCertificateServices AS scs1 inner join dbo.Services AS se ON scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
	--WHERE scs1.GeneratedOnUtc is not null And scs1.GeneratedOnUtc >= @UtcMin AND scs1.GeneratedOnUtc <= @UtcMax

	DECLARE @DomainList table (ServiceId int ,DomainName varchar(512),GeneratedOnUtc datetime)

	INSERT INTO @DomainList(ServiceID,DomainName,GeneratedOnUtc)
	SELECT	scs1.ServiceID, scs1.DomainName,scs1.GeneratedOnUtc
	FROM 
		[dbo].SslCertificateServices AS scs1 inner join dbo.Services AS se ON scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
	inner join 
		[dbo].[SslCertificateInstallServices] scis  on scis.DomainName like '%' + scs1.DomainName
	WHERE 
		scs1.GeneratedOnUtc is not null And (scs1.GeneratedOnUtc >= @UtcMin AND scs1.GeneratedOnUtc <= @UtcMax)
	and 
		([SslCertificateServiceStatusID] = 2 AND scis.SslCertificateInstallServiceStatusId = 2)


	SELECT	distinct ServiceID, DomainName, GeneratedOnUtc
	FROM @DomainList
	
END

GO


