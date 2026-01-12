USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceComplianceCommunicationTypes')
BEGIN
    CREATE TABLE [dbo].[FiberServiceComplianceCommunicationTypes](
	[FiberServiceComplianceCommunicationTypeId] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Description] [varchar](MAX) NOT NULL,
		 CONSTRAINT [PK_FiberServiceComplianceCommunicationTypes] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceComplianceCommunicationTypeId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]
END




