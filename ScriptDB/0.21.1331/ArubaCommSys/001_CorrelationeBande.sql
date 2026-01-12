USE [ArubaCommSys]
GO

INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID]
           ,[ServerTypeProductID]
           ,[ServiceClassProductID]
           ,[ProductID]
           ,[TechnorailID])
     (
SELECT distinct
	  MappingTypeID,
	  ServerTypeProductID,
	  ServiceClassProductID,
	  pad.ProductID,
	  case 
	  when 'BASIC1_2' = ServiceClassProduct.ProductCode then 1674
	  when 'BASIC2_2' = ServiceClassProduct.ProductCode then 1675
	  when 'BASIC1_3_15B' = ServiceClassProduct.ProductCode then 3092
	  when 'BASIC2_3_15B' = ServiceClassProduct.ProductCode then 3094
	  when 'BASIC1_4_16A' = ServiceClassProduct.ProductCode then 3559
	  when 'BASIC2_4_16A' = ServiceClassProduct.ProductCode then 3561
	  when 'BASIC1_5_19A' = ServiceClassProduct.ProductCode then 4670
	  when 'BASIC2_5_19A' = ServiceClassProduct.ProductCode then 4678
	
	  end [TechnorailID]
	FROM [ArubaCommSys].[dbo].[COMM_ProductTechnorailCorrelationMappings] corr
  inner join COMM_Products ServerTypeProduct on ServerTypeProduct.ProductID = [ServerTypeProductID]
  inner join COMM_Products ServiceClassProduct on ServiceClassProduct.ProductID = [ServiceClassProductID]
  
  cross join COMM_Products PAD

  where ServerTypeProduct.ProductCode = 'TS1'
  and 
  ServiceClassProduct.ProductCode in (
'BASIC1_2',
'BASIC2_2',
'BASIC1_3_15B',
'BASIC2_3_15B',
'BASIC1_4_16A',
'BASIC2_4_16A',
'BASIC1_5_19A',
'BASIC2_5_19A'
  )
  and PAD.ProductCode in ('BC20','BC21','BC22')
	 and not exists (select * from COMM_ProductTechnorailCorrelationMappings a
	 where a.ServerTypeProductID = corr.ServerTypeProductID 
           and a.[ServiceClassProductID] = corr.ServiceClassProductID
           and a.[ProductID] = PAD.ProductID
           and [TechnorailID] =   case  when 'BASIC1_2' = ServiceClassProduct.ProductCode then 1674
										when 'BASIC2_2' = ServiceClassProduct.ProductCode then 1675
										when 'BASIC1_3_15B' = ServiceClassProduct.ProductCode then 3092
										when 'BASIC2_3_15B' = ServiceClassProduct.ProductCode then 3094
										when 'BASIC1_4_16A' = ServiceClassProduct.ProductCode then 3559
										when 'BASIC2_4_16A' = ServiceClassProduct.ProductCode then 3561
										when 'BASIC1_5_19A' = ServiceClassProduct.ProductCode then 4670
										when 'BASIC2_5_19A' = ServiceClassProduct.ProductCode then 4678 end ) 
	 )
--GO



--script delete 

--delete
--from [ArubaCommSys].[dbo].[COMM_ProductTechnorailCorrelationMappings]
--where  ServiceClassProductID in (select ProductID from COMM_Products where ProductCode in (
--																				'BASIC1_2',
--																				'BASIC2_2',
--																				'BASIC1_3_15B',
--																				'BASIC2_3_15B',
--																				'BASIC1_4_16A',
--																				'BASIC2_4_16A',
--																				'BASIC1_5_19A',
--																				'BASIC2_5_19A'
--																				  ))
--	and ServerTypeProductID in (select ProductID from COMM_Products where ProductCode = 'TS1')
--	and ProductID in (select ProductID from COMM_Products where ProductCode in ('BC20','BC21','BC22'))
--and TechnorailID in (select case 
--	  when 'BASIC1_2' = ProductCode then 1674
--	  when 'BASIC2_2' = ProductCode then 1675
--	  when 'BASIC1_3_15B' = ProductCode then 3092
--	  when 'BASIC2_3_15B' = ProductCode then 3094
--	  when 'BASIC1_4_16A' = ProductCode then 3559
--	  when 'BASIC2_4_16A' = ProductCode then 3561
--	  when 'BASIC1_5_19A' = ProductCode then 4670
--	  when 'BASIC2_5_19A' = ProductCode then 4678
	
--	  end [TechnorailID] from COMM_Products where ProductCode in (
--																				'BASIC1_2',
--																				'BASIC2_2',
--																				'BASIC1_3_15B',
--																				'BASIC2_3_15B',
--																				'BASIC1_4_16A',
--																				'BASIC2_4_16A',
--																				'BASIC1_5_19A',
--																				'BASIC2_5_19A'
--																				  ))