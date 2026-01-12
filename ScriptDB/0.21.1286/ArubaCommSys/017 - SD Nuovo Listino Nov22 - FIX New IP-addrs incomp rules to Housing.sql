use ArubaCommSys

--Begin Transaction 

print '--------------------------------------------------------------------'
print '--------------------------------------------------------------------'
print '-- FIX DELLE REG DI INCOMP TRA I NUOVI INDIRIZZI IP E GLI HOUSING --'
print '--------------------------------------------------------------------'
print '--------------------------------------------------------------------'

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50)
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		--	 
	VALUES 	
			('IP2_22D'	  ),
			('IP_22D_1'	  ),
			('IP_22D_2'	  ),
			('IP_22D_3'	  ),
			('IP_22D_4')
																																			

	print 'inzializzata tabella temporanea degli ind ip di cui rimuovere le regole di incompatibilità verso gli housing'

declare @NewPriceListId INT = NULL 
select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'

--recupero l'id del server housing sui quali rimuovere le incompatibilità degli indirizzi ip nuovi
declare @HousingRootProductId int = 0
select @HousingRootProductId = ProductID from comm_products where productcode = 'HOUSING22C'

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
			print 'RIMOZIONE INCOMPATIBILITA'' TRA I NUOVI INDIRIZZI IP E IL SERVER HOUSING22C ' 
			print '----------------------------------------------------------------------------'

			declare @incompFound int
			set @incompFound = null
			declare @SQL1CHECK NVARCHAR(1000) = 'select @incompFound_ = 1 from COMM_CatalogRules where ProductAID in (' + @FoundProductIds + ') and CatalogRuleTypeId=3 and ProductBID = ' + CAST(@HousingRootProductId AS nvarchar(10))
			exec sp_executesql @SQL1CHECK, N'@incompFound_ int OUTPUT', @incompFound_ = @incompFound OUTPUT

			if @incompFound = 1
			begin
				declare @SQL1 NVARCHAR(1000) = 'delete from COMM_CatalogRules where ProductAID in (' + @FoundProductIds + ') and CatalogRuleTypeId=3 and ProductBID = ' + CAST(@HousingRootProductId AS nvarchar(10))
				exec sp_executesql @SQL1
				print 'Rimossa incompatibilità'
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