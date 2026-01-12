SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDnsInfo')
	DROP PROCEDURE dbo.[GetDnsInfo]
GO

CREATE PROCEDURE [dbo].[GetDnsInfo]
	@CompanyID INT,
	@BrandID INT = NULL
AS
BEGIN
	SELECT
		DI.CompanyID,
		BI.BrandID,
		DH.DnsHost
	FROM [dbo].[DnsInfrastructure] AS DI
		INNER JOIN [dbo].[BrandDnsInfrastructure] AS BI ON DI.DnsInfrastructureID = BI.DnsInfrastuctureID
		INNER JOIN [dbo].[DnsHost] AS DH ON DI.DnsInfrastructureID = DH.DnsInfrastructureID
	WHERE
		DI.CompanyID = @CompanyID
		AND (@BrandID IS NULL OR BI.BrandID = @BrandID)
END
GO
COMMIT