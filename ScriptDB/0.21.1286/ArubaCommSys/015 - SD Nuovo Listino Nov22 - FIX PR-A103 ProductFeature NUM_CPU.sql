use ArubaCommSys

--Begin Transaction 

---------------------------------------------------
--FIX REGOLA NUM_CPU PER LE CPU DEL SERVER PR-A103
---------------------------------------------------
print '------------------------------------------------------'
print '------------------------------------------------------'
print '-- FIX REGOLA NUM_CPU PER LE CPU DEL SERVER PR-A103 --'
print '------------------------------------------------------'
print '------------------------------------------------------'

	UPDATE f
	   SET f.[Value] = 2
	  FROM [dbo].[COMM_ProductFeatures] f
	  JOIN [dbo].[COMM_Products] p on p.ProductId = f.ProductId
	 WHERE p.[ProductCode] = 'CPNV29_22D' AND f.ProductFeatureCode='NUM_CPU'

	UPDATE f
	   SET f.[Value] = 2
	  FROM [dbo].[COMM_ProductFeatures] f
	  JOIN [dbo].[COMM_Products] p on p.ProductId = f.ProductId
	 WHERE p.[ProductCode] = 'CP65_22D' AND f.ProductFeatureCode='NUM_CPU'

	UPDATE f
	   SET f.[Value] = 2
	  FROM [dbo].[COMM_ProductFeatures] f
	  JOIN [dbo].[COMM_Products] p on p.ProductId = f.ProductId
	 WHERE p.[ProductCode] = 'CP66_22D' AND f.ProductFeatureCode='NUM_CPU'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--Rollback