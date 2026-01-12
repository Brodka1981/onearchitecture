use ArubaCommSys

-- disabilito primi acquistio da tutte le PLE 
update COMM_PriceListElements
set ValidityEndUtc = GETDATE()
where PriceListElementID in (
select PriceListElementID
  from COMM_Products 
  inner join COMM_PriceListElements on COMM_PriceListElements.ProductID = COMM_Products.ProductID
  inner join COMM_PriceLists on COMM_PriceListElements.PriceListID = COMM_PriceLists.PriceListID
 where COMM_Products.ProductCode in ('CP1_19A','CP2_19A','CP3_19A','CP4_19A','CP5_19A','CP6_19A','CP7_19A')
   and COMM_PriceLists.PriceListCode <> 'DCSERVICE_22A'
   and PricingTypeID = 2
   and ValidityEndUtc is null)  

-- inserisco nuovi record di solo rinnovo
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
select  COMM_PriceListElements.[Price]
		,COMM_PriceListElements.[MaxDurationPeriods]
        ,COMM_PriceListElements.[DurationPeriods]
        ,COMM_PriceListElements.[PeriodTypeID]
        ,3 [PricingTypeID]
        ,COMM_PriceListElements.[ProductID]
        ,COMM_PriceListElements.[StatusID]
        ,COMM_PriceListElements.[PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,COMM_PriceListElements.[ModifyOnUtc]
        ,COMM_PriceListElements.[ModifiedBy]
        ,COMM_PriceListElements.[ModifierCallback]
        ,null [ValidityBeginUtc]
        ,null [ValidityEndUtc]
  from COMM_Products 
  inner join COMM_PriceListElements on COMM_PriceListElements.ProductID = COMM_Products.ProductID
  inner join COMM_PriceLists on COMM_PriceListElements.PriceListID = COMM_PriceLists.PriceListID
 where COMM_Products.ProductCode in ('CP1_19A','CP2_19A','CP3_19A','CP4_19A','CP5_19A','CP6_19A','CP7_19A')
   and COMM_PriceLists.PriceListCode <> 'DCSERVICE_22A'
   and PricingTypeID = 2
   --and ValidityEndUtc is null
   and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = COMM_PriceListElements.PriceListID and ple.PricingTypeID = 3)

