USE ArubaCommSys
GO

DECLARE @DiskID int
DECLARE @PriceList int
DECLARE @NewPriceList int
DECLARE @ServerCategory int
DECLARE @BrandId int

select @DiskID = ProductID from COMM_Products where ProductCode = 'DI57_22D'
select @PriceList = PriceListID from COMM_PriceLists where PriceListCode = 'Default2017_A'
select @NewPriceList = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ServerCategory = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'SERVER'
SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'

insert into COMM_PriceListElements(Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID)
select PLE.Price, PLE.MaxDurationPeriods, PLE.DurationPeriods, PLE.PeriodTypeID, PLE.PricingTypeID, @DiskID, PLE.StatusID, @NewPriceList from COMM_PriceListElements PLE where PLE.ProductID = @DiskID and PLE.PriceListID = @PriceList
AND NOT EXISTS (Select 1 from COMM_PriceListElements where ProductID = @DiskID and PriceListID = @NewPriceList)

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @DiskID, XYZ.ProductID, 3, @BrandId, null, null,null,null,null,0
FROM (
	select distinct P.ProductID
	from COMM_Products P
	inner join COMM_ProductCategories PC on PC.ProductCategoryID = P.ProductCategoryID
	inner join COMM_PriceListElements PLE on PLE.ProductID = P.ProductID
	where (P.ProductCategoryID = @ServerCategory or PC.ParentCategoryID = @ServerCategory)
	and PLE.PriceListID = @NewPriceList
	and P.ProductCode not in (
	'AVI101_22D'
	,'AVI1021_22D'
	,'AVI103_22D'
	,'PRI101_22D'
	,'PRI1021_22D'
	,'PRA1031_22D'
	,'PRA1034_22D'
	,'STI1011_22D'
	,'STI1021_22D'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @DiskID and ProductBID = XYZ.ProductID and CatalogRuleTypeID = 3)
GO
