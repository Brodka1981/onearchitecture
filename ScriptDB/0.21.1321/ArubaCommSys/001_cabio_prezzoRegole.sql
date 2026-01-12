use ArubaCommSys

--Begin Transaction 
--print '--------------------------------------------------------'
--print 'RIMOZIONE DEGLI INDIRIZZI IP DALLE OFFERTE SD E HOUSING '
--print '--------------------------------------------------------'

declare    @CreatedByUPD  varchar(64)  = 'system_UPD',
@CreatedByIns  varchar(64)  = 'system_INS',@NrRecordDaLavorare int,@MaxCOMM_CatalogRules_ID int = 29859 -- momentaneo per test
		
If(OBJECT_ID('tempdb..#TMp_BaseLavoro') Is Not Null)
begin
	drop table #TMp_BaseLavoro	
end

If(OBJECT_ID('tempdb..#TMp_COMM_CatalogRule') Is Not Null)
begin
	drop table #TMp_COMM_CatalogRule
end


DECLARE @TblProductCodes_ip TABLE ( 
			idArticoloOLD int,
			idArticoloNew int
			)

DECLARE @TblCodes TABLE ( 
			ProductCode_OLD varchar(50),
			ProductCode_New varchar(50)
			)

DECLARE @TblProductCodes TABLE ( 
			idArticoloOLD int,
			idArticoloNew int
			)

	INSERT INTO @TblProductCodes_ip
	--	    Product-Code
	-------------------------------------
	VALUES 	
			(1273, 5988 ),
			(1274, 5989 ),
			(4782, 5988 )

	INSERT INTO @TblCodes
	VALUES 	
			( 'IP_1','IP_22D_1'),
			( 'IP_2','IP_22D_2'),
			( 'IP_3','IP_22D_3'),
			( 'IP_4','IP_22D_4'),
			( 'IPI','IP2_22D'),
			( 'IP1_19A','IP2_22D')



	INSERT INTO @TblProductCodes
	--	    Product-Code
	-------------------------------------
	VALUES 	
			(2905, 5970 ),
			(4740, 5970 ),
			(4275, 5971 ),
			(4741, 5971 ),
			(4742, 5972 ),	
			(2901, 5973 ),
			(4727, 5973 ),
			(4731, 5973 ),
			(4276, 5974 ),
			(4732, 5974 ),
			(4733, 5975 ),
			(2903, 5976 ),
			(4735, 5976 ),
			(2904, 5977),
			(4737, 5977 ),
			(4738, 5978 ),
			(5686, 5978 ),
		--	(1315, 5985 ), non c'è come prodotto attivo sui listini
			(2953, 5985 ),
			(4784, 5985 ),
			(4785, 5986 ),
			(2015, 5987 ),
			(2936, 5987 ),
			(4786, 5987 ),
			(2017, 5993 ),
			(2948, 5993 ),
			(2018, 5994 ),
			(2942, 5994 ),
					--(1273, 5988 ),
					--(1274, 5989 ),
					--(4782, 5989 ),
			(2961, 5990 ),
			(2872, 5991 ),
			(4809, 5991 ),
			(2873, 5992 ),
			(4811, 5992 )	
             
 	--print 'inzializzata tabella temporanea dei prodotti relativi agli indirizzi ip da rimuovere nelle offerte dei server dedicati e negli housing'


	select      
			pl.[PriceListElementID]
			,pl.[Price]
			,pl.[MaxDurationPeriods]
			,pl.[DurationPeriods]
			,pl.[PeriodTypeID]
			,pl.[PricingTypeID]
			,pl.[ProductID]
			,pl.[StatusID]
			,pl.[PriceListID]
			,pl.[CreatedOnUtc]
			,pl.CreatedBy
			,pl.[ModifyOnUtc]
			,pl.[ModifiedBy]
			,pl.[ModifierCallback]
			,pl.[ValidityBeginUtc]
			,pl.[ValidityEndUtc]
			,PtsmOLD.ProductID as ProductID_OLD 
			,PtsmNEW.ProductID as ProductID_NEW
			,(select Price from COMM_PriceListElements PL_N 
								inner join COMM_PriceLists Cpl
								on cpl.PriceListID = PL_N.PriceListID
								and Cpl.PriceListCode = 'DCSERVICE_22D'
								and PL_N.ProductID = PtsmNEW.ProductID ) as  PriceProdotto_New 
	
			
	INTO #TMp_BaseLavoro
	from @TblProductCodes PC
	inner join COMM_ProductTechnorailSingleMappings PtsmOLD
	on PtsmOLD.TechnorailID= idArticoloOLD
	and PtsmOLD.MappingTypeID = 1
	inner join COMM_ProductTechnorailSingleMappings PtsmNEW
	on PtsmNEW.TechnorailID= idArticoloNew
	and PtsmNEW.MappingTypeID = 1
	inner join COMM_PriceListElements Pl
	on pl.[ProductID] = PtsmOLD.ProductID
	and pl.[PriceListID] <> (select max([PriceListID]) from COMM_PriceLists where [PriceListCode] = 'DCSERVICE_22D')
	and [ValidityEndUtc] is null
	and  pl.[PricingTypeID] = 2
	insert into #TMp_BaseLavoro 
			(
					[PriceListElementID]
					,[Price]
					,[MaxDurationPeriods]
					,[DurationPeriods]
					,[PeriodTypeID]
					,[PricingTypeID]
					,[ProductID]
					,[StatusID]
					,[PriceListID]
					,[CreatedOnUtc]
					,CreatedBy
					,[ModifyOnUtc]
					,[ModifiedBy]
					,[ModifierCallback]
					,[ValidityBeginUtc]
					,[ValidityEndUtc]
					,ProductID_OLD 
					,ProductID_NEW
					,PriceProdotto_New

			)
	(select      
			pl.[PriceListElementID]
			,pl.[Price]
			,pl.[MaxDurationPeriods]
			,pl.[DurationPeriods]
			,pl.[PeriodTypeID]
			,pl.[PricingTypeID]
			,pl.[ProductID]
			,pl.[StatusID]
			,pl.[PriceListID]
			,pl.[CreatedOnUtc]
			,pl.CreatedBy
			,pl.[ModifyOnUtc]
			,pl.[ModifiedBy]
			,pl.[ModifierCallback]
			,pl.[ValidityBeginUtc]
			,pl.[ValidityEndUtc]
			,PtsmOLD.ProductID as ProductID_OLD 
			,PtsmNEW.ProductID as ProductID_NEW
			,(select Price from COMM_PriceListElements PL_N 
								inner join COMM_PriceLists Cpl
								on cpl.PriceListID = PL_N.PriceListID
								and Cpl.PriceListCode = 'DCSERVICE_22D'
								and PL_N.ProductID = PtsmNEW.ProductID ) as  PriceProdotto_New 
	
			
	
	from @TblProductCodes_ip PC
	inner join COMM_ProductTechnorailSingleMappings PtsmOLD
	on PtsmOLD.TechnorailID= idArticoloOLD
	and PtsmOLD.MappingTypeID = 1
	inner join COMM_ProductTechnorailSingleMappings PtsmNEW
	on PtsmNEW.TechnorailID= idArticoloNew
	and PtsmNEW.MappingTypeID = 1
	inner join COMM_PriceListElements Pl
	on pl.[ProductID] = PtsmOLD.ProductID
	and pl.[PriceListID] <> (select max([PriceListID]) from COMM_PriceLists where [PriceListCode] = 'DCSERVICE_22D')
	and [ValidityEndUtc] is null
	and  pl.[PricingTypeID] = 2
	inner join COMM_Products p_old
	on p_old.ProductID = PtsmOLD.ProductID
	inner join COMM_Products p_New
	on p_New.ProductID = PtsmNEW.ProductID
	inner join @TblCodes Cod
	on cod.ProductCode_OLD = p_old.ProductCode
	and cod.ProductCode_New = p_New.ProductCode
	)

	
	
	delete  from @TblProductCodes
	where idArticoloOLD not in (
	select PtsmOLD.TechnorailID
	from 
	COMM_ProductTechnorailSingleMappings PtsmOLD
	inner join #TMp_BaseLavoro a
	on a.ProductID_OLD = PtsmOLD.ProductID
	)

	delete from @TblProductCodes_ip
	where idArticoloOLD not in (
	select PtsmOLD.TechnorailID
	from 
	COMM_ProductTechnorailSingleMappings PtsmOLD
	inner join #TMp_BaseLavoro a
	on a.ProductID_OLD = PtsmOLD.ProductID
	)

	
	



	select @NrRecordDaLavorare= COUNT(*) from #TMp_BaseLavoro
	if @NrRecordDaLavorare>0
	begin
			update #TMp_BaseLavoro  
			set [ValidityEndUtc] = GETUTCDATE()
			,ModifiedBy = @CreatedByUPD
			,ModifyOnUtc = GETUTCDATE()
	
			insert into #TMp_BaseLavoro 
			(
					[PriceListElementID]
					,[Price]
					,[MaxDurationPeriods]
					,[DurationPeriods]
					,[PeriodTypeID]
					,[PricingTypeID]
					,[ProductID]
					,[StatusID]
					,[PriceListID]
					,[CreatedOnUtc]
					,CreatedBy
					,[ModifyOnUtc]
					,[ModifiedBy]
					,[ModifierCallback]
					,[ValidityBeginUtc]
					,[ValidityEndUtc]
					,ProductID_OLD 
					,ProductID_NEW
					,PriceProdotto_New

			)
			(
					select distinct
							0,
							 PriceProdotto_New
							,[MaxDurationPeriods]
							,[DurationPeriods]
							,[PeriodTypeID]
							,[PricingTypeID]
							,ProductID_NEW
							,[StatusID]
							,[PriceListID]
							,GETUTCDATE()
							,@CreatedByIns
							,NULL
							,null
							,NULL
							,null
							,NULL
							,ProductID_OLD 
							,ProductID_NEW
							,PriceProdotto_New
					from 
							#TMp_BaseLavoro bl
					where not EXISTS  (select * from COMM_PriceListElements Pl
										where pl.[ProductID] = bl.ProductID_NEW
										and pl.[PriceListID] = bl.PriceListID
										and pl.[PricingTypeID] = bl.[PricingTypeID]) 
					UNION
					select distinct 0,
							 [Price]
							,[MaxDurationPeriods]
							,[DurationPeriods]
							,PeriodTypeID
							,3
							,[ProductID]
							,[StatusID]
							,[PriceListID]
							,GETUTCDATE()
							,@CreatedByIns
							,NULL
							,null
							,NULL
							,null
							,NULL	
							,ProductID_OLD 
							,ProductID_NEW
							,PriceProdotto_New
					from 
							#TMp_BaseLavoro bl
					where not EXISTS  (select * from COMM_PriceListElements Pl
										where pl.[ProductID] = bl.ProductID_OLD
										and pl.[PriceListID] = bl.PriceListID
										and [PricingTypeID] = 3)
			)


			
	




			SELECT distinct 
			   pc.ProductID_NEW as [ProductAID]
			  ,[ProductBID]
			  ,[CatalogRuleTypeID]
			  ,[BrandID]
			  ,[ProductCategoryAID]
			  ,[ProductCategoryBID]
			  ,[MinQuantity]
			  ,[MaxQuantity]
			  ,[ApplicabilityVerifier]
			  ,[Locked]
			  ,ProductID_OLD
			INTO #TMp_COMM_CatalogRule
			FROM [ArubaCommSys].[dbo].[COMM_CatalogRules] Cr
			inner join #TMp_BaseLavoro PC
			on pc.ProductID_OLD = cr.[ProductAID]
			
	
			
			
	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY  
	
	update [COMM_PriceListElements]
	set [ValidityEndUtc] = b.ValidityEndUtc
		,ModifiedBy = @CreatedByUPD
		,ModifyOnUtc = GETUTCDATE()
	from [COMM_PriceListElements] A
	inner join #TMp_BaseLavoro B
	on a.PriceListElementID = b.PriceListElementID
	and b.PriceListElementID>0


INSERT INTO [COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
(
select distinct
 pl.[Price]
,pl.[MaxDurationPeriods]
,pl.[DurationPeriods]
,pl.[PeriodTypeID]
,pl.[PricingTypeID]
,pl.[ProductID]
,pl.[StatusID]
,pl.[PriceListID]
,pl.[CreatedOnUtc]
,PL.CreatedBy
,pl.[ModifyOnUtc]
,pl.[ModifiedBy]
,pl.[ModifierCallback]
,pl.[ValidityBeginUtc]
,pl.[ValidityEndUtc]
from 
	#TMp_BaseLavoro as pl
	where [PriceListElementID]= 0
)


INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
		   (
				select * from (
								SELECT distinct
										   crg.[ProductAID]
										  ,crg.[ProductBID]
										  ,crg.[CatalogRuleTypeID]
										  ,crg.[BrandID]
										  ,crg.[ProductCategoryAID]
										  ,crg.[ProductCategoryBID]
										  ,crg.[MinQuantity]
										  ,crg.[MaxQuantity]
										  ,crg.[ApplicabilityVerifier]
										  ,crg.[Locked]
									FROM #TMp_COMM_CatalogRule as CRG
											   group by
												   ProductAID
												  ,[ProductBID]
												  ,[CatalogRuleTypeID]
												  ,[BrandID]
												  ,[ProductCategoryAID]
												  ,[ProductCategoryBID]
												  ,[MinQuantity]
												  ,[MaxQuantity]
												  ,[ApplicabilityVerifier]
												  ,[Locked]
												  having count(*)>1
								union
									select distinct 
										   crs.ProductAID
										  ,crs.[ProductBID]
										  ,crs.[CatalogRuleTypeID]
										  ,crs.[BrandID]
										  ,crs.[ProductCategoryAID]
										  ,crs.[ProductCategoryBID]
										  ,crs.[MinQuantity]
										  ,crs.[MaxQuantity]
										  ,crs.[ApplicabilityVerifier]
										  ,crs.[Locked] 
									FROM #TMp_COMM_CatalogRule as CRs
									where crs.ProductAID not in (
																   select GRU.ProductAID
																   from #TMp_COMM_CatalogRule GRU
																		group by
																				  GRU.ProductAID
																				 ,GRU.[ProductBID]
																				 ,GRU.[CatalogRuleTypeID]
																				 ,GRU.[BrandID]
																				 ,GRU.[ProductCategoryAID]
																				 ,GRU.[ProductCategoryBID]
																				 ,GRU.[MinQuantity]
																				 ,GRU.[MaxQuantity]
																				 ,GRU.[ApplicabilityVerifier]
																				 ,GRU.[Locked]
																				  having count(*)>1
																 )
								) as lst
								where
								not EXISTS( select * from COMM_CatalogRules c
															where 
														c.ProductAID= lst.ProductAID
													and c.[ProductBID]= lst.[ProductBID]
													and c.[CatalogRuleTypeID]= lst.[CatalogRuleTypeID]
													and c.[BrandID]= lst.[BrandID]
													and isnull(c.[ProductCategoryAID],0)= isnull(lst.[ProductCategoryAID],0)
													and isnull(c.[ProductCategoryBID],0)= isnull(lst.[ProductCategoryBID],0)
													and isnull(c.[MinQuantity],0)= isnull( lst.[MinQuantity],0)
													and isnull(c.[MaxQuantity],0)= isnull( lst.[MaxQuantity],0)
													and isnull(c.[ApplicabilityVerifier],0)= isnull( lst.[ApplicabilityVerifier],0)
							
													and c.[Locked] = lst.[Locked] 
													)

						)




COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 



			
	end

	

	


If(OBJECT_ID('tempdb..#TMp_COMM_CatalogRule') Is Not Null)
begin
	
	drop table #TMp_COMM_CatalogRule
	--drop table #tbp_croleapp

end
	If(OBJECT_ID('tempdb..#TMp_BaseLavoro') Is Not Null)
begin
	
	drop table #TMp_BaseLavoro	
end





		
			
--	DECLARE @TranName_REC VARCHAR(20);  
--SELECT @TranName_REC = 'MyTraRecupero';  
  
--BEGIN TRANSACTION @TranName_REC; 
--BEGIN TRY  
--	delete
--	from COMM_CatalogRules 
--	where CatalogRuleID>@MaxCOMM_CatalogRules_ID
	

--	delete 
--	from COMM_PriceListElements	
--	where CreatedBy = @CreatedByIns


--	update [COMM_PriceListElements]
--	set [ValidityEndUtc] = null
--		,ModifiedBy = null
--		,ModifyOnUtc = null
--	where
--		ModifiedBy = @CreatedByUPD




--COMMIT TRANSACTION @TranName_REC;  
--END TRY  
--BEGIN CATCH 

--ROLLBACK TRANSACTION @TranName_REC;  
--declare @errornumm int,@erro_mess varchar(8000)
--		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



--	RAISERROR (@errornumm,-1,-1, @erro_mess);  
--END CATCH 