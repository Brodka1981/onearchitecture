USE ArubaCommSys

SET XACT_ABORT ON
BEGIN TRANSACTION

DECLARE @BrandID INT;
SELECT @BrandID = BrandId 
FROM [dbo].[COMM_Brands] 
WHERE Name = 'Aruba' AND OwnerSubjectID = 1

DECLARE @BaseConfigurationID INT;
SELECT @BaseConfigurationID = BaseConfigurationID
FROM [dbo].[COMM_BaseConfigurations]
WHERE BrandID = @BrandID AND MainProductCode = 'CLDPRV'

DECLARE @ProducID INT;
SELECT @ProducID = ProductID 
FROM [dbo].[COMM_Products]  
WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1

UPDATE [dbo].[COMM_BaseConfigurationsProducts]
SET Quantity = 4
WHERE ProductID = @ProducID AND BaseConfigurationID = @BaseConfigurationID

COMMIT