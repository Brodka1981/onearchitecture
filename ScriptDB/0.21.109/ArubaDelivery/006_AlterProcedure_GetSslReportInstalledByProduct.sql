USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslReportInstalledByProduct]    Script Date: 05/01/2017 13:08:16 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslReportInstalledByProduct]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslReportInstalledByProduct] AS' 
END
GO

ALTER PROCEDURE [dbo].[GetSslReportInstalledByProduct]
	@UtcMin  datetime,
	@UtcMax  datetime
AS
BEGIN

set transaction isolation level read uncommitted; 
	SELECT
	    isnull(s1.IdArticolo,0) as IdArticolo, 
		sx.Name as StatusDescription, 
		count(*) as Number
	FROM 
		[ArubaDelivery].[dbo].[SslCertificateInstallServices] s1
	inner join 
		[ArubaDelivery].[dbo].SslCertificateInstallServiceStatuses sx on s1.SslCertificateInstallServiceStatusID = sx.SslCertificateInstallServiceStatusID
	where not exists 
		(
			select * from 
				[ArubaDelivery].[dbo].[SslCertificateInstallServices] s2
			where 
				s1.DomainName=s2.DomainName and s2.ServiceId>s1.ServiceId
		)
	and 
		s1.ProvisionedOnUtc is not null  And (s1.ProvisionedOnUtc >= @UtcMin AND s1.ProvisionedOnUtc <= @UtcMax)
	and 
		s1.IdArticolo is not null

	group by s1.IdArticolo, sx.Name
	
END


GO


