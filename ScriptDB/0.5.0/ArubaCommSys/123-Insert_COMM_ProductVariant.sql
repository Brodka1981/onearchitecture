/*SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ABRUZZO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ABRUZZO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.abruzzo.it', '.abruzzo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ABR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ABR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.abr.it', '.abr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BASILICATA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BASILICATA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.basilicata.it', '.basilicata.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LUCANIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LUCANIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lucania.it', '.lucania.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BAS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BAS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bas.it', '.bas.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CALABRIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CALABRIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.calabria.it', '.calabria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CAL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CAL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cal.it', '.cal.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CAMPANIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CAMPANIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.campania.it', '.campania.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CAM-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CAM-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cam.it', '.cam.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EMILIA-ROMAGNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EMILIA-ROMAGNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.emilia-romagna.it', '.emilia-romagna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EMILIAROMAGNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EMILIAROMAGNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.emiliaromagna.it', '.emiliaromagna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EMR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EMR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.emr.it', '.emr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VE-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VE-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-ve-giulia.it', '.friuli-ve-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVEGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVEGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivegiulia.it', '.friulivegiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VEGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VEGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-vegiulia.it', '.friuli-vegiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVE-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVE-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulive-giulia.it', '.friulive-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVENEZIAGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVENEZIAGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuliveneziagiulia.it', '.friuliveneziagiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VENEZIAGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VENEZIAGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-veneziagiulia.it', '.friuli-veneziagiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVENEZIA-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVENEZIA-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivenezia-giulia.it', '.friulivenezia-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivgiulia.it', '.friulivgiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EMILIAROMAGNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EMILIAROMAGNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.emiliaromagna.it', '.emiliaromagna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EMR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EMR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.emr.it', '.emr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VE-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VE-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-ve-giulia.it', '.friuli-ve-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVEGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVEGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivegiulia.it', '.friulivegiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VEGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VEGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-vegiulia.it', '.friuli-vegiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVE-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVE-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulive-giulia.it', '.friulive-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVENEZIAGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVENEZIAGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuliveneziagiulia.it', '.friuliveneziagiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VENEZIAGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VENEZIAGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-veneziagiulia.it', '.friuli-veneziagiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVENEZIA-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVENEZIA-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivenezia-giulia.it', '.friulivenezia-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VENEZIA-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VENEZIA-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-venezia-giulia.it', '.friuli-venezia-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIVGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIVGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friulivgiulia.it', '.friulivgiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-VGIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-VGIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-vgiulia.it', '.friuli-vgiulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULIV-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULIV-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuliv-giulia.it', '.friuliv-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FRIULI-V-GIULIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FRIULI-V-GIULIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.friuli-v-giulia.it', '.friuli-v-giulia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FVG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FVG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fvg.it', '.fvg.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LAZIO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LAZIO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lazio.it', '.lazio.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LAZ-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LAZ-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.laz.it', '.laz.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LIGURIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LIGURIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.liguria.it', '.liguria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LIG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LIG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lig.it', '.lig.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LOMBARDIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LOMBARDIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lombardia.it', '.lombardia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LOMBARDY-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LOMBARDY-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lombardy.it', '.lombardy.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LOM-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LOM-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lom.it', '.lom.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MARCHE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MARCHE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.marche.it', '.marche.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MAR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MAR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mar.it', '.mar.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MOLISE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MOLISE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.molise.it', '.molise.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MOL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MOL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mol.it', '.mol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PIEMONTE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PIEMONTE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.piemonte.it', '.piemonte.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PIEDMONT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PIEDMONT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.piedmont.it', '.piedmont.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PMN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PMN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pmn.it', '.pmn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PUGLIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PUGLIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.puglia.it', '.puglia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PUG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PUG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pug.it', '.pug.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SARDEGNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SARDEGNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sardegna.it', '.sardegna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SARDINIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SARDINIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sardinia.it', '.sardinia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SAR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SAR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sar.it', '.sar.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SICILIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SICILIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sicilia.it', '.sicilia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SICILY-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SICILY-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sicily.it', '.sicily.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SIC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SIC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sic.it', '.sic.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TOSCANA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TOSCANA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.toscana.it', '.toscana.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TUSCANY-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TUSCANY-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tuscany.it', '.tuscany.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TOS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TOS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tos.it', '.tos.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino.it', '.trentino.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-A-ADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-A-ADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-a-adige.it', '.trentino-a-adige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOAADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOAADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinoaadige.it', '.trentinoaadige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-S-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-S-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-s-tirol.it', '.trentino-s-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOSTIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOSTIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinostirol.it', '.trentinostirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-S-TYROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-S-TYROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-s-tyrol.it', '.trentino-s-tyrol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOSTYROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOSTYROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinostyrol.it', '.trentinostyrol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-AADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-AADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-aadige.it', '.trentino-aadige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOA-ADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOA-ADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinoa-adige.it', '.trentinoa-adige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOALTOADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOALTOADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinoaltoadige.it', '.trentinoaltoadige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-ALTOADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-ALTOADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-altoadige.it', '.trentino-altoadige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOALTO-ADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOALTO-ADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinoalto-adige.it', '.trentinoalto-adige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-ALTO-ADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-ALTO-ADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-alto-adige.it', '.trentino-alto-adige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-STIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-STIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-stirol.it', '.trentino-stirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOS-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOS-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinos-tirol.it', '.trentinos-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-SUDTIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-SUDTIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-sudtirol.it', '.trentino-sudtirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOSUD-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOSUD-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinosud-tirol.it', '.trentinosud-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-SUD-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-SUD-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-sud-tirol.it', '.trentino-sud-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOSUEDTIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOSUEDTIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinosuedtirol.it', '.trentinosuedtirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-SUEDTIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-SUEDTIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-suedtirol.it', '.trentino-suedtirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINOSUED-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINOSUED-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentinosued-tirol.it', '.trentinosued-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTINO-SUED-TIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTINO-SUED-TIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trentino-sued-tirol.it', '.trentino-sued-tirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ALTO-ADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ALTO-ADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.alto-adige.it', '.alto-adige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ALTOADIGE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ALTOADIGE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.altoadige.it', '.altoadige.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SUEDTIROL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SUEDTIROL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.suedtirol.it', '.suedtirol.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TAA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TAA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.taa.it', '.taa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'UMBRIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('UMBRIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.umbria.it', '.umbria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'UMB-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('UMB-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.umb.it', '.umb.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLE-AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLE-AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valle-aosta.it', '.valle-aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLEAOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLEAOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valleaosta.it', '.valleaosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLEE-AOSTE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLEE-AOSTE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vallee-aoste.it', '.vallee-aoste.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLEEAOSTE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLEEAOSTE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valleeaoste.it', '.valleeaoste.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALDAOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALDAOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valdaosta.it', '.valdaosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VAL-DAOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VAL-DAOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.val-daosta.it', '.val-daosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALD-AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALD-AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vald-aosta.it', '.vald-aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VAL-D-AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VAL-D-AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.val-d-aosta.it', '.val-d-aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLEDAOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLEDAOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valledaosta.it', '.valledaosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLE-DAOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLE-DAOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valle-daosta.it', '.valle-daosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLED-AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLED-AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valled-aosta.it', '.valled-aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VALLE-D-AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VALLE-D-AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.valle-d-aosta.it', '.valle-d-aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AOSTA-VALLEY-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AOSTA-VALLEY-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.aosta-valley.it', '.aosta-valley.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AOSTAVALLEY-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AOSTAVALLEY-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.aostavalley.it', '.aostavalley.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VAO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VAO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vao.it', '.vao.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VDA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VDA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vda.it', '.vda.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VENETO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VENETO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.veneto.it', '.veneto.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VEN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VEN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ven.it', '.ven.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LAQUILA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LAQUILA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.laquila.it', '.laquila.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AQ-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AQ-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.aq.it', '.aq.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CHIETI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CHIETI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.chieti.it', '.chieti.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CH-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CH-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ch.it', '.ch.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PESCARA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PESCARA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pescara.it', '.pescara.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pe.it', '.pe.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TERAMO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TERAMO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.teramo.it', '.teramo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.te.it', '.te.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-ABRUZZO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MATERA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MATERA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.matera.it', '.matera.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mt.it', '.mt.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'POTENZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('POTENZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.potenza.it', '.potenza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PZ-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PZ-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pz.it', '.pz.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-BASILICATA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'COSENZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('COSENZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cosenza.it', '.cosenza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cs.it', '.cs.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CATANZARO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CATANZARO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.catanzaro.it', '.catanzaro.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CZ-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CZ-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cz.it', '.cz.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CROTONE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CROTONE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.crotone.it', '.crotone.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'KR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('KR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.kr.it', '.kr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'REGGIO-CALABRIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('REGGIO-CALABRIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.reggio-calabria.it', '.reggio-calabria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'REGGIOCALABRIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('REGGIOCALABRIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.reggiocalabria.it', '.reggiocalabria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rc.it', '.rc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VIBO-VALENTIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VIBO-VALENTIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vibo-valentia.it', '.vibo-valentia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VIBOVALENTIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VIBOVALENTIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vibovalentia.it', '.vibovalentia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VV-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VV-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vv.it', '.vv.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CALABRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AVELLINO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AVELLINO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.avellino.it', '.avellino.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AV-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AV-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.av.it', '.av.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BENEVENTO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BENEVENTO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.benevento.it', '.benevento.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bn.it', '.bn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CASERTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CASERTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.caserta.it', '.caserta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ce.it', '.ce.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NAPOLI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NAPOLI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.napoli.it', '.napoli.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NAPLES-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NAPLES-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.naples.it', '.naples.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.na.it', '.na.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SALERNO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SALERNO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.salerno.it', '.salerno.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sa.it', '.sa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-CAMPANIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BOLOGNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BOLOGNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bologna.it', '.bologna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bo.it', '.bo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FERRARA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FERRARA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ferrara.it', '.ferrara.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fe.it', '.fe.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FORLI-CESENA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FORLI-CESENA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.forli-cesena.it', '.forli-cesena.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FORLICESENA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FORLICESENA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.forlicesena.it', '.forlicesena.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fc.it', '.fc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MODENA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MODENA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.modena.it', '.modena.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mo.it', '.mo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PARMA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PARMA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.parma.it', '.parma.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pr.it', '.pr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PIACENZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PIACENZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.piacenza.it', '.piacenza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pc.it', '.pc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RAVENNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RAVENNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ravenna.it', '.ravenna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ra.it', '.ra.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'REGGIO-EMILIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('REGGIO-EMILIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.reggio-emilia.it', '.reggio-emilia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'REGGIOEMILIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('REGGIOEMILIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.reggioemilia.it', '.reggioemilia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.re.it', '.re.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RIMINI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RIMINI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rimini.it', '.rimini.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rn.it', '.rn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-EMILIA-ROMAGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GORIZIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GORIZIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.gorizia.it', '.gorizia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.go.it', '.go.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PORDENONE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PORDENONE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pordenone.it', '.pordenone.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pn.it', '.pn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRIESTE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRIESTE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trieste.it', '.trieste.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ts.it', '.ts.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'UDINE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('UDINE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.udine.it', '.udine.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'UD-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('UD-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ud.it', '.ud.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-FRIULI-VENEZIA-GIULIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FROSINONE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FROSINONE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.frosinone.it', '.frosinone.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fr.it', '.fr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LATINA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LATINA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.latina.it', '.latina.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lt.it', '.lt.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RIETI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RIETI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rieti.it', '.rieti.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ri.it', '.ri.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ROMA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ROMA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.roma.it', '.roma.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ROME-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ROME-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rome.it', '.rome.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RM-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RM-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rm.it', '.rm.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VITERBO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VITERBO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.viterbo.it', '.viterbo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vt.it', '.vt.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LAZIO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GENOVA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GENOVA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.genova.it', '.genova.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GENOA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GENOA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.genoa.it', '.genoa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ge.it', '.ge.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'IMPERIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('IMPERIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.imperia.it', '.imperia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'IM-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('IM-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.im.it', '.im.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LA-SPEZIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LA-SPEZIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.la-spezia.it', '.la-spezia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LASPEZIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LASPEZIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.laspezia.it', '.laspezia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SP-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SP-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sp.it', '.sp.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SAVONA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SAVONA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.savona.it', '.savona.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SV-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SV-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sv.it', '.sv.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LIGURIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BERGAMO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BERGAMO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bergamo.it', '.bergamo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bg.it', '.bg.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BRESCIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BRESCIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.brescia.it', '.brescia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bs.it', '.bs.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'COMO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('COMO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.como.it', '.como.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.co.it', '.co.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CREMONA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CREMONA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cremona.it', '.cremona.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cr.it', '.cr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LECCO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LECCO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lecco.it', '.lecco.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lc.it', '.lc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LODI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LODI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lodi.it', '.lodi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lo.it', '.lo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MANTOVA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MANTOVA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mantova.it', '.mantova.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mn.it', '.mn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MILANO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MILANO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.milano.it', '.milano.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MILAN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MILAN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.milan.it', '.milan.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mi.it', '.mi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MONZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MONZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.monza.it', '.monza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MONZABRIANZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MONZABRIANZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.monzabrianza.it', '.monzabrianza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MONZA-BRIANZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MONZA-BRIANZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.monza-brianza.it', '.monza-brianza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MB-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MB-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mb.it', '.mb.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PAVIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PAVIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pavia.it', '.pavia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PV-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PV-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pv.it', '.pv.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SONDRIO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SONDRIO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sondrio.it', '.sondrio.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.so.it', '.so.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VARESE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VARESE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.varese.it', '.varese.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.va.it', '.va.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-LOMBARDIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ANCONA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ANCONA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ancona.it', '.ancona.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.an.it', '.an.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ASCOLI-PICENO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ASCOLI-PICENO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ascoli-piceno.it', '.ascoli-piceno.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ASCOLIPICENO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ASCOLIPICENO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ascolipiceno.it', '.ascolipiceno.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AP-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AP-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ap.it', '.ap.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FERMO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FERMO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fermo.it', '.fermo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FM-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FM-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fm.it', '.fm.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MACERATA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MACERATA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.macerata.it', '.macerata.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mc.it', '.mc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PESARO-URBINO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PESARO-URBINO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pesaro-urbino.it', '.pesaro-urbino.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PESAROURBINO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PESAROURBINO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pesarourbino.it', '.pesarourbino.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PU-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PU-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pu.it', '.pu.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MARCHE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CAMPOBASSO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CAMPOBASSO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.campobasso.it', '.campobasso.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CB-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CB-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cb.it', '.cb.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ISERNIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ISERNIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.isernia.it', '.isernia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'IS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('IS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.is.it', '.is.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-MOLISE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ALESSANDRIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ALESSANDRIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.alessandria.it', '.alessandria.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.al.it', '.al.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ASTI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ASTI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.asti.it', '.asti.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.at.it', '.at.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BIELLA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BIELLA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.biella.it', '.biella.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bi.it', '.bi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CUNEO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CUNEO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cuneo.it', '.cuneo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cn.it', '.cn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NOVARA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NOVARA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.novara.it', '.novara.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.no.it', '.no.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TORINO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TORINO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.torino.it', '.torino.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TURIN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TURIN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.turin.it', '.turin.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.to.it', '.to.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VERBANIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VERBANIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.verbania.it', '.verbania.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VB-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VB-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vb.it', '.vb.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VERCELLI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VERCELLI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vercelli.it', '.vercelli.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VC-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VC-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vc.it', '.vc.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PIEMONTE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BARI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BARI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bari.it', '.bari.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ba.it', '.ba.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BARLETTAANDRIATRANI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BARLETTAANDRIATRANI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.barlettaandriatrani.it', '.barlettaandriatrani.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BARLETTA-ANDRIA-TRANI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BARLETTA-ANDRIA-TRANI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.barletta-andria-trani.it', '.barletta-andria-trani.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bt.it', '.bt.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BRINDISI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BRINDISI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.brindisi.it', '.brindisi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.br.it', '.br.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FOGGIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FOGGIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.foggia.it', '.foggia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fg.it', '.fg.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LECCE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LECCE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lecce.it', '.lecce.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.le.it', '.le.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TARANTO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TARANTO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.taranto.it', '.taranto.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ta.it', '.ta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-PUGLIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CAGLIARI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CAGLIARI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cagliari.it', '.cagliari.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ca.it', '.ca.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CARBONIAIGLESIAS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CARBONIAIGLESIAS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.carboniaiglesias.it', '.carboniaiglesias.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CARBONIA-IGLESIAS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CARBONIA-IGLESIAS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.carbonia-iglesias.it', '.carbonia-iglesias.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ci.it', '.ci.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MEDIOCAMPIDANO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MEDIOCAMPIDANO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.mediocampidano.it', '.mediocampidano.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MEDIO-CAMPIDANO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MEDIO-CAMPIDANO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.medio-campidano.it', '.medio-campidano.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vs.it', '.vs.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NUORO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NUORO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.nuoro.it', '.nuoro.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'NU-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('NU-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.nu.it', '.nu.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OGLIASTRA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OGLIASTRA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ogliastra.it', '.ogliastra.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.og.it', '.og.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OLBIATEMPIO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OLBIATEMPIO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.olbiatempio.it', '.olbiatempio.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OLBIA-TEMPIO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OLBIA-TEMPIO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.olbia-tempio.it', '.olbia-tempio.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ot.it', '.ot.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ORISTANO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ORISTANO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.oristano.it', '.oristano.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'OR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('OR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.or.it', '.or.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SASSARI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SASSARI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sassari.it', '.sassari.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ss.it', '.ss.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SARDEGNA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AGRIGENTO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AGRIGENTO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.agrigento.it', '.agrigento.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ag.it', '.ag.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CALTANISSETTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CALTANISSETTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.caltanissetta.it', '.caltanissetta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.cl.it', '.cl.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CATANIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CATANIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.catania.it', '.catania.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'CT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('CT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ct.it', '.ct.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ENNA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ENNA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.enna.it', '.enna.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'EN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('EN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.en.it', '.en.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MESSINA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MESSINA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.messina.it', '.messina.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ME-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ME-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.me.it', '.me.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PALERMO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PALERMO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.palermo.it', '.palermo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pa.it', '.pa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RAGUSA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RAGUSA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ragusa.it', '.ragusa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rg.it', '.rg.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SIRACUSA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SIRACUSA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.siracusa.it', '.siracusa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.sr.it', '.sr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRAPANI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRAPANI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trapani.it', '.trapani.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TP-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TP-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tp.it', '.tp.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-SICILIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AREZZO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AREZZO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.arezzo.it', '.arezzo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ar.it', '.ar.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FIRENZE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FIRENZE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.firenze.it', '.firenze.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FLORENCE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FLORENCE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.florence.it', '.florence.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'FI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('FI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.fi.it', '.fi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GROSSETO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GROSSETO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.grosseto.it', '.grosseto.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'GR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('GR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.gr.it', '.gr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LIVORNO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LIVORNO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.livorno.it', '.livorno.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.li.it', '.li.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LUCCA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LUCCA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lucca.it', '.lucca.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'LU-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('LU-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.lu.it', '.lu.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MASSA-CARRARA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MASSA-CARRARA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.massa-carrara.it', '.massa-carrara.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MASSACARRARA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MASSACARRARA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.massacarrara.it', '.massacarrara.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'MS-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('MS-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ms.it', '.ms.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PISA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PISA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pisa.it', '.pisa.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pi.it', '.pi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PISTOIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PISTOIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pistoia.it', '.pistoia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PT-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PT-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pt.it', '.pt.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PRATO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PRATO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.prato.it', '.prato.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.po.it', '.po.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SIENA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SIENA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.siena.it', '.siena.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'SI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('SI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.si.it', '.si.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TOSCANA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BOLZANO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BOLZANO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bolzano.it', '.bolzano.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BOZEN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BOZEN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bozen.it', '.bozen.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BALSAN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BALSAN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.balsan.it', '.balsan.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BZ-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BZ-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bz.it', '.bz.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TRENTO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TRENTO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.trento.it', '.trento.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TN-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TN-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tn.it', '.tn.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-TRENTINO-ALTOADIGE'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PERUGIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PERUGIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.perugia.it', '.perugia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PG-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PG-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pg.it', '.pg.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TERNI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TERNI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.terni.it', '.terni.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tr.it', '.tr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-UMBRIA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AOSTA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AOSTA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.aosta.it', '.aosta.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AOSTE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AOSTE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.aoste.it', '.aoste.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'AO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('AO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ao.it', '.ao.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VALLE-DAOSTA'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BELLUNO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BELLUNO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.belluno.it', '.belluno.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'BL-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('BL-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.bl.it', '.bl.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PADOVA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PADOVA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.padova.it', '.padova.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PADUA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PADUA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.padua.it', '.padua.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'PD-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('PD-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.pd.it', '.pd.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'ROVIGO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('ROVIGO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.rovigo.it', '.rovigo.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'RO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('RO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ro.it', '.ro.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TREVISO-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TREVISO-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.treviso.it', '.treviso.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'TV-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('TV-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.tv.it', '.tv.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VENEZIA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VENEZIA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.venezia.it', '.venezia.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VENICE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VENICE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.venice.it', '.venice.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VE-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VE-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.ve.it', '.ve.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VERONA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VERONA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.verona.it', '.verona.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VR-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VR-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vr.it', '.vr.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VICENZA-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VICENZA-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vicenza.it', '.vicenza.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = 'VI-IT' AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
BEGIN
 INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
 VALUES ('VI-IT', (SELECT [ProductID] FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-REG-INC-GEO' AND [SellerSubjectID] = 4), 'dominio.vi.it', '.vi.it', (SELECT [ProductCategoryID] FROM [dbo].[COMM_ProductCategories] WHERE [ProductCategoryCode] = 'GEO-DOM-VENETO'))
END


COMMIT
GO
*/