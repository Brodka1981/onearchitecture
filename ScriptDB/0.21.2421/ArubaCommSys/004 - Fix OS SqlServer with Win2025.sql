use ArubaCommSys

declare @ProductACode varchar(50) 
declare @ProductBCode varchar(50) 
declare @ProductAId int
declare @ProductBId int
declare @BrandId int
select @BrandId = BrandId from COMM_Brands where BrandCode = 'ARUBA'

--SQL Server 2016 Web
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB4_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end

--SQL Server 2016 Standard
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB5_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end

--SQL Server 2016 Enterprise
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB6_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end

--SQL Server 2017 Web
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB7_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end

--SQL Server 2017 Standard
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB8_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end

--SQL Server 2017 Enterprise
set @ProductACode = 'OSW15_22D'
set @ProductBCode = 'DB9_19A'
select @ProductAId = ProductId from COMM_Products where ProductCode = @ProductACode
select @ProductBId = ProductId from COMM_Products where ProductCode = @ProductBCode

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = 3)
begin

    INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAId,@ProductBId,3,@BrandId,null,null,null,null,null,0)

end