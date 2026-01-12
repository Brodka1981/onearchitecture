use ArubaCommSys

--Begin Transaction 

declare @BrandId int = NULL
declare @CompanyId int = NULL

select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @CompanyId = SubjectId from [CUST_Subjects] where [SubjectCode]='ARUBA'

declare @NewFamilyCategoryCode nvarchar(50) = 'VDS-OPENSTACK'
declare @NewFamilyAddonCategoryCode nvarchar(50) = 'VDS-OPENSTACK-SIZE'

declare @InsertedRows int = 0;
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO NUOVA CATEGORIA SERVER 'VRTDSRV'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'INSERIMENTO NUOVA CATEGORIA SERVER ''' + @NewFamilyCategoryCode + ''''
print '---------------------------------------------------------------------'

declare @ProductCategoryIdServer int
select @ProductCategoryIdServer = ProductCategoryId from COMM_productCategories where productCategoryCode = 'SERVER'

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = @NewFamilyCategoryCode)
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   (@NewFamilyCategoryCode,'Virtual Dedicated Server (VDS) - OpenStack',@ProductCategoryIdServer,@CompanyId)
	SELECT @InsertedRows=@@ROWCOUNT
end

if @InsertedRows > 0 
begin
	print 'inserita famiglia ' + @NewFamilyCategoryCode
end
else
begin
	print 'nessuna operazione eseguita'
end

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO NUOVA CATEGORIA SERVER 'VRTDS-SIZE' per rappresentare la taglia dei server dedicati virtuali
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

print CHAR(13) + CHAR(13) 
print 'INSERIMENTO NUOVA CATEGORIA SERVER ''' + @NewFamilyAddonCategoryCode + ''''
print '--------------------------------------------------------------------------'

SET @ProductCategoryIdServer = NULL
select @ProductCategoryIdServer = ProductCategoryId from COMM_productCategories where productCategoryCode = @NewFamilyCategoryCode

SET @InsertedRows = 0

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = @NewFamilyAddonCategoryCode)
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   (@NewFamilyAddonCategoryCode,'Taglia dei Virtual Dedicated Server - OpenStack',@ProductCategoryIdServer,@CompanyId)
	SELECT @InsertedRows=@@ROWCOUNT
end

if @InsertedRows > 0 
begin
	print 'inserita categoria taglia ' + @NewFamilyAddonCategoryCode
end
else
begin
	print 'nessuna operazione eseguita'
end


--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO CATEGORIE DI PRODOTTI COME ADDON DELLA NUOVA FAMIGLIA 'VRTDSRV'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

print CHAR(13) + CHAR(13) 
print 'INSERIMENTO CATEGORIE DI PRODOTTI COME ADDON DELLA NUOVA FAMIGLIA ''' + @NewFamilyCategoryCode + ''''
print '----------------------------------------------------------------------------------------------------'


declare @NewFamilyCategoryId int
select @NewFamilyCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewFamilyCategoryCode

declare @temp as table (
	[ProductAID] [int] ,
	[ProductBID] [int] ,
	[CatalogRuleTypeID] [int] ,
	[BrandID] [int] ,
	[ProductCategoryAID] [int] ,
	[ProductCategoryBID] [int] ,
	[MinQuantity] [int] ,
	[MaxQuantity] [int] ,
	[ApplicabilityVerifier] [nvarchar](256) ,
	[Locked] [bit] )

insert into @temp select [ProductAID]
        ,[ProductBID]
        ,[CatalogRuleTypeID]
        ,[BrandID]
        ,[ProductCategoryAID]
        ,@NewFamilyCategoryId [ProductCategoryBID]
        ,[MinQuantity]
        ,[MaxQuantity]
        ,[ApplicabilityVerifier]
        ,[Locked] 
  from COMM_CatalogRules 
  inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_CatalogRules.ProductCategoryAID
 where ProductCategoryBID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'STANDARD')
   and ProductCategoryCode in ('OS','BK','BKA','BANDE','DB')
union 
 select NULL,
        NULL,
		2 			[CatalogRuleTypeID],
		@BrandId 	[BrandID],
		(select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewFamilyAddonCategoryCode) [ProductCategoryAID]
        ,@NewFamilyCategoryId [ProductCategoryBID]
        ,1 			[MinQuantity]
        ,1 			[MaxQuantity]
        ,NULL 		[ApplicabilityVerifier]
        ,0 			[Locked] 
--print 'inserimento in tabella temporanea degli addon'

--log
SET @InsertedRows = 0
SET @InsertedRows = (select count(*) from @temp where not exists (select 1 from COMM_CatalogRules a where a.ProductCategoryBId = @NewFamilyCategoryId and a.ProductCategoryAId = ProductCategoryAId))
--log

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
(
   select * from @temp 
   where not exists (select 1 from COMM_CatalogRules a where a.ProductCategoryBId = @NewFamilyCategoryId and a.ProductCategoryAId = ProductCategoryAId)
)

print 'addon inseriti: ' + cast(@InsertedRows  as nvarchar(50))
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--Rollback