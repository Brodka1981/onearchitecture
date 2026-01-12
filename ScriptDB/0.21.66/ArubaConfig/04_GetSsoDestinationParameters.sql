USE [ArubaConfig]
GO
/****** Object:  StoredProcedure [dbo].[GetSsoDestinationParameters]    Script Date: 22.11.2016 09:35:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSsoDestinationParameters')
   exec('CREATE PROCEDURE GetSsoDestinationParameters AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[GetSsoDestinationParameters]
	@CompanyCode varchar(50),
	@BrandCode varchar(50),
	@ServiceName varchar(255),
	@CloudCompanyID int = NULL
AS
BEGIN
	select	ParameterName, ParameterValue
	from	SSODestinationParameters
	where	ServiceName=@ServiceName
	and	(CompanyCode is null or CompanyCode = @CompanyCode)
	and	(BrandCode is null or BrandCode = @BrandCode)
	and (ISNULL(CloudCompanyID, -1) = ISNULL(@CloudCompanyID, -1))
END
