SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsProvinceMappedWithCountry')
    DROP PROCEDURE dbo.[IsProvinceMappedWithCountry]
GO

CREATE procedure [dbo].[IsProvinceMappedWithCountry]
	@ProvinceCode varchar(64),
	@CountryCode varchar(64),
	@IsExists bit output
as
begin
	If exists (select 1 from [dbo].[CUST_Provinces] p inner join [dbo].[CUST_Countries] c on p.CountryID = c.CountryID where p.Code = @ProvinceCode and c.IsoCode = @CountryCode)
		set @IsExists=1
	Else
		set @IsExists=0
end




GO
COMMIT
GO
