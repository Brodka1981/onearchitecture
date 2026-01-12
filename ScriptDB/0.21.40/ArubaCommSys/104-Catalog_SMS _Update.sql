use ArubaCommSys

DECLARE @ProductCode varchar(50)
DECLARE @ProductID int
DECLARE @Price  DECIMAL(18,2)
DECLARE @PriceListID INT;
set @ProductCode = 'SMS-50000'
DECLARE @PriceListCode as varchar(50) = 'SMS2016_A'
set @Price = 1250.00
DECLARE @BrandID INT;

SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = 'Aruba' AND OwnerSubjectID = 1
SELECT @PriceListID = PriceListID FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = @PriceListCode AND BrandID = @BrandID
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode

update [COMM_PriceListElements] set Price= @Price  WHERE ProductID = @ProductID and PriceListID = @PriceListID


