use ArubaCommSys





DECLARE @TblProductCodes TABLE ( 
			idArticolo int,
			Price decimal(18,2)
			)

			
	INSERT INTO @TblProductCodes
	--	    Product-Code
	-------------------------------------
	VALUES 	
			(643, 5.90),
			(644, 7.90 ),
			(645, 15.90),
			(648, 5.90),
			(649, 7.90 ),
			(650, 15.90),
			(2123, 5.90),
			(2124, 16.90),
			(2144, 5.90),
			(2145, 16.90),
			(2862, 5.90),
			(2863, 21.90),
			(2920, 7.90 ),
			(2921, 10.90),			
			(2922, 3.90),
			(2923, 8.90),
			(2924, 16.90),
			(2925, 3.20),
			(2926, 21.90)



 

	DECLARE @TranName VARCHAR(20);  
	SELECT @TranName = 'MyTransaction';  
  
	BEGIN TRANSACTION @TranName; 
	BEGIN TRY 
	
	update [COMM_PriceListElements]
		set Price = art.Price
		,ModifiedBy = 'REPRP23'
		,ModifyOnUtc = getutcdate()
		from [COMM_PriceListElements] A
		inner join [COMM_ProductTechnorailSingleMappings] PTSM
		on a.ProductID = PTSM.ProductID
		and PTSM.MappingTypeID=1
		and a.PricingTypeID = 2
		and a.ValidityEndUtc is null
		inner join @TblProductCodes Art
		on art.idArticolo = PTSM.TechnorailID




	COMMIT TRANSACTION @TranName;  
	END TRY  
	BEGIN CATCH 

	ROLLBACK TRANSACTION @TranName;  
	declare @errornumm int,@erro_mess varchar(8000)
			   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



		RAISERROR (@errornumm,-1,-1, @erro_mess);  
	END CATCH 



