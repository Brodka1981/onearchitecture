USE [ArubaCommSys]
GO
/****** Object:  StoredProcedure [dbo].[GetProvinces]    Script Date: 26/02/2018 10:10:22 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvinces')
    DROP PROCEDURE dbo.[GetProvinces]
GO
 
CREATE procedure [dbo].[GetProvinces]
    @IsoCodes nvarchar(2000)
As
Begin

	Declare @selectAll int
	Set @selectAll = 0

	if @IsoCodes is null or @IsoCodes = ''
	Begin
		Set @selectAll = 1
	end

	SELECT * 
	FROM [dbo].[CUST_Provinces]
	WHERE CountryID in (
		SELECT CountryID
		FROM [dbo].[CUST_Countries]
		WHERE CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
	)
	AND CODE NOT IN ('FU','ZA','PL')
	
End