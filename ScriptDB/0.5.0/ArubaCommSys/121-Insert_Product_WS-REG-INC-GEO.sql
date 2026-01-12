/*SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

-- Insert Into COMM_Products --

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4)
BEGIN
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID])
	VALUES ('WS-REG-INC-GEO', 'Geographic Domain', 1, 4, (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'));
END


-- Insert Into COMM_PriceListElements --

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PriceListElements] WHERE [ProductID] = ((SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4)) AND [PricingTypeID] = 2)
BEGIN
	INSERT INTO [dbo].[COMM_PriceListElements] ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback])
	VALUES (7.37, 12, 12, 10, 2, (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 1, (SELECT [PriceListID] FROM COMM_PriceLists WHERE [CompanyID] = 4 AND [PriceListCode] = 'Default'), GETUTCDATE(), 'system', NULL, NULL, NULL);
END

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PriceListElements] WHERE [ProductID] = ((SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4)) AND [PricingTypeID] = 3)
BEGIN
	INSERT INTO [dbo].[COMM_PriceListElements] ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback])
	VALUES (7.37, 12, 12, 10, 3, (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 1, (SELECT [PriceListID] FROM COMM_PriceLists WHERE [CompanyID] = 4 AND [PriceListCode] = 'Default'), GETUTCDATE(), 'system', NULL, NULL, NULL);
END

-- Insert Into COMM_PriceListElements --

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductsPrevisioningTypes] WHERE [ProductID] = ((SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4)))
BEGIN
	INSERT INTO [dbo].[COMM_ProductsPrevisioningTypes] ([ProductID], [PrevisioningTypeID])
	VALUES ((SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO'), 1);
END

COMMIT
GO
*/