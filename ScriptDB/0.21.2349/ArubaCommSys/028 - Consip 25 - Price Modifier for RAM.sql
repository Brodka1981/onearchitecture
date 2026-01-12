Use ArubaCommSys
GO

DECLARE @Product int
DECLARE @Parent int
DECLARE @BrandId int
DECLARE @PriceListId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'

select @Product = ProductID from COMM_Products where ProductCode = 'MR3_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 127.44)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 127.44)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 127.44)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 127.44)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR4_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 212.40)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 212.40)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 212.40)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 212.40)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR5_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 297.36)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 297.36)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 297.36)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 297.36)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR6_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 467.28)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 467.28)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 467.28)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 467.28)
END

select @Product = ProductID from COMM_Products where ProductCode = 'MR7_C25'
select @Parent = ProductID from COMM_Products where ProductCode = 'SR20H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 637.20)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 637.20)
END

select @Parent = ProductID from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 2, 637.20)
END

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where PricelistId = @PriceListId and ProductID = @Product and ParentProductID = @Parent and PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules (BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES(@BrandId, @PriceListId, @Product, @Parent, 3, 637.20)
END

GO
