USE [ArubaCommSys]
GO

IF EXISTS (SELECT 1
	FROM SYS.objects
	WHERE type = 'U' AND name = 'COMM_ConventionPayerTypes')
	OR
	EXISTS (SELECT 1
	FROM SYS.tables
	WHERE name = 'COMM_ConventionPayerTypes')
BEGIN
	DROP TABLE [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes]
END
GO

CREATE TABLE [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes]
(
	[ConventionPayerTypeID] [INT] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	CONSTRAINT [PK_ConventionPayerTypeID] PRIMARY KEY (ConventionPayerTypeID)
)

INSERT INTO [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes]
	([ConventionPayerTypeID] , [Name] )
VALUES
	(1, 'Customer' ),
	(2, 'Company' )
GO