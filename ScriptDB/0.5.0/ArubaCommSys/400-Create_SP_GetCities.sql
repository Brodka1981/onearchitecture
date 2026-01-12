SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCities')
    DROP PROCEDURE dbo.[GetCities]
GO

CREATE procedure [dbo].[GetCities]
	@IsoCodes nvarchar(2000)
As
Begin

	Declare @selectAll int
	Set @selectAll = 0

	if @IsoCodes is null or @IsoCodes = ''
	Begin
		Set @selectAll = 1
	end

	Select CityID,c.[ProvinceID], ISNULL(c.CountryID,p.CountryID) as CountryID, c.[Code], c.[NameEnglish]
	  from [dbo].[CUST_Cities] as c left join
		   [dbo].[CUST_Provinces] as p on c.ProvinceID = p.ProvinceID
	 where ISNULL(c.CountryID,p.CountryID)  in 
				(
					Select CountryID
					  From [dbo].[CUST_Countries]
					 Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
				)

END




GO
COMMIT
GO
