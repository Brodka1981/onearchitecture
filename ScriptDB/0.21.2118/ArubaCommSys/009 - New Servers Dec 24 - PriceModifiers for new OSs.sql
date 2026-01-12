Use ArubaCommSys
GO

DECLARE @oldOS int
DECLARE @newOS int
DECLARE @BrandId int
DECLARE @PriceListId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW12_22D'
select @oldOS = ProductID from COMM_Products where ProductCode = 'OSW5_19A'

INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
SELECT @BrandId, @PriceListId, @newOS, 2, 0.00, PMR.CustomModifier 
FROM COMM_PriceModifierRules PMR 
WHERE PMR.ProductID = @oldOS and PMR.PriceListID = @PriceListId
and NOT EXISTS(select 1 FROM COMM_PriceModifierRules where PriceListID = @PriceListId and ProductID = @newOS)

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW13_22D'
select @oldOS = ProductID from COMM_Products where ProductCode = 'OSW5_19A'

INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
SELECT @BrandId, @PriceListId, @newOS, 2, 0.00, PMR.CustomModifier 
FROM COMM_PriceModifierRules PMR 
WHERE PMR.ProductID = @oldOS and PMR.PriceListID = @PriceListId
and NOT EXISTS(select 1 FROM COMM_PriceModifierRules where PriceListID = @PriceListId and ProductID = @newOS)

GO
