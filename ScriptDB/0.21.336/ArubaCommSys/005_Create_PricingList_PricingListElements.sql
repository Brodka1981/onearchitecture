USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRAN

declare @Convention_Code varchar(10) = 'IMPFORUM18'
declare @Convention_id INT
select @Convention_id = ConventionID from COMM_Conventions where ConventionCode = @Convention_Code 


--Recupero della pricelist 
DECLARE @PriceList_id int
select @PriceList_id = PriceListID from COMM_PriceLists where PriceListCode = 'SPID-IMPFORUM18'

IF @PriceList_id IS NULL
BEGIN
    INSERT INTO COMM_PriceLists (
         [PriceListCode]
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
      VALUES (
        'SPID-IMPFORUM18'
        ,'SPID Importazione Forum'
        ,2
        ,2
        ,1
        ,GETUTCDATE()
        ,'system'
        ,null
        ,null
        ,GETUTCDATE()
        ,428
      )

      select @PriceList_id = PriceListID from COMM_PriceLists where PriceListCode = 'SPID-IMPFORUM18'
END

if @PriceList_id is not NULL
BEGIN

    --ASSOCIAZIONE CONVENZIONE PRICELIST
    DECLARE @PL_association int
    select @PL_association = ConventionPriceListID from COMM_ConventionPriceList where PriceListID = @PriceList_id and ConventionID = @Convention_id
    if @PL_association is NULL
    BEGIN
        INSERT INTO COMM_ConventionPriceList ([ConventionID], [PriceListID])
        VALUES
            (@Convention_id, @PriceList_id)
    END


    DECLARE @PeriodTypeId INT;
    SELECT @PeriodTypeId = PeriodtypeId FROM [dbo].COMM_PeriodTypes WHERE Description = 'anno/i'

    -- inserimento pricelistelements
    declare @ProductCode varchar(50)
    declare @ProductId int
    declare @ProductPrice decimal(18,2)
    declare @PriceListElementId int
    declare @PricingTypeId int
    -- SPID_IDENTITY_INDIVIDUAL

    set @ProductCode = 'SPID_IDENTITY_INDIVIDUAL'
    set @ProductId = 0
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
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
    set @PricingTypeId = 2
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
    end
    else
    begin
        update COMM_PriceListElements
        set Price = @ProductPrice
        where PriceListElementId = @PriceListElementId
    end


	-- SPID_SHIPPING_COST
    set @ProductCode = 'SPID_SHIPPING_COST'
    set @ProductId = 0
    set @PricingTypeId = 1
    set @ProductPrice = 0
    set @PriceListElementId = null

    select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
    select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceList_id and ProductId = @ProductId and PricingTypeId = @PricingTypeId

    if @PriceListElementId is null
    begin
        INSERT INTO [dbo].[COMM_PriceListElements] 
            ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
        VALUES
            (@ProductPrice, 1, 1, @PeriodTypeId, @PricingTypeId, @ProductId , 1, @PriceList_id, GETUTCDATE(), 'import', NULL, NULL, NULL)
    end
    else
    begin
        update COMM_PriceListElements
        set Price = @ProductPrice
        where PriceListElementId = @PriceListElementId
    end

END

COMMIT


