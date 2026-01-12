USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceCostSummaryReportStatuses')
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportStatuses](
	[FiberServiceCostSummaryReportStatusId] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
		 CONSTRAINT [PK_FiberServiceCostSummaryReportStatuses] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceCostSummaryReportStatusId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]

	INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (1 ,'ToBeProcessed')

    	INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (2 ,'Processing')

    	INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (3 ,'Processed')

	    INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (4 ,'ProcessedWithErrors')

		INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (5 ,'PartiallyProcessed')

		INSERT INTO [dbo].[FiberServiceCostSummaryReportStatuses]
           ([FiberServiceCostSummaryReportStatusId]
           ,[Name])
     VALUES
           (6 ,'Closed')
END