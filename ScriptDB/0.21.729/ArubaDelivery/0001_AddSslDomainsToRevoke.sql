USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[AddSslDomainsToRevoke]    Script Date: 9/18/2020 9:38:57 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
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
DECLARE @InputTable TABLE (DomainName varchar(200),Status int,ExpiredService int,SkipEmailNotification int, Notes nvarchar(max), UserIns nvarchar(max))
SET @Xml = cast(@XmlStream as XML)  

INSERT INTO @InputTable(DomainName,Status,ExpiredService,SkipEmailNotification, Notes, UserIns)
Select 
	T.c.value('@DomainName', 'varchar(200)') as DomainName,
	isnull(T.c.value('@Status', 'int'),0) as Status,
	isnull(T.c.value('@Expired', 'int'),0) as ExpiredService,
	isnull(T.c.value('@SkipEmailNotification', 'int'),0) as SkipEmailNotification,
	T.c.value('@Notes', 'nvarchar(max)') as Notes,
	T.c.value('@UserIns', 'nvarchar(max)') as UserIns
from @Xml.nodes('/Domains/Domain') T(c)  

INSERT INTO [dbo].[SslCertificateToRevoke](ServiceId,ServiceId_Uninstalling,DomainName,DomainToUninstall,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService,SkipEmailNotification,Notes,UserIns)
SELECT
	b.ServiceId,
	c.ServiceId, 
	a.DomainName,
	c.DomainName,
	Getdate(),
	a.Status,
	a.ExpiredService,
	a.SkipEmailNotification,
	a.Notes,
	a.UserIns
FROM  @InputTable  a 
inner join [dbo].[SslCertificateServices] b on a.DomainName = b.[DomainName]
inner join [dbo].[SslCertificateInstallServices] c on c.DomainName like '%' + b.[DomainName] 
inner join [dbo].[Services] serv on serv.ParentServiceId = b.ServiceId and serv.ServiceId = c.ServiceId
WHERE (b.[SslCertificateServiceStatusID] = 2  OR b.[SslCertificateServiceStatusID] = 5 OR b.[SslCertificateServiceStatusID] = 18 )
AND c.ServiceId not in (
	Select  [ServiceId_Uninstalling] 
	FROM [SslCertificateToRevoke] 
	WHERE DomainToUninstall = c.DomainName
)
AND b.ServiceId in (
	Select Max(ServiceId)
	From [SslCertificateServices]
	where DomainName = a.DomainName
	and 
	(
		[SslCertificateServiceStatusID] = 2  OR 
		[SslCertificateServiceStatusID] = 5 OR 
		[SslCertificateServiceStatusID] = 18
	)
)
GO


