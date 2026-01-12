use ArubaCommSys
GO
SET XACT_ABORT ON

	UPDATE COMM_PriceModifierRules 
	SET CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServer2012LicenseModifier'
	WHERE ProductID IN (SELECT ProductID from COMM_Products WHERE ProductCode IN ('OSW1','OSW2','OSW3', 'OSW4','OSW5')) 
	AND CustomModifier =  'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CPULicenseModifier'
	
GO