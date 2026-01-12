  USE ArubaCommSys
  GO

--Begin Transaction 

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INCOMPATIBILITA TRA UBUNTU 22 E I SERVER DELLA FAMIGLIA VDS
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
declare @Ubuntu22ProductId int = NULL
select @Ubuntu22ProductId = ProductID from comm_products where productcode = 'OS7_22D'

declare @VDSCAtegoryId int = NULL 
SELECT @VDSCAtegoryId = ProductCategoryID FROM COMM_ProductCategories where ProductCategoryCode = 'VDS-OPENSTACK'

declare @BrandId int = 0
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

if not exists(select 1 from COMM_CatalogRules where ProductAID = @Ubuntu22ProductId AND ProductCategoryBID = @VDSCAtegoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
begin
	insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
	values (3, @BrandId, @Ubuntu22ProductId, @VDSCAtegoryId, 0)
	print 'Inserita incompatibilità'
end
else
begin
	print 'Nessuna operazione eseguita'
end
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--Rollback