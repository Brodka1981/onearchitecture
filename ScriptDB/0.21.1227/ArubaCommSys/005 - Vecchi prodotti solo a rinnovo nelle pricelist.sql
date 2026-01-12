use ArubaCommSys

begin tran

declare @SdCategorycodeCode varchar(50) = 'DED-SRV'

DECLARE @PricelistId int
DECLARE @PeriodTypeId int


declare @newid1 int = (select top 1 productid from COMM_products where ProductCode = 'OS1_19A')
declare @newid2 int = (select top 1 productid from COMM_products where ProductCode = 'OS5')
declare @newid3 int = (select top 1 productid from COMM_products where ProductCode = 'OS2_19A')

select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'

DECLARE MY_CURSOR CURSOR 
  LOCAL STATIC READ_ONLY FORWARD_ONLY
FOR 
select distinct PriceListId from COMM_PriceLists where ProductCategoryID = (select top 1 ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @SdCategorycodeCode)
OPEN MY_CURSOR
FETCH NEXT FROM MY_CURSOR INTO @PricelistId
WHILE @@FETCH_STATUS = 0
BEGIN     	

	--Rimettiamo a posto rimettendo solo i pricingType a 2 perchè sotto era stato fatto un errore e non presi tutti i prodotti necessari
	--ripristiniamo essendo questa pratica facoltativa per i SO dato che non puo essere fatto un upgrade

	delete COMM_PriceListElements where pricelistid = @PricelistId and productid = @newid1 and PricingTypeID = 3
	delete COMM_PriceListElements where pricelistid = @PricelistId and productid = @newid2 and PricingTypeID = 3
	delete COMM_PriceListElements where pricelistid = @PricelistId and productid = @newid3 and PricingTypeID = 3

	update COMM_PriceListElements set ValidityEndUtc = null where pricelistid = @PricelistId and productid = @newid1 and PricingTypeID = 2
	update COMM_PriceListElements set ValidityEndUtc = null where pricelistid = @PricelistId and productid = @newid2 and PricingTypeID = 2
	update COMM_PriceListElements set ValidityEndUtc = null where pricelistid = @PricelistId and productid = @newid3 and PricingTypeID = 2

---- cesso i record attuali
--	update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @PricelistId and productid = @newid1 and PricingTypeID = 2
--	update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @PricelistId and productid = @newid2 and PricingTypeID = 2
--	update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @PricelistId and productid = @newid3 and PricingTypeID = 2

---- inserisco records solo per rinnovo
--IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid1 and [PriceListID] = @PricelistId and PricingTypeID = 3)
--BEGIN
--	INSERT INTO [dbo].[COMM_PriceListElements]
--           ([Price]
--           ,[MaxDurationPeriods]
--           ,[DurationPeriods]
--           ,[PeriodTypeID]
--           ,[PricingTypeID]
--           ,[ProductID]
--           ,[StatusID]
--           ,[PriceListID]
--           ,[CreatedOnUtc]
--           ,[CreatedBy])
--     VALUES
--           (0
--           ,12
--           ,1
--           ,15
--           ,3
--           ,@newid1
--           ,1
--           ,@PricelistId
--           ,GETUTCDATE()
--           ,'system')
--END
--IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid2 and [PriceListID] = @PricelistId and PricingTypeID = 3)
--BEGIN
--		INSERT INTO [dbo].[COMM_PriceListElements]
--           ([Price]
--           ,[MaxDurationPeriods]
--           ,[DurationPeriods]
--           ,[PeriodTypeID]
--           ,[PricingTypeID]
--           ,[ProductID]
--           ,[StatusID]
--           ,[PriceListID]
--           ,[CreatedOnUtc]
--           ,[CreatedBy])
--     VALUES
--           (0
--           ,12
--           ,1
--           ,15
--           ,3
--           ,@newid2
--           ,1
--           ,@PricelistId
--           ,GETUTCDATE()
--           ,'system')
--END
--IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid3 and [PriceListID] = @PricelistId and PricingTypeID = 3)
--BEGIN
--			INSERT INTO [dbo].[COMM_PriceListElements]
--           ([Price]
--           ,[MaxDurationPeriods]
--           ,[DurationPeriods]
--           ,[PeriodTypeID]
--           ,[PricingTypeID]
--           ,[ProductID]
--           ,[StatusID]
--           ,[PriceListID]
--           ,[CreatedOnUtc]
--           ,[CreatedBy])
--     VALUES
--           (0
--           ,12
--           ,1
--           ,15
--           ,3
--           ,@newid3
--           ,1
--           ,@PricelistId
--           ,GETUTCDATE()
--           ,'system')
--END
    PRINT @PricelistId
    FETCH NEXT FROM MY_CURSOR INTO @PricelistId
END
CLOSE MY_CURSOR
DEALLOCATE MY_CURSOR

--inserisco record di rinnovo e cesso primo acquisto solo per l'ultima pricelist
declare @LastPriceListId int
select @LastPriceListId = max(PriceListId) from COMM_PriceLists where ProductCategoryID = (select top 1 ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @SdCategorycodeCode)

IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid1 and [PriceListID] = @LastPriceListId and PricingTypeID = 3)
BEGIN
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
           ,[CreatedBy])
     VALUES
           (0
           ,12
           ,1
           ,@PeriodTypeId
           ,3
           ,@newid1
           ,1
           ,@LastPriceListId
           ,GETUTCDATE()
           ,'system')
END
IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid2 and [PriceListID] = @LastPriceListId and PricingTypeID = 3)
BEGIN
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
           ,[CreatedBy])
     VALUES
           (0
           ,12
           ,1
           ,@PeriodTypeId
           ,3
           ,@newid2
           ,1
           ,@LastPriceListId
           ,GETUTCDATE()
           ,'system')
END
IF NOT EXISTS ( select * from [COMM_PriceListElements] where [ProductID] = @newid3 and [PriceListID] = @LastPriceListId and PricingTypeID = 3)
BEGIN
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
           ,[CreatedBy])
     VALUES
           (0
           ,12
           ,1
           ,@PeriodTypeId
           ,3
           ,@newid3
           ,1
           ,@LastPriceListId
           ,GETUTCDATE()
           ,'system')
END

--cesso primo acquisto nell'ultima pricelist (sara attiva solo l'ultima versione)
update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @LastPriceListId and productid = @newid1 and PricingTypeID = 2
update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @LastPriceListId and productid = @newid2 and PricingTypeID = 2
update COMM_PriceListElements set ValidityEndUtc = GETUTCDATE() where pricelistid = @LastPriceListId and productid = @newid3 and PricingTypeID = 2

commit