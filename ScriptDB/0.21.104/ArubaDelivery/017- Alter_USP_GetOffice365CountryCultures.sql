USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365CountryCultures]    Script Date: 22/12/2016 10:28:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetOffice365CountryCultures]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetOffice365CountryCultures] AS' 
END
GO

ALTER PROCEDURE GetOffice365CountryCultures
	@CountryISO2 varchar(2)
AS
BEGIN

	SELECT CultureId ,CultureName, DisplayName, CountryISO2, CountryOrder
	FROM Office365CountryCultures
	where CountryISO2 = @CountryISO2
  
END
