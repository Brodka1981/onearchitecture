use ArubaCommSys

--begin transaction

print '---------------------------------------------------------------------------------------------------------'
print 'AGGIUNTA INCOMPATIBILITA TRA I PRODOTTI DEI SERVER DEDICATI RISPETTO AL NUOVO PRODOTTO HOUSING DI BASE	'
print '---------------------------------------------------------------------------------------------------------'


declare @NewRootProductId int = 0
select @NewRootProductId = ProductID from comm_products where productcode = 'HOUSING22C'

declare @OldRootProductId int = 0
select @OldRootProductId = ProductID from comm_products where productcode = 'HOUSING'

declare @BrandId int = 0
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

if not exists(select 1 from COMM_CatalogRules where ProductBID = @NewRootProductId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
begin
	insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductBID, Locked)
	select CatalogRuleTypeID, brandid, ProductAID, @NewRootProductId, Locked
	  from comm_catalogrules  
	 where ProductBID = @OldRootProductId
end
else
begin
	print 'Nessuna operaizone eseguita'
end
--rollback