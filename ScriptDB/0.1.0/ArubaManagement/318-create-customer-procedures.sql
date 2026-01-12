if exists (select 1 from sys.procedures where name = 'IsProvinceMappedWithCountry')
	drop proc [IsProvinceMappedWithCountry]
go

create procedure [dbo].[IsProvinceMappedWithCountry]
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

if exists (select 1 from sys.procedures where name = 'IsCityMappedWithProvinceAndCountry')
	drop proc [IsCityMappedWithProvinceAndCountry]
go

create procedure [dbo].[IsCityMappedWithProvinceAndCountry]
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

if exists (select 1 from sys.procedures where name = 'IsAnyCountry')
	drop proc [IsAnyCountry]
go

create procedure [dbo].[IsAnyCountry]
@IsoCode varchar(64),
@IsExists bit output
as
begin

If exists (select 1 from [dbo].[CUST_Countries] where [IsoCode] = @IsoCode)
set @IsExists=1
Else
set @IsExists=0
end
GO


if exists (select 1 from sys.procedures where name = 'GetCityByName')
	drop proc [GetCityByName]
go

create procedure [dbo].[GetCityByName]
@Name varchar(512)
as
Begin

select * from [dbo].[CUST_Cities] where NameEnglish = @Name

end
GO

if exists (select 1 from sys.procedures where name = 'GetCityByCode')
	drop proc GetCityByCode
go


create procedure [dbo].[GetCityByCode]
@Code varchar(64)
as
Begin

select * from [dbo].[CUST_Cities] where code = @Code

end
GO

