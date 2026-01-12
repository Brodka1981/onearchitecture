USE [ArubaCommSys]

SET XACT_ABORT ON
BEGIN TRAN

DECLARE @BrandID INT;
SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = 'Aruba' AND OwnerSubjectID = 1

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_VatRate] WHERE Rate = 0.22) INSERT INTO [dbo].[COMM_VatRate] ([VatRateID], [Rate]) VALUES (1, 0.22)
DECLARE @VatRateID INT;
SELECT @VatRateID = VatRateID FROM [dbo].[COMM_VatRate] WHERE Rate = 0.22


-- Insert category
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUD' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLOUD', 'Cloud Computing', NULL, 1)
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLOUDSRV', 'Servizi Cloud', NULL, 1)
	
-- Insert subcategory
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHVLC' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDPROHVLC', 'Risorse PRO hyperVLowCost', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROVW' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDPROVW', 'Risorse PRO VmWare', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPUBLIC' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDPUBLIC', 'Risorse Public Cloud', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDALTRISERVIZI', 'Altri Servizi/Risorse Cloud', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDBK', 'Cloud Backup', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDSTR', 'Cloud Object Storage', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDMONITORING' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDMONITORING', 'Cloud Monitoring', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDPRIVATE', 'Risorse Private Cloud', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHV' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDPROHV', 'Risorse PRO hyperV', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSERVSMART' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDSERVSMART', 'Cloud Server SMART', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDCMPT', 'Servizi Cloud Computing', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUDSRV' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDRICCRED_C' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_ProductCategories] ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES ('CLDRICCRED_C', 'Ricarica Credito', (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLOUD' AND SellerSubjectID = 1), 1)

-- Insert product
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCCPU' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVLCCPU', 'CPU HyperV-LowCost (Virtual CPU)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHVLC' AND SellerSubjectID = 1), 'CPU HyperV-LowCost (Virtual CPU)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCRAM' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVLCRAM', 'RAM HyperV-LowCost (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHVLC' AND SellerSubjectID = 1), 'RAM HyperV-LowCost (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCHDD' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVLCHDD', 'Hard Disk HyperV-LowCost (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHVLC' AND SellerSubjectID = 1), 'Hard Disk HyperV-LowCost (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRCPU' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDVMWRCPU', 'CPU VmWare (Virtual CPU)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROVW' AND SellerSubjectID = 1), 'CPU VmWare (Virtual CPU)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRRAM' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDVMWRRAM', 'RAM VmWare (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROVW' AND SellerSubjectID = 1), 'RAM VmWare (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRHDD' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDVMWRHDD', 'Hard Disk VmWare (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROVW' AND SellerSubjectID = 1), 'Hard Disk VmWare (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBIP' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPUBIP', 'Public IP', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPUBLIC' AND SellerSubjectID = 1), 'Public IP')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBVSW' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPUBVSW', 'Virtual Switch', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPUBLIC' AND SellerSubjectID = 1), 'Virtual Switch')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPF' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPUBFTPF', 'FTP free 50GB', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPUBLIC' AND SellerSubjectID = 1), 'FTP free 50GB')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPA' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPUBFTPA', 'FTP aggiuntivo (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPUBLIC' AND SellerSubjectID = 1), 'FTP aggiuntivo (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASSIST' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDASSIST', 'Assistenza', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Assistenza')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDCONSUL' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDCONSUL', 'Consulenza', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Consulenza')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSETUP' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSETUP', 'Set up/importazione', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Set up/importazione')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDNOTISMS' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDNOTISMS', 'Notifica sms', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Notifica sms')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLOADBAL' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDLOADBAL', 'Load Balancer', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Load Balancer')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRINIZ' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTRINIZ', 'Unified Storage pacchetto iniziale 100GB', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Unified Storage pacchetto iniziale 100GB')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRAGG' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTRAGG', 'Unified Storage spazio aggiuntivo 100GB', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Unified Storage spazio aggiuntivo 100GB')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDINTIBR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDINTIBR', 'Interconnessione Ibrida', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDALTRISERVIZI' AND SellerSubjectID = 1), 'Interconnessione Ibrida')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK50' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK50', 'Backup 50', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 50')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK100' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK100', 'Backup 100', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 100')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK250' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK250', 'Backup 250', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 250')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK500' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK500', 'Backup 500', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 500')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK1K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK1K', 'Backup 1000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 1000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK2.5K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK2.5K', 'Backup 2500', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 2500')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK5K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK5K', 'Backup 5000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 5000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK10K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK10K', 'Backup 10000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 10000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK20K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBK20K', 'Backup 20000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDBK' AND SellerSubjectID = 1), 'Backup 20000')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR100' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR100', 'Object Storage 100', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 100')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR250' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR250', 'Object Storage 250', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 250')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR500' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR500', 'Object Storage 500', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 500')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR1K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR1K', 'Object Storage 1000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 1000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR2K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR2K', 'Object Storage 2000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 2000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR5K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR5K', 'Object Storage 5000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 5000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR10K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR10K', 'Object Storage 10000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 10000')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR20K' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSTR20K', 'Object Storage 20000', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSTR' AND SellerSubjectID = 1), 'Object Storage 20000')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONFREE' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDMONFREE', 'Monitoring Free', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDMONITORING' AND SellerSubjectID = 1), 'Monitoring Free')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONBASE' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDMONBASE', 'Monitoring Base', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDMONITORING' AND SellerSubjectID = 1), 'Monitoring Base')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONADV' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDMONADV', 'Monitoring Advanced', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDMONITORING' AND SellerSubjectID = 1), 'Monitoring Advanced')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONPREM' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDMONPREM', 'Monitoring Premium', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDMONITORING' AND SellerSubjectID = 1), 'Monitoring Premium')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVCPU' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVCPU', 'Cpu (GHz)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Cpu (GHz)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRAM' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRAM', 'Ram (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Ram (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSNR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSSNR', 'Storage silver non replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage silver non replicato (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSSR', 'Storage silver replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage silver replicato (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGNR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSGNR', 'Storage gold non replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage gold non replicato (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSGR', 'Storage gold replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage gold replicato (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPNR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSPNR', 'Storage platinum non replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage platinum non replicato (GB)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVSPR', 'Storage platinum replicato (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Storage platinum replicato (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGES' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVGES', 'Gateway EDGE Standard', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Gateway EDGE Standard')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEA' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVGEA', 'Gateway EDGE Avanzato', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Gateway EDGE Avanzato')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEF' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVGEF', 'Gateway EDGE Full', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Gateway EDGE Full')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVIP', 'IP pubblico su rete condivisa', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'IP pubblico su rete condivisa')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVVXL' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVVXL', 'VXLAN', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'VXLAN')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD28' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRD28', 'Rete dedicata /28 (11 IP utili)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Rete dedicata /28 (11 IP utili)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD27' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRD27', 'Rete dedicata /27 (27 IP utili)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Rete dedicata /27 (27 IP utili)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD26' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRD26', 'Rete dedicata /26 (59 IP utili)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Rete dedicata /26 (59 IP utili)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD25' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRD25', 'Rete dedicata /25 (123 IP utili)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Rete dedicata /25 (123 IP utili)')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD24' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVRD24', 'Rete dedicata /24 (251 IP utili)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Rete dedicata /24 (251 IP utili)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVDRS' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVDRS', 'DraaS (Zerto) Licenza 1VM', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'DraaS (Zerto) Licenza 1VM')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVABB' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRVABB', 'Acronis Baremetal Backup Licenza 1VM e 200GB', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPRIVATE' AND SellerSubjectID = 1), 'Acronis Baremetal Backup Licenza 1VM e 200GB')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVVCPU' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVVCPU', 'CPU HyperV (Virtual CPU)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHV' AND SellerSubjectID = 1), 'CPU HyperV (Virtual CPU)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVRAM' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVRAM', 'RAM HyperV (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHV' AND SellerSubjectID = 1), 'RAM HyperV (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVHDD' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDHVHDD', 'Hard Disk HyperV (GB)', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDPROHV' AND SellerSubjectID = 1), 'Hard Disk HyperV (GB)')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_S' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSMRT_S', 'Cloud Server SMART Small', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSERVSMART' AND SellerSubjectID = 1), 'Cloud Server SMART Small')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_M' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSMRT_M', 'Cloud Server SMART Medium', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSERVSMART' AND SellerSubjectID = 1), 'Cloud Server SMART Medium')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_L' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSMRT_L', 'Cloud Server SMART Large', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSERVSMART' AND SellerSubjectID = 1), 'Cloud Server SMART Large')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_XL' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSMRT_XL', 'Cloud Server SMART ExtraLarge', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDSERVSMART' AND SellerSubjectID = 1), 'Cloud Server SMART ExtraLarge')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVPRO' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSRVPRO', 'Cloud Server PRO', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Server PRO')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVSMRT' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDSRVSMRT', 'Cloud Server SMART', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Server SMART')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRV' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDPRV', 'Cloud Privato', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Privato')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBACKUP' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDBACKUP', 'Cloud Backup', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Backup')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMON' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDMON', 'Cloud Monitoring', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Monitoring')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDOBJSTR' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDOBJSTR', 'Cloud Object Storage', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Object Storage')
	
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASRC' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDASRC', 'Altri Servizi / Risorse cloud', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Altri Servizi / Risorse cloud')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLICSFT' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDLICSFT', 'Licenze Software', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Licenze Software')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDRICCRED' AND SellerSubjectID = 1) 
	INSERT INTO [dbo].[COMM_Products] ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES ('CLDRICCRED', 'Ricarica Credito', @VatRateID, 1, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDRICCRED_C' AND SellerSubjectID = 1), 'Ricarica Credito')


-- Insert base configuration
IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') 
	INSERT INTO [dbo].[COMM_BaseConfigurations] ([BrandID], [CategoryID], [Name], [DisplayName], [MainProductCode]) 
	VALUES (@BrandID, (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'CLDCMPT' AND SellerSubjectID = 1), 'Cloud Privato', 'Cloud Privato', 'CLDPRV')

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVCPU' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVCPU' AND SellerSubjectID = 1), 16)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRAM' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRAM' AND SellerSubjectID = 1), 32)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGR' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGR' AND SellerSubjectID = 1), 420)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGES' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGES' AND SellerSubjectID = 1), 1)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1), 5)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVVXL' AND SellerSubjectID = 1)) 
	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] ([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES ((SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'CLDPRV'), (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVVXL' AND SellerSubjectID = 1), 5)



IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVPRO' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVPRO' AND SellerSubjectID = 1), 3181)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVSMRT' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSRVSMRT' AND SellerSubjectID = 1), 3182)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRV' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRV' AND SellerSubjectID = 1), 3183)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBACKUP' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBACKUP' AND SellerSubjectID = 1), 3184)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMON' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMON' AND SellerSubjectID = 1), 3185)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDOBJSTR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDOBJSTR' AND SellerSubjectID = 1), 3186)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASRC' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASRC' AND SellerSubjectID = 1), 3187)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLICSFT' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLICSFT' AND SellerSubjectID = 1), 3188)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_S' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_S' AND SellerSubjectID = 1), 3189)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_M' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_M' AND SellerSubjectID = 1), 3190)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_L' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_L' AND SellerSubjectID = 1), 3191)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_XL' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSMRT_XL' AND SellerSubjectID = 1), 3192)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVVCPU' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVVCPU' AND SellerSubjectID = 1), 3193)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVRAM' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVRAM' AND SellerSubjectID = 1), 3194)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVHDD' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVHDD' AND SellerSubjectID = 1), 3195)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCCPU' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCCPU' AND SellerSubjectID = 1), 3196)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCRAM' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCRAM' AND SellerSubjectID = 1), 3197)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCHDD' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDHVLCHDD' AND SellerSubjectID = 1), 3198)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRCPU' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRCPU' AND SellerSubjectID = 1), 3199)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRRAM' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRRAM' AND SellerSubjectID = 1), 3200)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRHDD' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDVMWRHDD' AND SellerSubjectID = 1), 3201)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBIP' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBIP' AND SellerSubjectID = 1), 3202)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBVSW' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBVSW' AND SellerSubjectID = 1), 3203)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPF' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPF' AND SellerSubjectID = 1), 3204)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPA' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPUBFTPA' AND SellerSubjectID = 1), 3205)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVCPU' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVCPU' AND SellerSubjectID = 1), 3206)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRAM' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRAM' AND SellerSubjectID = 1), 3207)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSNR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSNR' AND SellerSubjectID = 1), 3208)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSR' AND SellerSubjectID = 1), 3209)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGNR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGNR' AND SellerSubjectID = 1), 3210)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSGR' AND SellerSubjectID = 1), 3211)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPNR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPNR' AND SellerSubjectID = 1), 3212)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSPR' AND SellerSubjectID = 1), 3213)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGES' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGES' AND SellerSubjectID = 1), 3214)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEA' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEA' AND SellerSubjectID = 1), 3215)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEF' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVGEF' AND SellerSubjectID = 1), 3216)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVIP' AND SellerSubjectID = 1), 3217)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVVXL' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVVXL' AND SellerSubjectID = 1), 3218)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD28' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD28' AND SellerSubjectID = 1), 3219)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD27' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD27' AND SellerSubjectID = 1), 3220)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD26' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD26' AND SellerSubjectID = 1), 3221)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD25' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD25' AND SellerSubjectID = 1), 3222)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD24' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVRD24' AND SellerSubjectID = 1), 3223)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVDRS' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVDRS' AND SellerSubjectID = 1), 3224)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVABB' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVABB' AND SellerSubjectID = 1), 3225)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASSIST' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDASSIST' AND SellerSubjectID = 1), 3226)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDCONSUL' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDCONSUL' AND SellerSubjectID = 1), 3227)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSETUP' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSETUP' AND SellerSubjectID = 1), 3228)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDNOTISMS' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDNOTISMS' AND SellerSubjectID = 1), 3229)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLOADBAL' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDLOADBAL' AND SellerSubjectID = 1), 3230)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRINIZ' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRINIZ' AND SellerSubjectID = 1), 3231)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRAGG' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTRAGG' AND SellerSubjectID = 1), 3232)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDINTIBR' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDINTIBR' AND SellerSubjectID = 1), 3233)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK50' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK50' AND SellerSubjectID = 1), 3234)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK100' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK100' AND SellerSubjectID = 1), 3235)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK250' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK250' AND SellerSubjectID = 1), 3236)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK500' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK500' AND SellerSubjectID = 1), 3237)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK1K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK1K' AND SellerSubjectID = 1), 3238)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK2.5K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK2.5K' AND SellerSubjectID = 1), 3239)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK5K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK5K' AND SellerSubjectID = 1), 3240)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK10K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK10K' AND SellerSubjectID = 1), 3241)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK20K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDBK20K' AND SellerSubjectID = 1), 3242)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONFREE' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONFREE' AND SellerSubjectID = 1), 3243)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONBASE' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONBASE' AND SellerSubjectID = 1), 3244)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONADV' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONADV' AND SellerSubjectID = 1), 3245)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONPREM' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDMONPREM' AND SellerSubjectID = 1), 3246)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR100' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR100' AND SellerSubjectID = 1), 3247)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR250' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR250' AND SellerSubjectID = 1), 3248)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR500' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR500' AND SellerSubjectID = 1), 3249)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR1K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR1K' AND SellerSubjectID = 1), 3250)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR2K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR2K' AND SellerSubjectID = 1), 3251)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR5K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR5K' AND SellerSubjectID = 1), 3252)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR10K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR10K' AND SellerSubjectID = 1), 3253)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR20K' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDSTR20K' AND SellerSubjectID = 1), 3254)

IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDRICCRED' AND SellerSubjectID = 1)) 
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings] ([MappingTypeID], [ProductID], [TechnorailID]) VALUES (1, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDRICCRED' AND SellerSubjectID = 1), 1644)


COMMIT