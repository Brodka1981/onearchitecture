
USE [ArubaCommSys]
GO

-- DISABILITAZIONE SO non più supportati:
-- Linux CentOS 7.9 64bit(OS1_22B)
-- Linux CentOS 7.9 64bit(VDSOS1_22D)
-- PROXMOX VE 7
-- nella pricelistelements 
-- 1) si aggiunge la corrisponte riga PricingTypeID = 3 con la data di inizio uguale a quella corrente
-- 2) si aggiorna la corrisponte riga PricingTypeID = 2 con la data di fine uguale a quella corrente
-- in modo da disabilitare il SO per i nuovi acquisti lasciando però la possibilità di rinnovo


begin transaction

declare @ProductID int
declare @pricelistId int
select @pricelistId = PriceListID from COMM_priceLists where PriceListCode = 'DCSERVICE_22D'


-- DISABILITAZIONE Linux CentOS 7.9 64bit (OS1_22B)
print 'DISABILITAZIONE Linux CentOS 7.9 64bit (OS1_22B)'
select @ProductID = ProductId from COMM_Products where ProductCode = 'OS1_22B'


insert into COMM_PriceListElements
(
	[Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],
	[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]
)
select 
	ple.Price,ple.MaxDurationPeriods,ple.[DurationPeriods],ple.[PeriodTypeID],3 [PricingTypeID],ple.[ProductID],ple.[StatusID],ple.[PriceListID],
	GETUTCDATE() [CreatedOnUtc],ple.[CreatedBy],ple.[ModifyOnUtc],ple.[ModifiedBy],ple.[ModifierCallback],GETUTCDATE() [ValidityBeginUtc], null [ValidityEndUtc]
from COMM_PriceListElements ple
where ple.ProductID = @ProductID 
	and ple.PricingTypeID = 2
	and ple.PriceListID = @pricelistId
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = @ProductID and ple.PriceListId = @pricelistId and ple.PricingTypeID = 3)

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and PriceListID = @pricelistId
	



-- DISABILITAZIONE Linux CentOS 7.9 64bit (VDSOS1_22D)
print 'DISABILITAZIONE Linux CentOS 7.9 64bit (VDSOS1_22D)'
select @ProductID = ProductId from COMM_Products where ProductCode = 'VDSOS1_22D'

insert into COMM_PriceListElements
(
	[Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],
	[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]
)
select 
	ple.Price,ple.MaxDurationPeriods,ple.[DurationPeriods],ple.[PeriodTypeID],3 [PricingTypeID],ple.[ProductID],ple.[StatusID],ple.[PriceListID],
	GETUTCDATE() [CreatedOnUtc],ple.[CreatedBy],ple.[ModifyOnUtc],ple.[ModifiedBy],ple.[ModifierCallback],GETUTCDATE() [ValidityBeginUtc], null [ValidityEndUtc]
from COMM_PriceListElements ple
where ple.ProductID = @ProductID 
	and ple.PricingTypeID = 2
	and ple.PriceListID = @pricelistId
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = @ProductID and ple.PriceListId = @pricelistId and ple.PricingTypeID = 3)

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and PriceListID = @pricelistId
	


-- DISABILITAZIONE PROXMOX VE 7 (OS8_22D)
print 'DISABILITAZIONE PROXMOX VE 7'
select @ProductID = ProductId from COMM_Products where ProductCode = 'OS8_22D'

insert into COMM_PriceListElements
(
	[Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],
	[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]
)
select 
	ple.Price,ple.MaxDurationPeriods,ple.[DurationPeriods],ple.[PeriodTypeID],3 [PricingTypeID],ple.[ProductID],ple.[StatusID],ple.[PriceListID],
	GETUTCDATE() [CreatedOnUtc],ple.[CreatedBy],ple.[ModifyOnUtc],ple.[ModifiedBy],ple.[ModifierCallback],GETUTCDATE() [ValidityBeginUtc], null [ValidityEndUtc]
from COMM_PriceListElements ple
where ple.ProductID = @ProductID 
	and ple.PricingTypeID = 2
	and ple.PriceListID = @pricelistId
	and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = @ProductID and ple.PriceListId = @pricelistId and ple.PricingTypeID = 3)

UPDATE COMM_priceListElements  SET ValidityEndUtc = GETUTCDATE()
WHERE productId = @ProductID
	and PricingTypeID = 2
	and PriceListID = @pricelistId
	

commit