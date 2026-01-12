USE [ArubaCommSys]
GO
SET XACT_ABORT ON
BEGIN TRAN
 
/****** Object:  Table [dbo].[[COMM_ConventionTypes]]    Script Date: 18/04/2018 16:42:59 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (select Object_ID,* from sys.tables where  Name = N'COMM_ConventionTypes')
BEGIN
	CREATE TABLE [dbo].[COMM_ConventionTypes](
		[ConventionTypeID] [int] IDENTITY(1,1) NOT NULL,
		[Description] [nvarchar](250) NULL,
	PRIMARY KEY CLUSTERED 
	(
		[ConventionTypeID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	insert into [COMM_ConventionTypes] (Description) values ('Standard');

	insert into [COMM_ConventionTypes] (Description) values ('Import');
	
	
END
	
COMMIT

GO

SET ANSI_PADDING OFF
GO


