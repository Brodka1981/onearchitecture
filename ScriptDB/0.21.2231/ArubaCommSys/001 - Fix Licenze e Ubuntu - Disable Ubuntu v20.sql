use ArubaCommSys

Declare @PricelistID int
Declare @ProductID int

Declare @ProductCode varchar(10)

Set @ProductCode = 'OS2_22B'

insert into COMM_PriceListElements
(
	[Price]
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
	,[ValidityEndUtc]
)
select 
	COMM_PriceListElements.[Price]
	,COMM_PriceListElements.[MaxDurationPeriods]
	,COMM_PriceListElements.[DurationPeriods]
	,COMM_PriceListElements.[PeriodTypeID]
	,3 [PricingTypeID]
	,COMM_PriceListElements.[ProductID]
	,COMM_PriceListElements.[StatusID]
	,COMM_PriceListElements.[PriceListID]
	,GETUTCDATE() [CreatedOnUtc]
	,COMM_PriceListElements.[CreatedBy]
	,COMM_PriceListElements.[ModifyOnUtc]
	,COMM_PriceListElements.[ModifiedBy]
	,COMM_PriceListElements.[ModifierCallback]
	,GETUTCDATE() [ValidityBeginUtc]
	,COMM_PriceListElements.[ValidityEndUtc] 
from COMM_priceLists
	inner join COMM_PriceListElements on COMM_PriceListElements.PriceListId=COMM_priceLists.PriceListId
	inner join COMM_Products on COMM_PriceListElements.ProductId=COMM_Products.ProductId
where productCode= @ProductCode
	and COMM_priceLists.PriceListCode in ('DCSERVICE_22D', 'DCSERVICE_22C')
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @ProductID = ProductId from COMM_Products where ProductCode = @ProductCode

UPDATE COMM_priceListElements SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

Set @ProductCode = 'VDSOS3_22D'

insert into COMM_PriceListElements
(
	[Price]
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
	,[ValidityEndUtc]
)
select 
	COMM_PriceListElements.[Price]
	,COMM_PriceListElements.[MaxDurationPeriods]
	,COMM_PriceListElements.[DurationPeriods]
	,COMM_PriceListElements.[PeriodTypeID]
	,3 [PricingTypeID]
	,COMM_PriceListElements.[ProductID]
	,COMM_PriceListElements.[StatusID]
	,COMM_PriceListElements.[PriceListID]
	,GETUTCDATE() [CreatedOnUtc]
	,COMM_PriceListElements.[CreatedBy]
	,COMM_PriceListElements.[ModifyOnUtc]
	,COMM_PriceListElements.[ModifiedBy]
	,COMM_PriceListElements.[ModifierCallback]
	,GETUTCDATE() [ValidityBeginUtc]
	,COMM_PriceListElements.[ValidityEndUtc] 
from COMM_priceLists
	inner join COMM_PriceListElements on COMM_PriceListElements.PriceListId=COMM_priceLists.PriceListId
	inner join COMM_Products on COMM_PriceListElements.ProductId=COMM_Products.ProductId
where productCode= @ProductCode
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @ProductID = ProductId from COMM_Products where ProductCode = @ProductCode

UPDATE COMM_priceListElements SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

Set @ProductCode = 'OS10_22D'

insert into COMM_PriceListElements
(
	[Price]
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
	,[ValidityEndUtc]
)
select 
	COMM_PriceListElements.[Price]
	,COMM_PriceListElements.[MaxDurationPeriods]
	,COMM_PriceListElements.[DurationPeriods]
	,COMM_PriceListElements.[PeriodTypeID]
	,3 [PricingTypeID]
	,COMM_PriceListElements.[ProductID]
	,COMM_PriceListElements.[StatusID]
	,COMM_PriceListElements.[PriceListID]
	,GETUTCDATE() [CreatedOnUtc]
	,COMM_PriceListElements.[CreatedBy]
	,COMM_PriceListElements.[ModifyOnUtc]
	,COMM_PriceListElements.[ModifiedBy]
	,COMM_PriceListElements.[ModifierCallback]
	,GETUTCDATE() [ValidityBeginUtc]
	,COMM_PriceListElements.[ValidityEndUtc] 
from COMM_priceLists
	inner join COMM_PriceListElements on COMM_PriceListElements.PriceListId=COMM_priceLists.PriceListId
	inner join COMM_Products on COMM_PriceListElements.ProductId=COMM_Products.ProductId
where productCode= @ProductCode
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @ProductID = ProductId from COMM_Products where ProductCode = @ProductCode

UPDATE COMM_priceListElements SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null
