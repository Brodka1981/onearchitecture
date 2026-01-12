USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceCostSummaryReportInvoiceFiles')
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles](
	[FiberServiceCostSummaryReportInvoiceFileId] [int] NOT NULL IDENTITY,
	[FiberServiceCostSummaryReportId] [int] NOT NULL,
	[FiberServiceCostSummaryReportInvoiceFileTypeId] [int] NOT NULL,
	[Code] [varchar](250) NOT NULL,
	[ReferenceDate] [datetime] NOT NULL,
	[FileName] [varchar](250) NOT NULL,
	[UploadedOnUtc] [datetime] NOT NULL,
	[FiberServiceCostSummaryReportInvoiceFileStatusId] [int] NOT NULL,
	[TotalCost] [decimal] (18,4) NULL,
	[ArubaCost] [decimal] (18,4) NULL,
	[SeflowCost] [decimal] (18,4) NULL,
	[UnknownCost] [decimal] (18,4) NULL,
		 CONSTRAINT [PK_FiberServiceCostSummaryReportInvoiceFiles] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceCostSummaryReportInvoiceFileId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReport] FOREIGN KEY([FiberServiceCostSummaryReportId])
		REFERENCES [dbo].[FiberServiceCostSummaryReports] ([FiberServiceCostSummaryReportId]) ON DELETE CASCADE

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReport]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReportInvoiceFileType] FOREIGN KEY([FiberServiceCostSummaryReportInvoiceFileTypeId])
		REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes] ([FiberServiceCostSummaryReportInvoiceFileTypeId])

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReportInvoiceFileType]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReportInvoiceFileStatuses] FOREIGN KEY([FiberServiceCostSummaryReportInvoiceFileStatusId])
		REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFileStatuses] ([FiberServiceCostSummaryReportInvoiceFileStatusId])

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFiles_FiberServiceCostSummaryReportInvoiceFileStatuses]

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFiles]
		ADD CONSTRAINT UQ_FiberServiceCostSummaryReportInvoiceFiles_FileType_ReportId
		UNIQUE ([FiberServiceCostSummaryReportInvoiceFileTypeId], [FiberServiceCostSummaryReportId]);
END


