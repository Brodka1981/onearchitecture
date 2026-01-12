USE ArubaCommSys
GO

DECLARE @Product int
DECLARE @Pricelist int
DECLARE @OldPricelist int

Select @Product = ProductId from COMM_Products where ProductCode = 'TS1'
select @OldPricelist = PriceListId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @Pricelist = PricelistId from COMM_Pricelists where PriceListCode = 'CLOUDDCS_CONSIP25'

insert into COMM_PriceListElements (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
	select PLE.Price, PLE.MaxDurationPeriods, PLE.DurationPeriods, PLE.PeriodTypeID, PLE.PricingTypeID, @Product, PLE.StatusID, @Pricelist, GETUTCDATE(), 'system' 
	from COMM_PriceListElements PLE where PLE.PriceListID = @OldPricelist and PLE.ProductID = @Product
		and not exists(select 1 from COMM_PriceListElements where ProductID = @Product and PriceListID = @Pricelist)

Select @Product = ProductId from COMM_Products where ProductCode = 'RCI1'

insert into COMM_PriceListElements (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
	select PLE.Price, PLE.MaxDurationPeriods, PLE.DurationPeriods, PLE.PeriodTypeID, PLE.PricingTypeID, @Product, PLE.StatusID, @Pricelist, GETUTCDATE(), 'system' 
	from COMM_PriceListElements PLE where PLE.PriceListID = @OldPricelist and PLE.ProductID = @Product
		and not exists(select 1 from COMM_PriceListElements where ProductID = @Product and PriceListID = @Pricelist)

Select @Product = ProductId from COMM_Products where ProductCode = 'RCI2'

insert into COMM_PriceListElements (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
	select PLE.Price, PLE.MaxDurationPeriods, PLE.DurationPeriods, PLE.PeriodTypeID, PLE.PricingTypeID, @Product, PLE.StatusID, @Pricelist, GETUTCDATE(), 'system' 
	from COMM_PriceListElements PLE where PLE.PriceListID = @OldPricelist and PLE.ProductID = @Product
		and not exists(select 1 from COMM_PriceListElements where ProductID = @Product and PriceListID = @Pricelist)

GO