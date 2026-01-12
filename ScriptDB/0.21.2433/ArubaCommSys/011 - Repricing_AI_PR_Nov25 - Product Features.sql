Use ArubaCommSys
GO

DECLARE @Server int

DECLARE @PriceListId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DEFAULT_LOCATION', 'Location da preselezionare', 'LOC4', 10 
From COMM_Products P 
where P.ProductCode in ('AIA1101_22D', 'PRA1035_22D', 'PRA10316C1_22D', 'PRA1041_22D', 'PRA1051_22D')
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DEFAULT_LOCATION')

GO

