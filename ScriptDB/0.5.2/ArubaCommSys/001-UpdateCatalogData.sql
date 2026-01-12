USE ArubaCommSys

SET XACT_ABORT ON
BEGIN TRANSACTION

DECLARE @ProductId INT
SELECT TOP 1 @ProductId = ProductID FROM dbo.COMM_Products WHERE ProductCode = 'RAIDNV5' AND SellerSubjectID = 1
IF (@ProductId IS NULL)
BEGIN
	INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
	VALUES ('RAIDNV5', 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)', 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'RAIDNV'), 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)')
	SET @ProductId = SCOPE_IDENTITY()
	
	DECLARE @ArubaBrandId INT
	SELECT @ArubaBrandId = BrandId FROM dbo.COMM_Brands WHERE BrandCode = 'Aruba' AND OwnerSubjectID = 1

	DECLARE @ArubaPriceListId INT
	SELECT @ArubaPriceListId = PriceListID FROM dbo.COMM_PriceLists WHERE BrandID = @ArubaBrandId AND CompanyID = 1 AND PriceListCode = 'Default'

	INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
	VALUES (@ArubaPriceListId, 0, 1, 1, 15, 1, @ProductId, 1, GETUTCDATE(), NULL, 'system', GETUTCDATE())

	INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
	VALUES (@ArubaPriceListId, 0, 12, 1, 15, 2, @ProductId, 1, GETUTCDATE(), NULL, 'system', GETUTCDATE())
END
ELSE
BEGIN
	UPDATE dbo.COMM_Products
	SET Name = 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)', DisplayName = 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)', ProductCategoryID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'RAIDNV')
	WHERE ProductID = @ProductId
END

UPDATE dbo.COMM_BaseConfigurationsProducts
SET ProductID = @ProductId
WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM dbo.COMM_BaseConfigurations WHERE MainProductCode = 'PRO_STORAGE2_5') AND ProductID = (SELECT TOP 1 ProductID FROM dbo.COMM_Products WHERE ProductCode = 'RAIDNV3')

UPDATE dbo.COMM_BaseConfigurationsProducts
SET ProductID = @ProductId
WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM dbo.COMM_BaseConfigurations WHERE MainProductCode = 'PRO3_5') AND ProductID = (SELECT TOP 1 ProductID FROM dbo.COMM_Products WHERE ProductCode = 'RAIDNV3')

UPDATE dbo.COMM_Products
SET Name = 'Firewall Hardware Zyxel/Fortinet (Interfacce max 100 Mb/s)', DisplayName = 'Firewall Hardware Zyxel/Fortinet (Interfacce max 100 Mb/s)'
WHERE ProductCode = 'FW1'

UPDATE dbo.COMM_Products
SET Name = 'Firewall Zyxel Zywall USG100/USG100Plus', DisplayName = 'Firewall Zyxel Zywall USG100/USG100Plus'
WHERE ProductCode = 'FW2'

UPDATE dbo.COMM_Products
SET Name = 'Firewall Fortinet Fortigate 60C/60D', DisplayName = 'Firewall Fortinet Fortigate 60C/60D'
WHERE ProductCode = 'FW3'

UPDATE dbo.COMM_Products
SET Name = 'Firewall Fortinet Fortigate 90D', DisplayName = 'Firewall Fortinet Fortigate 90D'
WHERE ProductCode = 'FW4'

UPDATE dbo.COMM_Products
SET Name = 'Firewall Fortinet Fortigate 100D', DisplayName = 'Firewall Fortinet Fortigate 100D'
WHERE ProductCode = 'FW5'

UPDATE dbo.COMM_Products
SET Name = 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)', DisplayName = 'Dell PERC H710 (RAID 0,1,5,6,10, 50, 60 512MB Cache)'
WHERE ProductCode = 'DX1'

UPDATE dbo.COMM_Products
SET Name = 'Dell PERC H200 (RAID 0,1 No Cache)', DisplayName = 'Dell PERC H200 (RAID 0,1 No Cache)'
WHERE ProductCode = 'RAIDNV1'

UPDATE dbo.COMM_Products
SET Name = 'Dell PERC H310 (RAID 0,1,5,10 No Cache)', DisplayName = 'Dell PERC H310 (RAID 0,1,5,10 No Cache)'
WHERE ProductCode = 'RAIDNV2'

UPDATE dbo.COMM_Products
SET Name = 'Dell PERC H700 (RAID 0,1,5,6,10, 50, 60 512MB Cache)', DisplayName = 'Dell PERC H700 (RAID 0,1,5,6,10, 50, 60 512MB Cache)'
WHERE ProductCode = 'RAIDNV3'

UPDATE dbo.COMM_Products
SET Name = 'Dell PERC H710p (RAID 0,1,5,6,10, 50, 60 1GB Cache)', DisplayName = 'Dell PERC H710p (RAID 0,1,5,6,10, 50, 60 1GB Cache)'
WHERE ProductCode = 'RAIDNV4'

COMMIT