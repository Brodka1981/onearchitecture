/*SET XACT_ABORT ON
BEGIN TRAN
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

--CATEGORIES--

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'NON-HST-ALIAS' AND [SellerSubjectID] = 4)
BEGIN
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('NON-HST-ALIAS', 'Non Hosting Alias', 134, 4);
END


--PRODUCTS--

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'DOM-REDIRECT' AND [SellerSubjectID] = 4)
BEGIN
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID])
	VALUES ('DOM-REDIRECT', 'Redirect Domain Registration', 1, 4, (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'NON-HST-ALIAS'));
END
ELSE
BEGIN
	UPDATE [dbo].[COMM_Products] SET [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'NON-HST-ALIAS' AND [SellerSubjectID] = 4)
	WHERE [ProductCode] = 'DOM-REDIRECT' 
	AND [SellerSubjectID] = 4 
END

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'DOM-ALIAS' AND [SellerSubjectID] = 4)
BEGIN
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID])
	VALUES ('DOM-ALIAS', 'Alias Domain Registration', 1, 4, (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'NON-HST-ALIAS'));
END
ELSE
BEGIN
	UPDATE [dbo].[COMM_Products] SET [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'NON-HST-ALIAS' AND [SellerSubjectID] = 4)
	WHERE [ProductCode] = 'DOM-ALIAS' 
	AND [SellerSubjectID] = 4 
END

COMMIT
GO
*/