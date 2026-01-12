USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateStatusReport]    Script Date: 28/11/2016 09:46:07 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateStatusReport]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateStatusReport] AS' 
END
GO



ALTER PROCEDURE [dbo].[GetSslCertificateStatusReport]
@CompanyID int,
@UtcMin Datetime,
@UtcMax Datetime
AS

BEGIN

Declare @vTable table (ServiceId int, DomainName varchar(512), StatusId int,StatusDescription varchar(255), HistoryOnUtc datetime )
Declare @vTable2 table (ServiceId int, DomainName varchar(512), StatusId int,StatusDescription varchar(255), HistoryOnUtc datetime)

insert into @vTable (ServiceId,DomainName,StatusId,StatusDescription,HistoryOnUtc)
Select * from 
(
	Select distinct 
		scs1.ServiceId,
		scs1.DomainName,
		scsa1.SslCertificateServiceStatusID,
		scsa1.Name as StatusDescription,
		GeneratedOnUtc
	from 
		[dbo].SslCertificateServices scs1
	inner join  
		dbo.Services as se on scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
	inner join 
		[dbo].[SslCertificateServiceStatuses] scsa1 on scs1.SslCertificateServiceStatusID = scsa1.[SslCertificateServiceStatusID]
	where scs1.GeneratedOnUtc is not null And (scs1.GeneratedOnUtc >= @UtcMin AND scs1.GeneratedOnUtc <= @UtcMax)
) a
order by a.ServiceId


INSERT INTO @vTable2 (ServiceId,DomainName,StatusId,StatusDescription,HistoryOnUtc)
SELECT 
	scis.ServiceId,
	a.DomainName,
	sciss.SslCertificateInstallServiceStatusID,
	sciss.Name,
	Getdate()
from 
	@vTable a 
inner join 
	[dbo].[SslCertificateInstallServices] scis  on scis.DomainName like '%' + a.DomainName
inner join 
	[dbo].[SslCertificateInstallServiceStatuses] sciss on scis.[SslCertificateInstallServiceStatusID] = sciss.[SslCertificateInstallServiceStatusID]
where 
		(scis.ProvisionedOnUtc is not null  And (scis.ProvisionedOnUtc >= @UtcMin AND scis.ProvisionedOnUtc <= @UtcMax)) or
		(scis.UnprovisionedOnUtc is not null  And (scis.UnprovisionedOnUtc >= @UtcMin AND scis.UnprovisionedOnUtc <= @UtcMax))



SELECT ServiceId,DomainName,StatusId as SslCertificateServiceStatusID,StatusDescription from (
SELECT DISTINCT ServiceId,DomainName,StatusId,StatusDescription,HistoryOnUtc FROM @vTable
UNION ALL
SELECT DISTINCT ServiceId,DomainName,StatusId,StatusDescription,HistoryOnUtc FROM @vTable2
) b
ORDER BY domainname,HistoryOnUtc

END

GO


