USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AddExpiredSslDomainsToRevoke]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[AddExpiredSslDomainsToRevoke] AS' 
END
GO

ALTER PROCEDURE [dbo].[AddExpiredSslDomainsToRevoke]
	 @XmlStream varchar(max)
	
AS

Set NoCount On  
Set arithabort on  

DECLARE @Xml xml  
DECLARE @InputTable TABLE (ServiceId int, DomainName varchar(200), Status int,ExpiredService int)
SET @Xml = cast(@XmlStream as XML)  

INSERT INTO @InputTable(ServiceId,DomainName,Status,ExpiredService)
Select
	T.c.value('@ServiceId', 'int') as ServiceId,
	T.c.value('@DomainName', 'varchar(200)') as DomainName,
	isnull(T.c.value('@Status', 'int'),0) as Status,
	isnull(T.c.value('@Expired', 'int'),0) as ExpiredService
from @Xml.nodes('/Domains/Domain') T(c)  

INSERT INTO [dbo].[SslCertificateToRevoke](ServiceId,DomainName,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService)
SELECT
	i.ServiceId,
	i.DomainName,
	Getdate(),
	i.Status,
	i.ExpiredService
FROM  @InputTable i

GO


