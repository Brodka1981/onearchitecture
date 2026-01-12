USE ArubaCommSys
GO

DECLARE @Category int
DECLARE @Currency int
DECLARE @Brand int
DECLARE @CurrentPLDate datetime 

select @Category = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DED-SRV'
select @Currency = CurrencyID from COMM_Currencies where CurrencyCode = 'EUR'
select @Brand = BrandId from COMM_Brands where BrandCode = 'Aruba'


IF NOT EXISTS(select 1 from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25')
BEGIN

	SET @CurrentPLDate = (SELECT MIN(ValidityBeginUtc) FROM COMM_Pricelists WHERE ProductCategoryID = @Category)

	insert into COMM_PriceLists([PriceListCode], [Name], [CurrencyID], [BrandID], [CompanyID], [CreatedOnUtc], [CreatedBy], [ValidityBeginUtc], [ProductCategoryID]) 
	VALUES('CLOUDDCS_CONSIP25', 'Listino CONSIP 2025', @Currency, @Brand, 1, GETUTCDATE(), 'system', DATEADD(YEAR, -1, @CurrentPLDate), @Category)
END

GO