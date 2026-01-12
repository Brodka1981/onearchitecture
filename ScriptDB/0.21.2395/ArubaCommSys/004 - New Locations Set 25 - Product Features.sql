Use ArubaCommSys
GO

DECLARE @Server int

DECLARE @PriceListId int
DECLARE @CategoryId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @CategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'PROFESSIONAL'

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DEFAULT_LOCATION', 'Location da preselezionare', 'LOC4', 10 
From COMM_Products P 
inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
where (P.ProductCategoryID = @CategoryId or P.ProductCode in ('AVI201_22D', 'AVI203_22D'))
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DEFAULT_LOCATION')

GO

