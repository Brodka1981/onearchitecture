use ArubaCommSys

begin tran

declare @PriceListId int
select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = 'SUB-CONSERVATION-2016'

DECLARE @PeriodTypeId INT;
SELECT @PeriodTypeId = PeriodtypeId FROM [dbo].COMM_PeriodTypes WHERE Description = 'anno/i'

--------------------------------- PriceListElements ------------------------------------

declare @ProductCode varchar(50)
declare @ProductId int 
declare @ProductCategoryCode varchar(50)
declare @ProductCategoryId int 
declare @ProductPrice decimal(18,2)
declare @PriceListElementId int
declare @PricingTypeId int

----------------------
---- RENEW BUNDLE ----
----------------------

-- SUB-CONSERVATION

set @ProductCode = 'SUB-CONSERVATION'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 0
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end

-- STORAGE-GB-NV

set @ProductCode = 'STORAGE-GB-NV'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 25
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end

-- SUB-CONSERVATION_N_USER-NV

set @ProductCode = 'SUB-CONSERVATION_N_USER-NV'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 0
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end

-- SUB-CONSERVATION_N_ARCHIVE-NV

set @ProductCode = 'SUB-CONSERVATION_N_ARCHIVE-NV'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 0
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end

-- STORAGE-GB

set @ProductCode = 'STORAGE-GB'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 25
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end


-----------------
---- UPGRADE ----
-----------------

-- STORAGE-GB

set @ProductCode = 'STORAGE-GB'
set @ProductId = 0
set @PricingTypeId = 4
set @ProductPrice = 25
set @PriceListElementId = null

select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductId and PricingTypeId = @PricingTypeId

if @PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductPrice
	 where PriceListElementId = @PriceListElementId
end

commit 