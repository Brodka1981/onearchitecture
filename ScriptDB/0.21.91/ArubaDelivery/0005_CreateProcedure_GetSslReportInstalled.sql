USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslReportInstalled]    Script Date: 28/11/2016 09:41:38 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslReportInstalled]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslReportInstalled] AS' 
END
GO




ALTER PROCEDURE [dbo].[GetSslReportInstalled]
	@CompanyID int,
	@UtcMin  datetime,
	@UtcMax  datetime
AS
BEGIN

	Declare @vCertificate table (DomainName varchar(512))
	Declare @vCertificateInstallation table (DomainName varchar(512),InstalledDomain varchar(512),SslCertificateInstallServiceStatusID int,ProvisionedOnUtc datetime)
	
	INSERT INTO @vCertificate(DomainName) 
	Select Distinct DomainName from SslCertificateServices  AS scs1 inner join dbo.Services AS se ON scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID


	INSERT INTO @vCertificateInstallation(DomainName ,InstalledDomain,SslCertificateInstallServiceStatusID,ProvisionedOnUtc)
	/* Tutte le installazioni che sono attive  nella finestra temporale richiesta */
	Select 
		vc.DomainName,
		scis.[DomainName] as InstalledDomain,
		[SslCertificateInstallServiceStatusID],
		[ProvisionedOnUtc]
	from 
		[dbo].[SslCertificateInstallServices] scis 
	inner join  
		@vCertificate vc  on scis.DomainName like '%' + vc.[DomainName] 
	where 
		[SslCertificateInstallServiceStatusID] = 2 and (scis.ProvisionedOnUtc is not null And scis.ProvisionedOnUtc >= @UtcMin AND scis.ProvisionedOnUtc <= @UtcMax)

	UNION ALL
	
	/* Tutte le installazione che erano attive nella finestra temporale richiesta */
	Select 
		vc.DomainName,
		scis.[DomainName] as InstalledDomain,
		[SslCertificateInstallServiceStatusID],
		[ProvisionedOnUtc]
	from 
		[dbo].[SslCertificateInstallServicesHistory] scis 
	inner join  
		@vCertificate vc  on scis.DomainName like '%' + vc.[DomainName] 
	where [SslCertificateInstallServiceStatusID] = 2 and (scis.ProvisionedOnUtc is not null And scis.ProvisionedOnUtc >= @UtcMin AND scis.ProvisionedOnUtc <= @UtcMax)

	SELECT  DISTINCT DomainName FROM @vCertificateInstallation
	
END

GO


