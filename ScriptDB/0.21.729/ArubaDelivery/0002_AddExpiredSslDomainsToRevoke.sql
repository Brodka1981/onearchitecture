USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[AddExpiredSslDomainsToRevoke]    Script Date: 9/18/2020 9:38:03 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[AddExpiredSslDomainsToRevoke]
	 @XmlStream varchar(max)
	
AS

Set NoCount On  
Set arithabort on  

DECLARE @Xml xml  
DECLARE @InputTable TABLE (ServiceId int, DomainName varchar(200), Status int,ExpiredService int, SkipEmailNotification bit)
SET @Xml = cast(@XmlStream as XML)  

INSERT INTO @InputTable(ServiceId,DomainName,Status,ExpiredService, SkipEmailNotification)
Select
	T.c.value('@ServiceId', 'int') as ServiceId,
	T.c.value('@DomainName', 'varchar(200)') as DomainName,
	isnull(T.c.value('@Status', 'int'),0) as Status,
	isnull(T.c.value('@Expired', 'int'),0) as ExpiredService,
	isnull(T.c.value('@SkipEmailNotification', 'bit'),0) as SkipEmailNotification
from @Xml.nodes('/Domains/Domain') T(c)  

INSERT INTO [dbo].[SslCertificateToRevoke](ServiceId,DomainName,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService,SkipEmailNotification)
SELECT
	i.ServiceId,
	i.DomainName,
	Getdate(),
	i.Status,
	i.ExpiredService,
	i.SkipEmailNotification
FROM  @InputTable i
where i.ServiceId not in (
	Select  ServiceId 
	FROM [SslCertificateToRevoke] 
	WHERE DomainName = i.DomainName
)
GO


