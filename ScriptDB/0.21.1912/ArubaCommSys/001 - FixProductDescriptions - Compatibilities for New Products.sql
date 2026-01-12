Use ArubaCommSys
GO

DECLARE @BrandId int
Declare @ProductA int
Declare @ProductB int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'

--Rimozione Incompatibilità per il controller CO11_22D con il server AVI1021_22D

Select @ProductA = ProductId from COMM_Products where ProductCode = 'CO11_22D'
Select @ProductB = ProductId from COMM_Products where ProductCode = 'AVI1021_22D'

DELETE FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3

GO
