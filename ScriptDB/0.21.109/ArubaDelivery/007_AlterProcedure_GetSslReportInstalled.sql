USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslReportInstalled]    Script Date: 05/01/2017 15:56:44 ******/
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
	@UtcMin  datetime,
	@UtcMax  datetime
AS
BEGIN

set transaction isolation level read uncommitted; 
	SELECT 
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

	group by sx.Name
	
END



GO


