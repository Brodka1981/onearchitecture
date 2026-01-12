Use ArubaCommSys
GO

DECLARE @Product int
DECLARE @Parent int
DECLARE @BrandId int
DECLARE @PriceListId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

select @Parent = ProductID from COMM_Products where ProductCode = 'HPCAIA1101_22D'

select @Product = ProductID from COMM_Products where ProductCode = 'MR36_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 151.20)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 151.20)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR37_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 302.40)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 302.40)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR38_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 453.60)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 453.60)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR56_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 604.80)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 604.80)
END

select @Product = ProductID from COMM_Products where ProductCode = 'NE14_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 0.00)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 0.00)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'HPCPRA1051_22D'

select @Product = ProductID from COMM_Products where ProductCode = 'MR36_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 151.20)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 151.20)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR37_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 302.40)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 302.40)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR38_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 453.60)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 453.60)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR39_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 604.80)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 604.80)
END

select @Product = ProductID from COMM_Products where ProductCode = 'NE14_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 0.00)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 0.00)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'HPCPRI202_22D'

select @Product = ProductID from COMM_Products where ProductCode = 'MR37_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 151.20)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 151.20)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR39_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 453.60)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 453.60)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR56_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 756.00)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 756.00)
END

select @Product = ProductID from COMM_Products where ProductCode = 'NE14_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 0.00)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 0.00)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'HPCPRA1041_22D'

select @Product = ProductID from COMM_Products where ProductCode = 'NE14_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 0.00)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 0.00)
END

GO