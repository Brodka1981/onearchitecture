ALTER procedure [dbo].[GetCountries]
@IsoCodes nvarchar(2000)
As
Begin

IF @IsoCodes IS NULL OR @IsoCodes = ''
BEGIN
	SELECT CountryID, IsoCode, PhonePrefix, NameEnglish
	FROM [dbo].[CUST_Countries]
END
ELSE BEGIN
	SELECT CountryID, IsoCode, PhonePrefix, NameEnglish
	FROM [dbo].[CUST_Countries]
	WHERE CHARINDEX(IsoCode, @IsoCodes) > 0
END

END
