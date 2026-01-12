USE [ArubaCommSys]
GO

IF EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionsCompanies') 
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionsCompanies] 	
END
GO

IF EXISTS (SELECT 1 FROM SYS.objects WHERE type = 'U' AND name = 'COMM_ConventionCompanyInvoiceData') 
   OR
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionCompanyInvoiceData')
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionCompanyInvoiceData] 
END
GO

IF EXISTS (SELECT 1 FROM SYS.objects WHERE type = 'U' AND name = 'COMM_ConventionPayerTypes') 
   OR
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionPayerTypes')
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes] 
END
GO

IF EXISTS (SELECT 1 FROM SYS.objects WHERE type = 'U' AND name = 'COMM_ConventionCompany') 
   OR
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionCompany')
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionCompany] 
END
GO