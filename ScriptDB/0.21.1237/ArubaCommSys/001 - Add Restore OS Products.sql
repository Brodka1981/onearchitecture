use ArubaCommSys

declare @PriceListId int
select @PriceListId = COMM_PriceLists.PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22B'

insert into COMM_PriceListElements
([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
select COMM_PriceListElements.[Price]
      ,COMM_PriceListElements.[MaxDurationPeriods]
      ,COMM_PriceListElements.[DurationPeriods]
      ,COMM_PriceListElements.[PeriodTypeID]
      ,COMM_PriceListElements.[PricingTypeID]
      ,COMM_PriceListElements.[ProductID]
      ,COMM_PriceListElements.[StatusID]
      ,@PriceListId [PriceListID]
      ,COMM_PriceListElements.[CreatedOnUtc]
      ,COMM_PriceListElements.[CreatedBy]
      ,COMM_PriceListElements.[ModifyOnUtc]
      ,COMM_PriceListElements.[ModifiedBy]
      ,COMM_PriceListElements.[ModifierCallback]
      ,COMM_PriceListElements.[ValidityBeginUtc]
      ,COMM_PriceListElements.[ValidityEndUtc] 
  from COMM_PriceListElements 
  inner join COMM_Products on COMM_PriceListElements.ProductID = COMM_Products.ProductID
  inner join COMM_PriceLists on COMM_PriceLists.PriceListID = COMM_PriceListElements.PriceListID
 where ProductCode in ('RCI1','RCI2')
   and PriceListCode = 'DCSERVICE_22A'
   and not exists (select 1 from COMM_PriceListElements ple where ple.PriceListID = @PriceListId and ple.ProductID = COMM_PriceListElements.[ProductID])

