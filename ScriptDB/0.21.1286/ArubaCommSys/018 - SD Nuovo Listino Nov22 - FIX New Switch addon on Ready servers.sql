use ArubaCommSys

--Begin Transaction 

print '---------------------------------------------------------------------'
print '---------------------------------------------------------------------'
print '-- FIX PER AGGIUNGERE LE REG DI ADDON TRA I NUOVI SWITCH E I READY --'
print '---------------------------------------------------------------------'
print '---------------------------------------------------------------------'

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50)
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		--	 
	VALUES 	
			('SW10_22D'	  ),
			('SW11_22D'	  ),
			('SW12_22D'	  )
																																			

	print 'inzializzata tabella temporanea degli switch da aggiungere comeaddon ai server ready'

declare @NewPriceListId INT = NULL 
select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'

--recupero l'id della categoria dei server ready/offerte
DECLARE @OfferteCategoryId INT
SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1

declare @BrandId int = NULL
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProducts

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @IpAddrProductCode varchar(50) = NULL

		SELECT 
			@IpAddrProductCode 			= ProductCode
		FROM 
			@TblNewProducts 
		WHERE Iterator = @GlobalIterator

		print CHAR(13) + CHAR(13) + CHAR(13) + CHAR(13)
		print '--------------------------------------------------------------------------------------------------------------------------------'
		print 'GESTIONE PRODOTTO ' + @IpAddrProductCode
		print '--------------------------------------------------------------------------------------------------------------------------------'

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--RECUPERA IL PRODUCTID
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		declare @FoundProductId nvarchar(10)
		SET @FoundProductId = NULL
		select @FoundProductId = CAST(ProductID AS nvarchar(10)) from COMM_Products where ProductCode = @IpAddrProductCode
		if @FoundProductId is not null
		begin
		
			print 'Productid trovato: ' + @FoundProductId

			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			--CANCELLA INCOMPATIBILITA 
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			print CHAR(13) + CHAR(13)
			print 'AGGIUNTA ADDON TRA I NUOVI SWITCH E LA CATEGORIA DEI SERVER READY ' 
			print '------------------------------------------------------------------'

			declare @incompFound int
			set @incompFound = null
			declare @SQL1CHECK NVARCHAR(1000) = 'select @incompFound_ = 1 from COMM_CatalogRules where ProductAID in (' + @FoundProductId + ') and CatalogRuleTypeId=2 and ProductCategoryBID = ' + CAST(@OfferteCategoryId AS nvarchar(10))
			exec sp_executesql @SQL1CHECK, N'@incompFound_ int OUTPUT', @incompFound_ = @incompFound OUTPUT

			if @incompFound IS NULL
			begin
				INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
				VALUES(@FoundProductId,2,@BrandId,@OfferteCategoryId,0)
				print 'Aggiunta regola di addon'
			end
			else
			begin
				print 'Nessuna operazione eseguita'
			end
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		end
		ELSE
		begin
			print 'Nessun prodotto presente nel db'
		end
		
			
	SET @GlobalIterator = @GlobalIterator + 1
END                                                          		
--Rollback