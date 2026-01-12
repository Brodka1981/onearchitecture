use ArubaCommSys
GO
SET XACT_ABORT ON
	
	UPDATE COMM_PriceModifierRules 
	SET CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServer2012Modifier'
	WHERE ProductID IN (SELECT ProductID from COMM_Products WHERE ProductCode IN ('DB4','DB6','DB7')) 
	AND CustomModifier =  'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CPULicenseModifier'
	
GO