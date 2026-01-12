USE [ArubaDelivery]
GO

UPDATE Office365CountryCultures SET CountryOrder = 1 WHERE CultureName = 'mt-MT'
UPDATE Office365CountryCultures SET CountryOrder = 2 WHERE CultureName = 'en-MT'

GO


