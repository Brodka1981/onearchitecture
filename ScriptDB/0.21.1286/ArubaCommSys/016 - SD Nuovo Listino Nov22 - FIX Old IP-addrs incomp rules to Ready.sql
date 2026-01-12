use ArubaCommSys

--Begin Transaction 

print '--------------------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------------------'
print '-- FIX DELLE REG DI INCOMP TRA I VECCHI INDIRIZZI IP LE OFFERTE E I NUOVI SERVER DEDICATI --'
print '--------------------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------------------'

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50)
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		--	 
	VALUES 	
			('IP_1'	  ),
			('IP_2'	  ),
			('IP_3'	  ),
			('IP_4'	  ),
			('IP1_19A')
																																			

	print 'inzializzata tabella temporanea degli ind ip di cui rimuovere le regole di incompatibilità'

DECLARE @OfferteCategoryId INT
SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1

declare @NewPriceListId INT = NULL 
select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'

--recupero gli id dei server sui quali rimuovere le incompatibilità degli indirizzi ip vecchi
DECLARE @22DServerProductsId nvarchar(500) 
select @22DServerProductsId  = STUFF((select ',' + CAST(ProductID AS nvarchar(10)) 
  from dbo.COMM_Products
 where ProductCode in ('AVI101_22D', 'AVI102_22D','AVI103_22D','PRI101_22D','PRI102_22D','PRA103_22D','STI101_22D','STI102_22D')
   FOR XML PATH('')), 1, 1,'')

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
		declare @FoundProductIds nvarchar(500)
		SET @FoundProductIds = NULL
		select @FoundProductIds = STUFF((select ',' + CAST(ProductID AS nvarchar(10)) from COMM_Products where ProductCode = @IpAddrProductCode FOR XML PATH('')), 1, 1,'')
		if @FoundProductIds is not null
		begin
		
			print 'Productid trovati: ' + @FoundProductIds

			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			--CANCELLA INCOMPATIBILITA 
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			print CHAR(13) + CHAR(13)
			print 'RIMOZIONE INCOMPATIBILITA'' TRA GLI IP E LA CAT DELLE OFFERTE E I NUOVI SERVER ' 
			print '-------------------------------------------------------------------------------'

			declare @incompFound int
			set @incompFound = null
			declare @SQL1CHECK NVARCHAR(1000) = 'select @incompFound_ = 1 from COMM_CatalogRules where ProductAID in (' + @FoundProductIds + ') and CatalogRuleTypeId=3 and (ProductCategoryBID = ' + CAST(@OfferteCategoryId AS nvarchar(10)) + ' or ProductBID in (' + @22DServerProductsId + '))'
			exec sp_executesql @SQL1CHECK, N'@incompFound_ int OUTPUT', @incompFound_ = @incompFound OUTPUT

			if @incompFound = 1
			begin
				declare @SQL1 NVARCHAR(1000) = 'delete from COMM_CatalogRules where ProductAID in (' + @FoundProductIds + ') and CatalogRuleTypeId=3 and (ProductCategoryBID = ' + CAST(@OfferteCategoryId  AS nvarchar(10)) + ' or ProductBID in (' + @22DServerProductsId + '))'
				exec sp_executesql @SQL1
				print 'Rimossa incompatibilità'
			end
			else
			begin
				print 'Nessuna operazione eseguita'
			end
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			--CANCELLA DALLA PRICELISTELEM 
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			print CHAR(13) + CHAR(13) 
			print 'RIMOZIONE DEGLI IP DAL LISTINO DCSERVICE_22D IN PRICELIST-ELEMENTS '
			print '-------------------------------------------------------------------'

			declare @pleFound int
			set @pleFound = null
			declare @SQL3CHECK NVARCHAR(1000) = 'select @pleFound_ = 1 from COMM_PriceListElements where ProductID in (' + @FoundProductIds + ') and PriceListId = ' + CAST(@NewPriceListId AS nvarchar(10))
			exec sp_executesql @SQL3CHECK, N'@pleFound_ int OUTPUT', @pleFound_ = @pleFound OUTPUT

			if @pleFound = 1
			begin	
				declare @SQL3 NVARCHAR(1000) = 'DELETE FROM [dbo].[COMM_PriceListElements] WHERE ProductID in (' + @FoundProductIds + ')  and PriceListId = ' + CAST(@NewPriceListId AS nvarchar(10))
				exec sp_executesql @SQL3
				print 'Rimossi prodotti dalla pricelistelements'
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