Use ArubaCommSys
GO

DECLARE @Product int
DECLARE @Parent int
DECLARE @BrandId int
DECLARE @PriceListId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

select @Product = ProductID from COMM_Products where ProductCode = 'MR55_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'AVI201_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 52.50)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 52.50)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI201_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 52.50)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 52.50)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR33_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'STI202_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 105.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 105.0)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI203_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 105.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 105.0)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR34_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'STI202_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 175.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 175.0)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI203_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 175.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 175.0)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR35_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'STI202_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 245.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 245.0)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI203_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 245.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 245.0)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR36_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'STI202_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 385.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 385.0)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI203_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 385.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 385.0)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR37_22D'
select @Parent = ProductID from COMM_Products where ProductCode = 'STI202_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 525.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 525.0)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'STI203_22D'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 525.0)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 525.0)
END

GO
