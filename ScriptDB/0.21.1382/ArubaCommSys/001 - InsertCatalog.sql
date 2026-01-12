USE ArubaCommSys

DECLARE @idProductCategoryIDnew as INT ; 
DECLARE @idDEDSRV as INT ; 
DECLARE @idCatHousing as INT;
DECLARE @idCatOfferte as INT;
DECLARE @idLoc1 as INT;
DECLARE @idLoc2 as INT;
DECLARE @idProdTecno1 as INT;
DECLARE @idProdTecno2 as INT;
DECLARE @CatalogRuleID as INT;
DECLARE @SellerSubjectID as INT;
DECLARE @VatRateID as INT;
DECLARE @CatalogRuleTypeID as INT;
DECLARE @BrandID as INT;
DECLARE @MappingTypeID as INT;
DECLARE @PriceListID as INT;
DECLARE @PeriodTypeID as INT;
DECLARE @MaxDurationPeriods as INT;
DECLARE @DurationPeriods as INT;
DECLARE @PricingTypeID as INT;
DECLARE @StatusID as INT;
DECLARE @CreatedBy as NVARCHAR;
DECLARE @IdCatAdvanced as INT;
DECLARE @IdCatProfessional as INT;
DECLARE @IdCatStorage as INT;
DECLARE @CatalogRuleTypeIDaddOn as INT;

--VALORI FISSI
SET @CatalogRuleTypeID=3;
SET @CatalogRuleTypeIDaddOn=2;
SET @MappingTypeID=1;
SET @MaxDurationPeriods=12;
SET @DurationPeriods=1;
SET @PricingTypeID=2;
SET @StatusID=1;
SET @CreatedBy='system';
---------------------

--DA TROVARE SU TECNORAIL
SET @idProdTecno1=6251;
SET @idProdTecno2=6252;
-------------------------

--CARICO GLI ID DELLE CATEGORIE DA INSERIRE NELL'INCOPATIBILTà
 select @idCatHousing = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE (ProductCategoryCode = 'housing'))
 select @idCatOfferte = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE (ProductCategoryCode = 'offerte'))

  --------------------------------------------------------------

  --CARICO GLI ID DELLE CATEGORIE DA INSERIRE TRA GLI ADDON
 select @IdCatAdvanced = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE (ProductCategoryCode = 'Advanced'))
 select @IdCatProfessional = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE (ProductCategoryCode = 'Professional'))
 select @IdCatStorage = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE (ProductCategoryCode = 'Storage'))

  --------------------------------------------------------------

 --MI TROVO GLI ID CHE MI SERVONO
 select @SellerSubjectID = (SELECT SubjectId FROM CUST_Subjects WHERE (SubjectCode = 'ARUBA'))
 --TOP 1 GIUSTO PER SICUREZZA
 select @VatRateID = (SELECT TOP(1) VatRateID FROM COMM_VatRate)
 select @BrandID = (SELECT BrandId FROM COMM_Brands WHERE BrandCode='ARUBA')
 select @idDEDSRV = (SELECT ProductCategoryID FROM  COMM_ProductCategories WHERE ProductCategoryCode='DED-SRV')
 select @PriceListID = (SELECT MAX(PriceListID) AS q FROM COMM_PriceLists WHERE ProductCategoryID=@idDEDSRV)
 SELECT @PeriodTypeID =(SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE Description='mese/i')

 ------------------------------


 --INSERISCO LA CATEGORIA 'LOCATION', SE NON è GIà PRESENTE
 select @idProductCategoryIDnew = (select ProductCategoryID from [COMM_ProductCategories] where [ProductCategoryCode]='LOCATION' );

IF  @idProductCategoryIDnew is null
	 BEGIN
		INSERT INTO [dbo].[COMM_ProductCategories]
				   ([ProductCategoryCode] ,[Name],[ParentCategoryID],[SellerSubjectID])
			 VALUES('LOCATION','Server Location',@idDEDSRV,@SellerSubjectID)
	 SET @idProductCategoryIDnew = SCOPE_IDENTITY()
	 END
---------------------------------------------------------


 --INSERISCO I PRODOTTI SE NON SONO GIà PRESENTI
 Select @idLoc1 = (SELECT ProductID FROM COMM_Products WHERE (ProductCode = 'LOC1'))
IF @idLoc1 is null
	BEGIN
	 INSERT INTO [dbo].[COMM_Products] ([ProductCode],[Name],[VatRateID],[SellerSubjectID],[ProductCategoryID],[DisplayName])
		 VALUES ('LOC1','Campus Arezzo',@VatRateID,@SellerSubjectID,@idProductCategoryIDnew,'Campus Arezzo')
		 SET @idLoc1 = SCOPE_IDENTITY()
		
	END

	select @idLoc2 = (SELECT ProductID FROM COMM_Products WHERE (ProductCode = 'LOC2'))
IF @idLoc2 is null
	BEGIN
	 INSERT INTO [dbo].[COMM_Products] ([ProductCode],[Name],[VatRateID],[SellerSubjectID],[ProductCategoryID],[DisplayName])
		 VALUES ('LOC2','Global Cloud Data Center IT3 - Bergamo',@VatRateID,@SellerSubjectID,@idProductCategoryIDnew,'Global Cloud Data Center IT3 - Bergamo')
		 SET @idLoc2 = SCOPE_IDENTITY()
		 
	 END
-------------------------------------------------------
  
--INSERISCO L'INCONPATIBILIà CON LE CATEGORIE Housing e Offerte PER I DUE PRODOTTI, SEMPRE SE NON SONO GIà PRESENTI
IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE ([ProductAID] = @idLoc1) and [ProductCategoryBID]=@idCatHousing and CatalogRuleTypeID=@CatalogRuleTypeID)=0 
	 BEGIN
		INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
		 VALUES (@idLoc1,@CatalogRuleTypeID,@BrandID,@idCatHousing,0)
	 END


IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE ([ProductAID] = @idLoc1) and [ProductCategoryBID]=@idCatOfferte and CatalogRuleTypeID=@CatalogRuleTypeID)=0
	 BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules]([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idLoc1,@CatalogRuleTypeID,@BrandID,@idCatOfferte,0)
	 END

	
IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE ([ProductAID] = @idLoc2) and [ProductCategoryBID]=@idCatHousing and CatalogRuleTypeID=@CatalogRuleTypeID)=0
		  BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idLoc2,@CatalogRuleTypeID,@BrandID,@idCatHousing,0)
		 END


IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE ([ProductAID] = @idLoc2) and [ProductCategoryBID]=@idCatOfferte and CatalogRuleTypeID=@CatalogRuleTypeID)=0
	  BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idLoc2,@CatalogRuleTypeID,@BrandID,@idCatOfferte,0)
	  END
-------------------------------------------------------------------------------------------------------------------------------

--INSERISCO L'ADDON CON LE CATEGORIE Advanced, Professional e Storage PER LA CATEGORIA DEI DUE PRODOTTI, SEMPRE SE NON GIà PRESENTE
IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE (ProductCategoryAID = @idProductCategoryIDnew) and [ProductCategoryBID]=@IdCatAdvanced and CatalogRuleTypeID=@CatalogRuleTypeIDaddOn)=0
	  BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules] (ProductCategoryAID,[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idProductCategoryIDnew,@CatalogRuleTypeIDaddOn,@BrandID,@IdCatAdvanced,0)
	  END

IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE (ProductCategoryAID = @idProductCategoryIDnew) and [ProductCategoryBID]=@IdCatProfessional and CatalogRuleTypeID=@CatalogRuleTypeIDaddOn)=0
	  BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules] (ProductCategoryAID,[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idProductCategoryIDnew,@CatalogRuleTypeIDaddOn,@BrandID,@IdCatProfessional,0)
	  END

IF (SELECT COUNT(CatalogRuleID) AS q FROM [COMM_CatalogRules] WHERE (ProductCategoryAID = @idProductCategoryIDnew) and [ProductCategoryBID]=@IdCatStorage and CatalogRuleTypeID=@CatalogRuleTypeIDaddOn)=0
	  BEGIN
		 INSERT INTO [dbo].[COMM_CatalogRules] (ProductCategoryAID,[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			 VALUES (@idProductCategoryIDnew,@CatalogRuleTypeIDaddOn,@BrandID,@IdCatStorage,0)
	  END
---------------------------------------------------------------------------------------------------------------------------------

--INSERISCO IL MAPPING CON TECNORAIL, SOLO SE HO GLI IDPRODOTTI DI TECNORAIL
IF @idProdTecno1>0 AND @idLoc1>0 AND (SELECT COUNT(*) AS q FROM COMM_ProductTechnorailSingleMappings WHERE ([ProductID] = @idLoc1) and [TechnorailID]=@idProdTecno1)=0
BEGIN
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID],[ProductID],[TechnorailID])
     VALUES
           (@MappingTypeID,@idLoc1,@idProdTecno1)
END

IF @idProdTecno2>0 AND @idLoc2>0 AND (SELECT COUNT(*) AS q FROM COMM_ProductTechnorailSingleMappings WHERE ([ProductID] = @idLoc2) and [TechnorailID]=@idProdTecno2)=0
BEGIN
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID],[ProductID],[TechnorailID])
     VALUES
           (@MappingTypeID,@idLoc2,@idProdTecno2)
END
--------------------------------------------------------------------------------------

--INSERISCO NELLA TBL PRICELIST
IF @idLoc1>0 AND @PriceListID>0 AND @PeriodTypeID>0 AND (SELECT COUNT(*) AS q FROM [COMM_PriceListElements] WHERE ([ProductID] = @idLoc1) AND [PriceListID]=@PriceListID AND PricingTypeID=@PricingTypeID AND PeriodTypeID=@PeriodTypeID)=0
BEGIN
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
     VALUES
           (0.00,@MaxDurationPeriods,@DurationPeriods,@PeriodTypeID,@PricingTypeID,@idLoc1,@StatusID,@PriceListID,GETUTCDATE(),@CreatedBy)
END

--INSERISCO NELLA TBL PRICELIST
IF @idLoc2>0 AND @PriceListID>0 AND @PeriodTypeID>0 AND (SELECT COUNT(*) AS q FROM [COMM_PriceListElements] WHERE ([ProductID] = @idLoc2) AND [PriceListID]=@PriceListID AND PricingTypeID=@PricingTypeID AND PeriodTypeID=@PeriodTypeID)=0
BEGIN
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
     VALUES
           (4.99,@MaxDurationPeriods,@DurationPeriods,@PeriodTypeID,@PricingTypeID,@idLoc2,@StatusID,@PriceListID,GETUTCDATE(),@CreatedBy)
END
-------------------------------