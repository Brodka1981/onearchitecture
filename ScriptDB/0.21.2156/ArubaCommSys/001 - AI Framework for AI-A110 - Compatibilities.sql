USE ArubaCommSys
GO

DECLARE @OS int
DECLARE @SERVER int

--Rimossa incompatibilità tra SO AI Framework e server AI - A110

Select @SERVER = ProductID from COMM_Products where ProductCode = 'AIA110_22D'
Select @OS = ProductID from COMM_Products where ProductCode = 'OS22_22D'

DELETE FROM COMM_CatalogRules where ProductAID = @OS and ProductBID = @SERVER and CatalogRuleTypeID = 3

Select @OS = ProductID from COMM_Products where ProductCode = 'OS23_22D'

DELETE FROM COMM_CatalogRules where ProductAID = @OS and ProductBID = @SERVER and CatalogRuleTypeID = 3
GO