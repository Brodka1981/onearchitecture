use ArubaCommSys

declare @NewPriceListCode varchar(50) = 'DCSERVICE_22A'
declare @OldPriceListCode varchar(50) = 'DCSERVICE_21B'

-- Ricopio nuovo listino
declare @OldPriceListId int
select @OldPriceListId = PriceListId from COMM_PriceLists where PriceListCode = @OldPriceListCode
declare @NewPriceListId int
select @NewPriceListId = PriceListId from COMM_PriceLists where PriceListCode = @NewPriceListCode

if @NewPriceListId is null 
begin
	INSERT INTO [dbo].[COMM_PriceLists]
			   ([PriceListCode]
			   ,[Name]
			   ,[CurrencyID]
			   ,[BrandID]
			   ,[CompanyID]
			   ,[CreatedOnUtc]
			   ,[CreatedBy]
			   ,[ModifyOnUtc]
			   ,[ModifiedBy]
			   ,[ValidityBeginUtc]
			   ,[ProductCategoryID])     
	select @NewPriceListCode [PriceListCode]
		   ,@NewPriceListCode [Name]
		   ,[CurrencyID]
		   ,[BrandID]
		   ,[CompanyID]
		   ,GETUTCDATE() [CreatedOnUtc]
		   ,'system' [CreatedBy]
		   ,[ModifyOnUtc]
		   ,[ModifiedBy]
		   ,GETUTCDATE() [ValidityBeginUtc]
		   ,[ProductCategoryID] 
	  from COMM_PriceLists 
	  where PriceListCode = @OldPriceListCode
    
	set @NewPriceListId = SCOPE_IDENTITY()

end




INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
  select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = @OldPriceListId
  and (ValidityEndUtc is null or ValidityEndUtc > GETUTCDATE())
  and PricingTypeID in (1,2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID not in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('CP1_19A','CP2_19A','CP3_19A','CP4_19A','CP5_19A','CP6_19A','CP7_19A'))

delete COMM_PriceListElements
where PriceListId=@NewPriceListId
and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('CPNV13_19A','CPNV14_19A','CPNV15_19A'))

delete COMM_PriceListElements
where PriceListId=@NewPriceListId
and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('DI5_19A','DI7_19A'))


insert into [COMM_PriceModifierRules]
(      [BrandID]
      ,[CustomerID]
      ,[PriceListID]
      ,[ProductID]
      ,[CategoryID]
      ,[ParentProductID]
      ,[ParentCategoryID]
      ,[ProvisioningParameterName]
      ,[ProvisioningParameterValueExpression]
      ,[PricingTypeID]
      ,[DiscountRate]
      ,[Price]
      ,[CustomModifier]
      ,[FromQuantity])
SELECT [BrandID]
      ,[CustomerID]
      ,@NewPriceListId [PriceListID]
      ,[ProductID]
      ,[CategoryID]
      ,[ParentProductID]
      ,[ParentCategoryID]
      ,[ProvisioningParameterName]
      ,[ProvisioningParameterValueExpression]
      ,[PricingTypeID]
      ,[DiscountRate]
      ,[Price]
      ,[CustomModifier]
      ,[FromQuantity]
  FROM [ArubaCommSys].[dbo].[COMM_PriceModifierRules]
  where PriceListID = @OldPriceListId
  and not exists (select 1 from [COMM_PriceModifierRules] pmr where pmr.ProductID = [COMM_PriceModifierRules].ProductID and pmr.PriceListID = @NewPriceListId)
  and ProductID not in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('CP1_19A','CP2_19A','CP3_19A','CP4_19A','CP5_19A','CP6_19A','CP7_19A'))