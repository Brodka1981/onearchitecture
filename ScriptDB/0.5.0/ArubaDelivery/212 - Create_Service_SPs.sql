SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDnsServices')
	DROP PROCEDURE dbo.[GetDnsServices]
GO

CREATE PROCEDURE [dbo].[GetDnsServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[ZoneName],
		[AliasHost]
	FROM [dbo].[DnsServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDomainCertificationServices')
	DROP PROCEDURE dbo.[GetDomainCertificationServices]
GO

CREATE PROCEDURE [dbo].[GetDomainCertificationServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[DomainName],
		[DomainTld],
		[DomainCertificationTypeID]
	FROM [dbo].[DomainCertificationServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
    AND [DomainCertificationTypeID] = 1
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetExternalDomainCertificationServices')
	DROP PROCEDURE dbo.[GetExternalDomainCertificationServices]
GO

CREATE PROCEDURE [dbo].[GetExternalDomainCertificationServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[DomainName],
		[DomainTld],
		[DomainCertificationTypeID]
	FROM [dbo].[DomainCertificationServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
    AND [DomainCertificationTypeID] = 2
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDomainServices')
	DROP PROCEDURE dbo.[GetDomainServices]
GO

CREATE PROCEDURE [dbo].[GetDomainServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[DomainName],
		[DomainTld],
		[AuthoritativeDNS1],
		[AuthoritativeDNS2],
		[AuthoritativeDNS3],
		[AuthoritativeDNS4],
		[IsParked]
	FROM [dbo].[DomainServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetHostingServices')
	DROP PROCEDURE dbo.[GetHostingServices]
GO

CREATE PROCEDURE [dbo].[GetHostingServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[HasPlesk],
		[HasFtp]
	FROM [dbo].[HostingServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetMailboxServices')
	DROP PROCEDURE dbo.[GetMailboxServices]
GO

CREATE PROCEDURE [dbo].[GetMailboxServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[MailboxName]
	FROM [dbo].[MailboxServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetMySqlDBServices')
	DROP PROCEDURE dbo.[GetMySqlDBServices]
GO

CREATE PROCEDURE [dbo].[GetMySqlDBServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[Hostname],
		[Username]
	FROM [dbo].[MySqlDBServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPECMailboxServices')
	DROP PROCEDURE dbo.[GetPECMailboxServices]
GO

CREATE PROCEDURE [dbo].[GetPECMailboxServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[PECMailboxName]
	FROM [dbo].[PECMailboxServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetRedirectServices')
	DROP PROCEDURE dbo.[GetRedirectServices]
GO

CREATE PROCEDURE [dbo].[GetRedirectServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[RedirectUrl]
	FROM [dbo].[RedirectServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSqlServerDBServices')
	DROP PROCEDURE dbo.[GetSqlServerDBServices]
GO

CREATE PROCEDURE [dbo].[GetSqlServerDBServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[Hostname],
		[Username]
	FROM [dbo].[SqlServerDBServices]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServices')
	DROP PROCEDURE dbo.[GetServices]
GO

CREATE PROCEDURE [dbo].[GetServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[ProvisioningTypeID]
	FROM [dbo].[Services]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO


COMMIT