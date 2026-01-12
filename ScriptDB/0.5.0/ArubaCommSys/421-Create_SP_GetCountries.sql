SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCountries')
    DROP PROCEDURE dbo.[GetCountries]
GO

CREATE procedure [dbo].[GetCountries]
	@IsoCodes nvarchar(2000)
As
Begin
	IF @IsoCodes IS NULL OR @IsoCodes = ''
	BEGIN
		SELECT CountryID, IsoCode, PhonePrefix, NameEnglish, ITFCCode
		FROM [dbo].[CUST_Countries]
	END
	ELSE BEGIN
		SELECT CountryID, IsoCode, PhonePrefix, NameEnglish, ITFCCode
		FROM [dbo].[CUST_Countries]
		WHERE CHARINDEX(IsoCode, @IsoCodes) > 0
	END
end




GO
COMMIT
GO
