USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[AddSslDomainsToRevoke]    Script Date: 07/12/2017 13:17:46 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AddSslDomainsToRevoke]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[AddSslDomainsToRevoke] AS' 
END
GO


ALTER PROCEDURE [dbo].[AddSslDomainsToRevoke]
	 @XmlStream varchar(max)
	
AS

Set NoCount On  
Set arithabort on  

/* Input Sample

<Domains>
	<Domain DomainName="gongcity.com" DataScadenza="2016-10-05T00:00:00" Status="3" />
	<Domain DomainName="hostingssldoppiodev016.com" DataScadenza="2016-10-02T00:00:00" Status="3" />
</Domains>

DECLARE @Xml xml  
DECLARE @InputTable TABLE (DomainName varchar(200),DataScadenza DateTime,Status int)
SET @Xml = cast(@XmlStream as XML)  

*/
DECLARE @Xml xml  
DECLARE @InputTable TABLE (DomainName varchar(200),Status int,ExpiredService int)
SET @Xml = cast(@XmlStream as XML)  

INSERT INTO @InputTable(DomainName,Status,ExpiredService)
Select 
	T.c.value('@DomainName', 'varchar(200)') as DomainName,
	isnull(T.c.value('@Status', 'int'),0) as Status,
	isnull(T.c.value('@Expired', 'int'),0) as ExpiredService
from @Xml.nodes('/Domains/Domain') T(c)  

INSERT INTO [dbo].[SslCertificateToRevoke](ServiceId,ServiceId_Uninstalling,DomainName,DomainToUninstall,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService)
SELECT
	b.ServiceId,
	c.ServiceId, 
	a.DomainName,
	c.DomainName,
	Getdate(),
	a.Status,
	a.ExpiredService
FROM  @InputTable  a 
inner join [dbo].[SslCertificateServices] b on a.DomainName = b.[DomainName]
inner join [dbo].[SslCertificateInstallServices] c on c.DomainName like '%' + b.[DomainName] 
inner join [dbo].[Services] serv on serv.ParentServiceId = b.ServiceId and serv.ServiceId = c.ServiceId
WHERE (b.[SslCertificateServiceStatusID] = 2  OR b.[SslCertificateServiceStatusID] = 5 OR b.[SslCertificateServiceStatusID] = 18 )
AND c.ServiceId not in (
	Select 
		[ServiceId_Uninstalling] 
	FROM 
		[SslCertificateToRevoke] WHERE  [SchedulerEnqueueTime] is null
)
AND b.ServiceId in (
	Select Max(ServiceId)
	From [SslCertificateServices]
	where [SslCertificateServiceStatusID] = 2  OR [SslCertificateServiceStatusID] = 5 OR [SslCertificateServiceStatusID] = 18
	group by DomainName 		 
)
GO


