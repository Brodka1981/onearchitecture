Use ArubaCommSys
GO

DECLARE @Server int

DECLARE @PriceListId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DEFAULT_LOCATION', 'Location da preselezionare', 'LOC4', 10 
From COMM_Products P 
where P.ProductCode in ('PRI201_22D', 'PRI202_22D')
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DEFAULT_LOCATION')

update COMM_ProductFeatures set Value = 8 
where ProductFeatureCode = 'MIN_NUM_CORE_WIN2016' and ProductID in (select ProductId from COMM_Products where ProductCode in ('AVI201_22D', 'STI201_22D'))

GO

