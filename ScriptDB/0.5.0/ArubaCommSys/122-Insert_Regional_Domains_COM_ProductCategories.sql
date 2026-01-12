/*SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM', 'Region Domains', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'DOMAINS' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-ABRUZZO', 'Region Domains Abruzzo', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-BASILICATA', 'Region Domains Basilicata', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-CALABRIA', 'Region Domains Calabria', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-CAMPANIA', 'Region Domains Campania', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-EMILIA-ROMAGNA', 'Region Domains Emilia Romagna', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-FRIULI-VENEZIA-GIULIA', 'Region Domains Friuli Venezia Giulia', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-LAZIO', 'Region Domains Lazio', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-LIGURIA', 'Region Domains Liguria', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-LOMBARDIA', 'Region Domains Lombardia', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-MARCHE', 'Region Domains Marche', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-MOLISE', 'Region Domains Molise', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-PIEMONTE', 'Region Domains Piemonte', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-PUGLIA', 'Region Domains Puglia', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-SARDEGNA', 'Region Domains Sardegna', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-SICILIA', 'Region Domains Sicilia', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-TOSCANA', 'Region Domains Toscana', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-TRENTINO-ALTOADIGE', 'Region Domains Trentino Altoadige', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-UMBRIA', 'Region Domains Umbria', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-VALLE-DAOSTA', 'Region Domains Valle D''Aosta', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO' AND [SellerSubjectID] = 4)
BEGIN
 INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID])
 VALUES ('GEO-DOM-VENETO', 'Region Domains Veneto', (SELECT [ProductCategoryID] FROM [COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM' AND [SellerSubjectID] = 4), 4)
END


COMMIT
GO
*/