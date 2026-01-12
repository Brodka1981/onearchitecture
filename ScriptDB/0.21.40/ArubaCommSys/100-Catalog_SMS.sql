use ArubaCommSys


--[technorail].[dbo].[VariantiArticoli]  where idarticolo=607
IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'COMM_ProductTechnorailSingleMappings'
                 AND COLUMN_NAME = 'IDVarianteArticolo_Technorail') 
BEGIN
	ALTER TABLE dbo.COMM_ProductTechnorailSingleMappings ADD IDVarianteArticolo_Technorail int NULL
END



SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON



DECLARE @PriceListCode as varchar(50) = 'SMS2016_A'
DECLARE @PriceListName as varchar(50) = 'Listino SMS 2016_A'
DECLARE @ProductCategoryName as varchar(50) = 'SMS'
DECLARE @ProductCategoryCode varchar(50) = 'SMS'

--Leggo il brandID
DECLARE @BrandID INT;
SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = 'Aruba' AND OwnerSubjectID = 1

--Inserisco la categoria principale del listino (SMS)
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) VALUES(@ProductCategoryCode, @ProductCategoryName, (NULL), 1)
DECLARE @ProductCategoryID INT
SELECT @ProductCategoryID = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1 

--Inserisco la pricelist di SMS
IF (NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = @PriceListCode AND BrandID = @BrandID AND ProductCategoryID = @ProductCategoryID)) INSERT INTO [dbo].[COMM_PriceLists] ([PriceListCode], [Name], [CurrencyID], [BrandID], [CompanyID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ValidityBeginUtc], [ProductCategoryID]) VALUES (@PriceListCode, @PriceListName, (SELECT CurrencyID FROM [dbo].[COMM_Currencies] WHERE CurrencyCode = 'EUR'), @BrandID, 1, GETUTCDATE(), 'import', NULL, NULL, GETDATE(), @ProductCategoryID)
DECLARE @PriceListID INT;
SELECT @PriceListID = PriceListID FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = @PriceListCode AND BrandID = @BrandID


DECLARE @ProductSUBCategoryName as varchar(50)
DECLARE @ProductSUBCategoryCode varchar(50)
DECLARE @ProductSUBCategoryID INT 
DECLARE @ParentCategoryID int
DECLARE @TechnorailID int
DECLARE @ProductCode varchar(50)
DECLARE @ProductName varchar(50)
DECLARE @ProductDisplayName varchar(50)
DECLARE @ProductID int
DECLARE @IDVarianteArticolo_Technorail int
DECLARE @Price  DECIMAL(18,2)
DECLARE @TechnorailMappingID INT = 1
-------------------------------------------------------------------------------------------
--Inserisco la sottocategoria SMS-ARUBA
set @ProductSUBCategoryName = 'SMS ARUBA'
set @ProductSUBCategoryCode = 'SMS-ARUBA'
set @ParentCategoryID = @ProductCategoryID
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductSUBCategoryCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) VALUES(@ProductSUBCategoryCode, @ProductSUBCategoryName, @ParentCategoryID, 1)
SELECT @ProductSUBCategoryID = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductSUBCategoryCode AND SellerSubjectID = 1 

--inserisco i prodotti e li mappo 
set @TechnorailID = 607

set @ProductCode = 'SMS-50'
set @ProductName = '50 SMS'
set @ProductDisplayName = '50 SMS'
set @Price = 2.45
set @IDVarianteArticolo_Technorail = 38
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-100'
set @ProductName = '100 SMS'
set @ProductDisplayName = '100 SMS'
set @Price = 4.80
set @IDVarianteArticolo_Technorail = 39
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID  ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-250'
set @ProductName = '250 SMS'
set @ProductDisplayName = '250 SMS'
set @Price = 11.50
set @IDVarianteArticolo_Technorail = 40
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-500'
set @ProductName = '500 SMS'
set @ProductDisplayName = '500 SMS'
set @Price = 21.50
set @IDVarianteArticolo_Technorail = 41
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-1000'
set @ProductName = '1000 SMS'
set @ProductDisplayName = '1000 SMS'
set @Price = 41.00
set @IDVarianteArticolo_Technorail = 42
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-2000'
set @ProductName = '2000 SMS'
set @ProductDisplayName = '2000 SMS'
set @Price = 78.00
set @IDVarianteArticolo_Technorail = 43
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID  ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-5000'
set @ProductName = '5000 SMS'
set @ProductDisplayName = '5000 SMS'
set @Price = 165.00
set @IDVarianteArticolo_Technorail = 44
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)

set @ProductCode = 'SMS-10000'
set @ProductName = '10000 SMS'
set @ProductDisplayName = '10000 SMS'
set @Price = 290.00
set @IDVarianteArticolo_Technorail = 45
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)


set @ProductCode = 'SMS-25000'
set @ProductName = '25000 SMS'
set @ProductDisplayName = '25000 SMS'
set @Price = 675.00
set @IDVarianteArticolo_Technorail = 100
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)


set @ProductCode = 'SMS-50000'
set @ProductName = '50000 SMS'
set @ProductDisplayName = '50000 SMS'
set @Price = 1260.00
set @IDVarianteArticolo_Technorail = 101
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = @ProductCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES (@ProductCode, @ProductName, 1, 1, @ProductSUBCategoryID, @ProductDisplayName)
SELECT @ProductID = [ProductID]  FROM [dbo].[COMM_Products] where [ProductCode] = @ProductCode
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID= @TechnorailMappingID and  ProductID = @ProductID )INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID],IDVarianteArticolo_Technorail) VALUES (@TechnorailMappingID,@ProductID,@TechnorailID,@IDVarianteArticolo_Technorail)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_PriceListElements] WHERE ProductID = @ProductID and PriceListID = @PriceListID ) INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES(@Price, 12, 1, 15, 2, @ProductID, 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)


----Rimangono su tabella:
----MANCA 15000 SMS

---------------------------------------------------------------------------------------------
------Inserisco la sottocategoria SMS-RIVENDITORI
----set @ProductSUBCategoryName = 'SMS-RIVENDITORI'
----set @ProductSUBCategoryCode = 'SMS RIVENDITORI'
----set @ParentCategoryID = @ProductCategoryID
----IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) VALUES(@ProductCategoryCode, @ProductCategoryName, @ParentCategoryID, 1)
----SELECT @ProductSUBCategoryID = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1 

---------------------------------------------------------------------------------------------
------Inserisco la sottocategoria SMS-TARGET
----set @ProductSUBCategoryName = 'SMS-TARGET'
----set @ProductSUBCategoryCode = 'SMS TARGET'
----set @ParentCategoryID = @ProductCategoryID
----IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1) INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) VALUES(@ProductCategoryCode, @ProductCategoryName, @ParentCategoryID, 1)
----SELECT @ProductSUBCategoryID = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = @ProductCategoryCode AND SellerSubjectID = 1 
----
------inserisco i prodotti e li mappo su technorail
----set @TechnorailID = 68




COMMIT
