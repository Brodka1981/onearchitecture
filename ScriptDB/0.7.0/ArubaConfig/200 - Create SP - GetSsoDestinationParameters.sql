USE [ArubaConfig]
GO
SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSsoDestinationParameters')
    DROP PROCEDURE dbo.[GetSsoDestinationParameters]
GO

CREATE PROCEDURE [dbo].[GetSsoDestinationParameters]
	@CompanyCode varchar(50),
	@BrandCode varchar(50),
	@ServiceName varchar(255)
AS
BEGIN
	select	ParameterName, ParameterValue
	from	SSODestinationParameters
	where	ServiceName=@ServiceName
	and	(CompanyCode is null or CompanyCode = @CompanyCode)
	and	(BrandCode is null or BrandCode = @BrandCode)
END

GO
COMMIT
GO
