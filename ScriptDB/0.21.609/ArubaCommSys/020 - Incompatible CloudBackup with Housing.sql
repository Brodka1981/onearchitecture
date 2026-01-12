use ArubaCommSys

declare @CatCloudBackupId int 
declare @CatHousingId int 
declare @BrandId int

select @CatCloudBackupId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'CLDBK-SD' 
select @CatHousingId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'HOUSING' 
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

if not exists (select 1 from COMM_CatalogRules where ProductCategoryAID = @CatCloudBackupId and ProductCategoryBID = @CatHousingId and [CatalogRuleTypeID] = 3)
begin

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
     VALUES
           (null
           ,null
           ,3
           ,@BrandId
           ,@CatCloudBackupId
           ,@CatHousingId
           ,null
           ,null
           ,null
           ,0)

end
