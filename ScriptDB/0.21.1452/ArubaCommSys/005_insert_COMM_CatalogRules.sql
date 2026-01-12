USE [ArubaCommSys]


declare 
	@ProductAID			int ,
	@ProductBID			int ,
	@CatalogRuleTypeID	int = 3,
	@BrandID			int ,
	@Locked				bit = 0 ,
	@ProductCode		varchar(50),
	@ProductCategoryBID int


select @BrandID = [BrandId]  FROM [COMM_Brands] where [BrandCode] = 'Aruba'
select @ProductBID = ProductID from COMM_Products where ProductCode ='VDS1_22D'
select @ProductCategoryBID = [ProductCategoryID] from [COMM_ProductCategories] where [ProductCategoryCode] = 'OFFERTE'

DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY 

set @ProductCode = 'OS6_22D' --'Rocky Linux 8'
select @ProductAID = ProductID from COMM_Products where ProductCode =@ProductCode
delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID
if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductBID
		   ,@CatalogRuleTypeID
		   ,@BrandID
		   ,@Locked
		   )
end
if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and [ProductCategoryBID] = @ProductCategoryBID and CatalogRuleTypeID = 2)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductCategoryBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductCategoryBID
		   ,2
		   ,@BrandID
		   ,@Locked
		   )
end	

set @ProductCode = 'OS7_22D' --'Ubuntu 22.04 LTS Server Edition 64bit'
select @ProductAID = ProductID from COMM_Products where ProductCode =@ProductCode
--Inizialmente insertia la regola poi tolta

delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID
delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 2

if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and [ProductCategoryBID] = @ProductCategoryBID and CatalogRuleTypeID = 2)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductCategoryBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductCategoryBID
		   ,2
		   ,@BrandID
		   ,@Locked
		   )
end	




set @ProductCode = 'DB13_22D' --'SQL Server 2022 Web'
select @ProductAID = ProductID from COMM_Products where ProductCode =@ProductCode

delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID

if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductBID
		   ,@CatalogRuleTypeID
		   ,@BrandID
		   ,@Locked
		   )
end	   
if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and [ProductCategoryBID] = @ProductCategoryBID and CatalogRuleTypeID = 2)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductCategoryBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductCategoryBID
		   ,2
		   ,@BrandID
		   ,@Locked
		   )
end	
set @ProductCode = 'DB14_22D' --'SQL Server 2022 Standard'
select @ProductAID = ProductID from COMM_Products where ProductCode =@ProductCode

delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID

if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductBID
		   ,@CatalogRuleTypeID
		   ,@BrandID
		   ,@Locked
		   )
end	   
if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and [ProductCategoryBID] = @ProductCategoryBID and CatalogRuleTypeID = 2)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductCategoryBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductCategoryBID
		   ,2
		   ,@BrandID
		   ,@Locked
		   )
end			  
set @ProductCode = 'DB15_22D' --'SQL Server 2022 Enterprise'
select @ProductAID = ProductID from COMM_Products where ProductCode =@ProductCode

delete from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID

if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = @CatalogRuleTypeID)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductBID
		   ,@CatalogRuleTypeID
		   ,@BrandID
		   ,@Locked
		   )
end	    
if not EXISTS  ( select * from [COMM_CatalogRules] where ProductAID= @ProductAID 
				and [ProductCategoryBID] = @ProductCategoryBID and CatalogRuleTypeID = 2)
begin

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductCategoryBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[Locked])
		   values(
		   @ProductAID
		   ,@ProductCategoryBID
		   ,2
		   ,@BrandID
		   ,@Locked
		   )
end	

		   
COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 
