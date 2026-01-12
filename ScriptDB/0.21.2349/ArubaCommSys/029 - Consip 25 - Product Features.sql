Use ArubaCommSys
GO

DECLARE @Server int

DECLARE @PriceListId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DEFAULT_LOCATION', 'Location da preselezionare', 'LOC2_C25', 10 
From COMM_Products P 
where P.ProductCode in ('SR3H_C25', 'SR9H_C25', 'SR10H_C25', 'SR11H_C25', 'SR12H_C25', 'SR17H_C25', 'SR18H_C25', 'SR13H_C25', 'SR14H_C25', 'SR15H_C25', 'SR16H_C25', 'SR4H_C25')
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DEFAULT_LOCATION')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DEFAULT_LOCATION', 'Location da preselezionare', 'LOC1_C25', 10 
From COMM_Products P 
where P.ProductCode in ('SR19H_C25', 'SR110H_C25', 'SR111H_C25')
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DEFAULT_LOCATION')


--SWAAS --> MAX_AVAILABLE_SW
Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_AVAILABLE_SW', 'NUMERO MASSIMO DI SWITCH DISPONIBILI', '1', 10 
From COMM_Products P 
where P.ProductCode = 'SW3_C25'
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_AVAILABLE_SW')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_AVAILABLE_SW', 'NUMERO MASSIMO DI SWITCH DISPONIBILI', '3', 10 
From COMM_Products P 
where P.ProductCode = 'SW4_C25'
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_AVAILABLE_SW')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_AVAILABLE_SW', 'NUMERO MASSIMO DI SWITCH DISPONIBILI', '5', 10 
From COMM_Products P 
where P.ProductCode = 'SW5_C25'
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_AVAILABLE_SW')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_AVAILABLE_SW', 'NUMERO MASSIMO DI SWITCH DISPONIBILI', '10', 10 
From COMM_Products P 
where P.ProductCode = 'SW6_C25'
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_AVAILABLE_SW')

GO
