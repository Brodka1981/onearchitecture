USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceCostSummaryReports')
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReports](
	[FiberServiceCostSummaryReportId] [int] NOT NULL IDENTITY,
	[CreatedOnUtc] [datetime] NOT NULL,
	[LastModificationOnUtc] [datetime] NULL,
	[ClosedOnUtc] [datetime] NULL,
	[Year] [int] NOT NULL,
	[Month] [int] NOT NULL,
	[FiberServiceCostSummaryReportStatusId] [int] NOT NULL,
	[CreatedByUser] [varchar](50) NOT NULL,
	[LastModificationByUser] [varchar](50) NULL,
		 CONSTRAINT [PK_FiberServiceCostSummaryReports] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceCostSummaryReportId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReports] ADD  DEFAULT (GETUTCDATE()) FOR [CreatedOnUtc]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReports]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReports_FiberServiceCostSummaryReportStatuses] FOREIGN KEY([FiberServiceCostSummaryReportStatusId])
		REFERENCES [dbo].[FiberServiceCostSummaryReportStatuses] ([FiberServiceCostSummaryReportStatusId])

	ALTER TABLE [dbo].[FiberServiceCostSummaryReports] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReports_FiberServiceCostSummaryReportStatuses]
END


