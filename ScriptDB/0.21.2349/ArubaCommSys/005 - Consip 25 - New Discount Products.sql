USE ArubaCommSys
GO

DECLARE @Category int

select @Category = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DED-SRV'

IF NOT EXISTS (select 1 from COMM_Products where ProductCode = 'COMDSC_C25')
BEGIN
	insert into COMM_Products(ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
	VALUES('COMDSC_C25', 'Sconto commitment Consip', 1, 1, @Category, 'Sconto commitment Consip')
END

GO