use ArubaCommSys

declare @NewMaxQuantityGBStorage int = 19
declare @Root_ProductCode varchar(50) = 'SUB-CONSERVATION'
declare @ProductStorageGBCode varchar(50) = 'STORAGE-GB'

--Root product
declare @Root_ProductId int
select @Root_ProductId = ProductId from COMM_Products where ProductCode = @Root_ProductCode

--GB Storage 
declare @ProductStorageGBId int
select @ProductStorageGBId = ProductId from COMM_Products where ProductCode = @ProductStorageGBCode

--GB Storage
UPDATE [COMM_CatalogRules] 
   SET MaxQuantity = @NewMaxQuantityGBStorage
 WHERE CatalogRuleTypeID = 2 
   AND ProductAID = @Root_ProductId 
   AND ProductBID = @ProductStorageGBId
