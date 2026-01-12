use ArubaCommSys

Declare @PricelistID int
Declare @ProductID int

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
where productCode= 'AVI102_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'AVI102_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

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
where productCode= 'AVA106_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'AVA106_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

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
where productCode= 'AVA107_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'AVA107_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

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
where productCode= 'PRI102_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'PRI102_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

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
where productCode= 'PRA1032_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'PRA1032_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null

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
where productCode= 'STI102_22D'
	and COMM_priceLists.PriceListCode = 'DCSERVICE_22D'
	and COMM_PriceListElements.PricingTypeID = 2
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListId = COMM_priceLists.PriceListID and ple.PricingTypeID = 3)

select @PricelistID = pricelistId from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'
select @ProductID = ProductId from COMM_Products where ProductCode = 'STI102_22D'

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE pricelistId = @PricelistID
	and productId = @ProductID
	and PricingTypeID = 2
	and ValidityEndUtc is null
