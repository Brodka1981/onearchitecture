USE [ArubaConfig]
GO
/****** Object:  StoredProcedure [dbo].[GetSsoDestination]    Script Date: 22.11.2016 09:22:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSsoDestination')
   exec('CREATE PROCEDURE GetSsoDestination AS BEGIN SET NOCOUNT ON; END')
GO


ALTER procedure [dbo].[GetSsoDestination]
	@CompanyCode varchar(50),
	@BrandCode varchar(50),
	@ServiceName varchar(255),
	@CloudCompanyID int = NULL
as
Begin

	select	DestinationHttpMethod, DestinationUrl,RequiredBrandCodes,RequiredSubjectTypes,RequiredRoles
	from	SSODestinationServices
	where	ServiceName=@ServiceName
	and	(CompanyCode is null or CompanyCode = @CompanyCode)
	and	(BrandCode is null or BrandCode = @BrandCode)
	and (ISNULL(CloudCompanyID, -1) = ISNULL(@CloudCompanyID, -1))
	order by case when CompanyCode is not null then 0 else 1 end,
		 case when BrandCode is not null then 0 else 1 end	
end
