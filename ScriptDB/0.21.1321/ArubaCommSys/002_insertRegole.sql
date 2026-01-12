use ArubaCommSys

--Begin Transaction 
--print '--------------------------------------------------------'
--print 'RIMOZIONE DEGLI INDIRIZZI IP DALLE OFFERTE SD E HOUSING '
--print '--------------------------------------------------------'

declare    @CreatedByUPD  varchar(64)  = 'system_UPD',
@CreatedByIns  varchar(64)  = 'system_INS',@NrRecordDaLavorare int,@MaxCOMM_CatalogRules_ID int = 30374 -- momentaneo per test   30574
		
		
If(OBJECT_ID('tempdb..#TMp_BaseLavoro') Is Not Null)
begin
	drop table #TMp_BaseLavoro	
end

If(OBJECT_ID('tempdb..#TMp_COMM_CatalogRule') Is Not Null)
begin
	drop table #TMp_COMM_CatalogRule
end




DECLARE @TblProductCodes TABLE ( 
			idArticoloOLD int,
			idArticoloNew int
			)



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




			select pc.idArticoloNew,pc.idArticoloOLD
			,PtsmOLD.ProductID as ProductID_OLD 
			,PtsmNEW.ProductID as ProductID_NEW
			,pl.[PriceListElementID]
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
			,0 as presenzelistino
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
	and (Pl.CreatedBy = @CreatedByIns or pl.ModifiedBy =@CreatedByUPD)
	and PricingTypeID= 2

	update #TMp_BaseLavoro
	set presenzelistino = (select count(*) from #TMp_BaseLavoro p where p.idArticoloNew = a.idArticoloNew and p.PriceListID = a.PriceListID)
	from #TMp_BaseLavoro A

		SELECT distinct 
			   [ProductAID]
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
			  ,pc.ProductID_NEW
			  ,idArticoloNew
			  ,idArticoloOLD
			  ,pc.presenzelistino
			  ,0 as ripetizione
			  --,pc.PriceListID
			INTO #TMp_COMM_CatalogRule
			FROM [ArubaCommSys].[dbo].[COMM_CatalogRules] Cr
			inner join #TMp_BaseLavoro PC
			on pc.ProductID_OLD = cr.[ProductAID]

				update #TMp_COMM_CatalogRule
				set ripetizione = isnull((	select count(*)
																   from #TMp_COMM_CatalogRule GRU
																   where gru.idArticoloNew = a.idArticoloNew
																   and (GRU.[ProductBID] = a.ProductBID 
																			or GRU.ProductCategoryBID =a.ProductCategoryBID)
																		group by
																				  GRU.idArticoloNew
																				 ,GRU.[ProductBID]
																				 ,GRU.[CatalogRuleTypeID]
																				 ,GRU.[BrandID]
																				 ,GRU.[ProductCategoryAID]
																				 ,GRU.[ProductCategoryBID]
																				 ,GRU.[MinQuantity]
																				 ,GRU.[MaxQuantity]
																				 ,GRU.[ApplicabilityVerifier]
																				 ,GRU.[Locked]),0)
				from #TMp_COMM_CatalogRule A


		
select max(CatalogRuleID) from [COMM_CatalogRules]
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
select ProductID_NEW
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked] 
from #TMp_COMM_CatalogRule lst 
where presenzelistino=1
and not EXISTS( select * from COMM_CatalogRules c
					 where 
							c.ProductAID= lst.ProductID_NEW
						and isnull(c.[ProductBID],0)= isnull(lst.[ProductBID],0)
						and c.[CatalogRuleTypeID]= lst.[CatalogRuleTypeID]
						and c.[BrandID]= lst.[BrandID]
						and isnull(c.[ProductCategoryAID],0)= isnull(lst.[ProductCategoryAID],0)
						and isnull(c.[ProductCategoryBID],0)= isnull(lst.[ProductCategoryBID],0)
						and isnull(c.[MinQuantity],0)= isnull( lst.[MinQuantity],0)
						and isnull(c.[MaxQuantity],0)= isnull( lst.[MaxQuantity],0)
						and isnull(c.[ApplicabilityVerifier],0)= isnull( lst.[ApplicabilityVerifier],0)
						and c.[Locked] = lst.[Locked])
						)

	
If(OBJECT_ID('tempdb..#TMp_COMM_CatalogRule') Is Not Null)

begin
	
	drop table #TMp_COMM_CatalogRule
	--drop table #tbp_croleapp

end



If(OBJECT_ID('tempdb..#TMp_BaseLavoro') Is Not Null)
begin
	
	drop table #TMp_BaseLavoro	
end