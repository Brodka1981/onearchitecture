USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SwiteEnqueueExpiredDomains]    Script Date: 29/06/2017 11:05:16 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SwiteEnqueueExpiredDomains]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[SwiteEnqueueExpiredDomains] AS' 
END
GO


ALTER PROCEDURE [dbo].[SwiteEnqueueExpiredDomains]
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
DECLARE @InputTable TABLE (
	Guid varchar(36),
	DomainName varchar(200),
	DomainNameSwite varchar(200),
	Login varchar(100),
	ExpireDate datetime,
	RequestInsertOnUtc datetime
)

SET @Xml = cast(@XmlStream as XML)  

INSERT INTO @InputTable(Guid,DomainName,DomainNameSwite,Login,ExpireDate,RequestInsertOnUtc)
Select 
	T.c.value('@Guid', 'varchar(36)') as ud,
	T.c.value('@DomainName', 'varchar(200)') as DomainName,
	T.c.value('@DomainNameSwite', 'varchar(200)') as DomainNameSwite,
	T.c.value('@Login', 'varchar(100)') as Login,
	T.c.value('@ExpireDate', 'datetime') as ExpireDate,
	T.c.value('@RequestInsertOnUtc', 'datetime') as RequestInsertOnUtc
from @Xml.nodes('/Domains/Domain') T(c)


INSERT INTO SwiteUnprovisionQueue(GUID,DomainName, DomainNameSwite,Login,ExpireDate,RequestInsertOnUtc,Status,ErrorMessage)
SELECT Guid,DomainName,DomainNameSwite,Login,ExpireDate,RequestInsertOnUtc,0,null from @InputTable
WHERE 
	DomainNameSwite NOT IN (SELECT DomainNameSwite FROM SwiteUnprovisionQueue WHERE Status = 1)
AND 
	DomainNameSwite NOT IN (SELECT DomainNameSwite FROM SwiteUnprovisionQueue WHERE Status = 0 and RequestInsertOnUtc < Getdate() - 10)
	/*  Se lo stato è 1 vuol dire che è stato deprovisionato 
		Prendo anche quelli non deprovisionati ma solo per una finestra temporale di 10 gg(anche troppi)
	*/

GO


