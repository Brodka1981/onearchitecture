use ArubaCommSys

SET XACT_ABORT ON
BEGIN TRAN

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_UnitsOfMeasurement] WHERE Abbreviation = 'MBS') INSERT INTO [dbo].[COMM_UnitsOfMeasurement] ([UnitOfMeasurementID], [Abbreviation], [EnglishName]) VALUES (30, 'MBS', 'Mb/s')
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_UnitsOfMeasurement] WHERE Abbreviation = 'GBS') INSERT INTO [dbo].[COMM_UnitsOfMeasurement] ([UnitOfMeasurementID], [Abbreviation], [EnglishName]) VALUES (31, 'GBS', 'Gb/s')
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_UnitsOfMeasurement] WHERE Abbreviation = 'TBMONTH') INSERT INTO [dbo].[COMM_UnitsOfMeasurement] ([UnitOfMeasurementID], [Abbreviation], [EnglishName]) VALUES (32, 'TBMONTH', 'TB/month')

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF1bis' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF1bis' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '10', 30)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF2bis' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF2bis' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '100', 30)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF3bis' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF3bis' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '1', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF4' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF4' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '200', 30)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF5' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BF5' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '2', 31)

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC10bis' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC10bis' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '1', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC10bis' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_LIMIT') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC10bis' AND SellerSubjectID = 1), NULL, 'BAND_LIMIT', 'Bandwidth limit', '25', 32)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC11' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC11' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '1', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC11' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_LIMIT') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC11' AND SellerSubjectID = 1), NULL, 'BAND_LIMIT', 'Bandwidth limit', '100', 32)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC12' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC12' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '1', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC12' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_LIMIT') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC12' AND SellerSubjectID = 1), NULL, 'BAND_LIMIT', 'Bandwidth limit', '200', 32)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC13' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC13' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '2', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC13' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_LIMIT') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC13' AND SellerSubjectID = 1), NULL, 'BAND_LIMIT', 'Bandwidth limit', '250', 32)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC14' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_MAX') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC14' AND SellerSubjectID = 1), NULL, 'BAND_MAX', 'Bandwidth max', '10', 31)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductFeatures] WHERE ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC14' AND SellerSubjectID = 1) AND ProductFeatureCode = 'BAND_LIMIT') 
INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'BC14' AND SellerSubjectID = 1), NULL, 'BAND_LIMIT', 'Bandwidth limit', '1000', 32)


COMMIT
