USE [ArubaCommSys]
GO

IF EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionsCompanies') 
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionsCompanies] 	
END
GO

IF EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_Conventions') AND
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionCompany') AND
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionPayerTypes')
BEGIN
	CREATE TABLE [ArubaCommSys].[dbo].[COMM_ConventionsCompanies] 
	(
		[ConventionID] [int] NOT NULL,
		[ConventionCompanyID] [int] NOT NULL,
		[ConventionPayerTypeID] [int] NOT NULL,
		CONSTRAINT [PK_ConventionsCompanies] PRIMARY KEY (ConventionID, ConventionCompanyID),
		CONSTRAINT [FK_ConventionID] FOREIGN KEY (ConventionID) REFERENCES [ArubaCommSys].[dbo].[COMM_Conventions](ConventionID),
		CONSTRAINT [FK__ConventionCompanyID] FOREIGN KEY (ConventionCompanyID) REFERENCES [ArubaCommSys].[dbo].[COMM_ConventionCompany](ConventionCompanyID),
		CONSTRAINT [FK__ConventionPayerTypeID] FOREIGN KEY (ConventionPayerTypeID) REFERENCES [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes](ConventionPayerTypeID)
	)
END