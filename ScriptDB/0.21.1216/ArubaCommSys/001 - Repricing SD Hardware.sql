use ArubaCommSys

--Begin Transaction 
print '---------------------------------'
print 'REPRICING SD HARDWARE JULY 2022  '
print '---------------------------------'

DECLARE @TblNewProductsPrices TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductTechnorailID int,
			OldProductPrice decimal(18,2), 
			NewProductPrice decimal(18,2)
			)

			
	INSERT INTO @TblNewProductsPrices
	--	  technorail-id | old-price | new-price | 
	----------------------------------------------------------------------------------------------
	VALUES 	(	1296	,	 15.00 ,	 19.90 ),
			(	1297	,	 25.00 ,	 29.90 ),
			(	1672	,	 15.00 ,	 19.90 ),
			(	1673	,	 25.00 ,	 29.90 ),
			(	3091	,	 14.90 ,	 19.90 ),
			(	3093	,	 19.90 ,	 25.90 ),
			(	3558	,	 19.00 ,	 25.90 ),
			(	3560	,	 24.00 ,	 30.90 ),
			(	3581	,	 39.00 ,	 46.90 ),
			(	3589	,	 39.00 ,	 46.90 ),
			(	4435	,	 49.00 ,	 56.90 ),
			(	4669	,	 19.00 ,	 25.90 ),
			(	4677	,	 24.00 ,	 30.90 ),
			(	4685	,	 49.00 ,	 59.90 ),
			(	4686	,	 49.00 ,	 59.90 ),
			(	4691	,	 53.00 ,	 63.90 ),
			(	4692	,	 53.00 ,	 63.90 ),
			(	4978	,	 36.90 ,	 45.90 ),
			(	4994	,	 30.90 ,	 39.90 ),
			(	5002	,	 29.90 ,	 36.90 )
             
 	print 'inzializzata tabella temporanea dei nuovi prezzi per i server dedicati da aggiornare in ArubaCommSys'


DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProductsPrices

PRINT CHAR(13) + CHAR(13) 
PRINT '--------------------------------'
PRINT 'AGGIORNAMENTO PRICELIST ELEMENTS'
PRINT '--------------------------------'

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @ProductTechnorailID int 
	declare @OldProductPrice decimal(18,2)
	declare @NewProductPrice decimal(18,2)

		SELECT 
			@ProductTechnorailID=ProductTechnorailID,
			@OldProductPrice=OldProductPrice,
			@NewProductPrice=NewProductPrice
		FROM 
			@TblNewProductsPrices
		WHERE Iterator = @GlobalIterator

		----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRICELISTITEMS 
		----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'Technorail-id: ' + CAST(@ProductTechnorailID AS NVARCHAR(30)) + ' - old-price: ' + CAST(@OldProductPrice AS NVARCHAR(30)) + ' - new price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
		print '------------------------------------------------------------------------------------'

		UPDATE [COMM_PriceListElements]  
		   SET Price = @NewProductPrice
		FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] ple
		  --JOIN comm_products p on p.ProductID = ple.ProductID
		  JOIN COMM_ProductTechnorailSingleMappings ptsm on ptsm.ProductID = ple.ProductID
		  JOIN COMM_ProductTechnorailSingleMappingTypes ptsmt on ptsmt.MappingTypeID = ptsm.MappingTypeID
		 WHERE ptsm.TechnorailID = @ProductTechnorailID
			AND (ptsm.MappingTypeID=3 or ptsm.MappingTypeID=4)
			AND Price = @OldProductPrice   
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	SET @GlobalIterator = @GlobalIterator + 1
END

--Rollback