print CHAR(13) + CHAR(13) 
print 'RIMOZIONE MAPPING TECHNORAIL DI TIPO 1   '
print '-----------------------------------------'


declare @NewProductCode varchar(50) = 'DI54_22D'
declare @WrongProductTechnorailID int = 6384

declare @NewProductId int = NULL
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

if exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @WrongProductTechnorailID)
begin
	delete from COMM_ProductTechnorailSingleMappings 
	where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @WrongProductTechnorailID
	print 'mapping con articolo 6384 rimosso'
end
else
begin
	print 'nessuna operazione eseguita'
end