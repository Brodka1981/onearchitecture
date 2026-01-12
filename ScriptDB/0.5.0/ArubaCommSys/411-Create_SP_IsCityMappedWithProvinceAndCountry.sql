SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsCityMappedWithProvinceAndCountry')
    DROP PROCEDURE dbo.[IsCityMappedWithProvinceAndCountry]
GO

CREATE procedure [dbo].[IsCityMappedWithProvinceAndCountry]
	@CityCode varchar(64),
	@ProvinceCode varchar(64),
	@CountryCode varchar(64),
	@IsExists bit output
as
begin
	If exists (select 1 from [dbo].[CUST_Cities] city inner join [dbo].[CUST_Provinces] province on city.ProvinceID = province.ProvinceID inner join [dbo].[CUST_Countries] country on province.CountryID = country.[CountryID] where city.Code = @CityCode and province.Code = @ProvinceCode and country.IsoCode = @CountryCode)
		set @IsExists=1
	Else
		set @IsExists=0
end




GO
COMMIT
GO
