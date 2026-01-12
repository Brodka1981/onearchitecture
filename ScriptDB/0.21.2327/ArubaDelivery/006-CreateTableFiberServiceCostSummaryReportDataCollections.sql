USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceCostSummaryReportDataCollections')
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportDataCollections](
	[FiberServiceCostSummaryReportDataCollectionId] [int] NOT NULL IDENTITY,
	[FiberServiceCostSummaryReportInvoiceFileId] [int] NOT NULL,
	[OperatorCode] [varchar](50) NULL,
	[ResourceId] [varchar](50) NULL,
	[WorkOrderId] [varchar](50) NULL,
	[FWe2eId] [varchar](50) NULL,
	[CompetenceDateFrom] datetime NULL,
	[CompetenceDateTo] datetime NULL,
	[ItemDescription] [varchar](250) NOT NULL,
	[Amount] [decimal](18,4) NOT NULL,
		 CONSTRAINT [PK_FiberServiceCostSummaryReportDataCollections] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceCostSummaryReportDataCollectionId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportDataCollections]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReportDataCollections_FiberServiceCostSummaryReportInvoiceFile] FOREIGN KEY([FiberServiceCostSummaryReportInvoiceFileId])
		REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFiles] ([FiberServiceCostSummaryReportInvoiceFileId]) ON DELETE CASCADE

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportDataCollections] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportDataCollections_FiberServiceCostSummaryReportInvoiceFile]

	CREATE NONCLUSTERED INDEX IX_FiberServiceCostSummaryReportDataCollections_FileId
	ON dbo.FiberServiceCostSummaryReportDataCollections (FiberServiceCostSummaryReportInvoiceFileId)
	INCLUDE (
		FiberServiceCostSummaryReportDataCollectionId,
		ResourceId, WorkOrderId, FWe2eId, OperatorCode,
		CompetenceDateFrom, CompetenceDateTo, ItemDescription, Amount
	);

END




