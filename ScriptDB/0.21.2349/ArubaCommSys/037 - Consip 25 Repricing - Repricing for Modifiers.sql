USE ArubaCommSys
GO

DECLARE @Product int
DECLARE @Parent int
DECLARE @BrandId int
DECLARE @PriceListId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'

UPDATE COMM_PriceModifierRules SET Price = 113.16 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR3_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR20H_C25')
UPDATE COMM_PriceModifierRules SET Price = 113.16 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR3_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR21H_C25')
UPDATE COMM_PriceModifierRules SET Price = 188.6 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR4_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR20H_C25')
UPDATE COMM_PriceModifierRules SET Price = 188.6 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR4_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR21H_C25')
UPDATE COMM_PriceModifierRules SET Price = 264.04 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR5_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR20H_C25')
UPDATE COMM_PriceModifierRules SET Price = 264.04 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR5_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR21H_C25')
UPDATE COMM_PriceModifierRules SET Price = 414.92 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR6_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR20H_C25')
UPDATE COMM_PriceModifierRules SET Price = 414.92 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR6_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR21H_C25')
UPDATE COMM_PriceModifierRules SET Price = 565.8 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR7_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR20H_C25')
UPDATE COMM_PriceModifierRules SET Price = 565.8 WHERE ProductID = (SELECT ProductId FROM COMM_Products where ProductCode = 'MR7_C25') AND ParentProductID = (SELECT ProductId from COMM_Products WHERE ProductCode = 'SR21H_C25')

select @Product = ProductID from COMM_Products where ProductCode = 'MR12_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 37.72)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 37.72)
END

GO