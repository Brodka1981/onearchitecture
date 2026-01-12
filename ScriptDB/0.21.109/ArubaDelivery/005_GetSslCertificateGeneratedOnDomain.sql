USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateGeneratedOnDomain]    Script Date: 05/01/2017 11:11:18 ******/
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
	@UtcMin  datetime,
	@UtcMax  datetime
AS
BEGIN

	set transaction isolation level read uncommitted; 
	SELECT sx.Name as StatusDescription, count(*) as Number
	FROM [ArubaDelivery].[dbo].[SslCertificateServices] s
	inner join [ArubaDelivery].[dbo].[SslCertificateServiceStatuses] sx  on s.SslCertificateServiceStatusID =sx.SslCertificateServiceStatusID
	where Not exists ( select * from [ArubaDelivery].[dbo].[SslCertificateServices] s1 
		where s1.DomainName = s.DomainName and s1.ServiceID > s.ServiceID)
		and s.GeneratedOnUtc is not null And (s.GeneratedOnUtc >= @UtcMin AND s.GeneratedOnUtc <= @UtcMax)
	
	group by sx.name

END


GO


