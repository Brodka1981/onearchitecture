SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Conventions]') AND type = N'U')
BEGIN	
    CREATE TABLE [dbo].[COMM_Conventions](
	    [ConventionID] [int] IDENTITY(1,1) PRIMARY KEY NOT NULL,
	    [ConventionCode] [varchar](50) NOT NULL,
	    [Description] [nvarchar](250) COLLATE Latin1_General_CI_AS NULL,
	    [ActivatedOnUtc] [datetime] NULL,
	    [ExpiresOnUtc] [datetime] NULL,	
    ) ON [PRIMARY]

END
GO

COMMIT
GO
