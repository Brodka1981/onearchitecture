use ArubaCommSys

begin tran

declare @PriceListId int
select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = 'SPID-2017'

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


-- SPID_IDENTITY_INDIVIDUAL

set @ProductCode = 'SPID_IDENTITY_INDIVIDUAL'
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

-- SPID_IDENTITY_LEGAL

set @ProductCode = 'SPID_IDENTITY_LEGAL'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 35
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

-- SPID_OTP_MOBILE

set @ProductCode = 'SPID_OTP_MOBILE'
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

-- SPID_OTP_DISPLAY

set @ProductCode = 'SPID_OTP_DISPLAY'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 10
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

-- SPID_OTP_USB

set @ProductCode = 'SPID_OTP_USB'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 15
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

-- SPID_OTP_DISPLAY_CARD

set @ProductCode = 'SPID_OTP_DISPLAY_CARD'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 10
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


-- SPID_L3_ASSOCIATION

set @ProductCode = 'SPID_L3_ASSOCIATION'
set @ProductId = 0
set @PricingTypeId = 3
set @ProductPrice = 14.90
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

COMMIT