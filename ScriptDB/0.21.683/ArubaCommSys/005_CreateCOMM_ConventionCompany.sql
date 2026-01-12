USE [ArubaCommSys]
GO

IF EXISTS (SELECT 1 FROM SYS.objects WHERE type = 'U' AND name = 'COMM_ConventionCompany') 
   OR
   EXISTS (SELECT 1 FROM SYS.tables WHERE name = 'COMM_ConventionCompany')
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionCompany] 
END
GO

CREATE TABLE [ArubaCommSys].[dbo].[COMM_ConventionCompany] 
(
	[ConventionCompanyID] [int] IDENTITY(1,1) NOT NULL,
	[BusinessName] [nvarchar](500) NOT NULL,
	[Address] [nvarchar](500) NULL,
	[PostalCode] [nvarchar](20) NULL,
	[City] [nvarchar](500) NULL,
	[Province] [nvarchar](20) NULL,
	[State] [nvarchar](30) NULL,
	[Phone] [nvarchar](20) NULL,
	[Fax] [nvarchar](20) NULL,
	[Email] [nvarchar](200) NULL,
	[EmailPec] [nvarchar](200) NULL,
	[FiscalCode] [nvarchar](20) NULL,
	[VATNumber] [nvarchar](50) NULL,
	[CustomerTypeID] [int] NULL
	CONSTRAINT [PK_ConventionCompanyID] PRIMARY KEY (ConventionCompanyID)
)
GO