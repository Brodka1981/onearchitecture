USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo'
      AND TABLE_NAME = 'FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes'
)
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
    (
        [FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypeId] INT IDENTITY(1,1) NOT NULL,
        [FiberServiceCostSummaryReportInvoiceFileTemplateId]           INT NOT NULL,
        [SourceFiberServiceCostSummaryReportInvoiceFileTypeId]         INT NOT NULL,
        CONSTRAINT [PK_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes] PRIMARY KEY CLUSTERED
        (
            [FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypeId] ASC
        )
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF,
                  ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY];

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
        WITH CHECK ADD CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes_Templates]
        FOREIGN KEY ([FiberServiceCostSummaryReportInvoiceFileTemplateId])
        REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates] ([FiberServiceCostSummaryReportInvoiceFileTemplateId])
        ON DELETE CASCADE;

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
        CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes_Templates];

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
        WITH CHECK ADD CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes_FileTypes]
        FOREIGN KEY ([SourceFiberServiceCostSummaryReportInvoiceFileTypeId])
        REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes] ([FiberServiceCostSummaryReportInvoiceFileTypeId]);

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
        CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes_FileTypes];

    CREATE UNIQUE NONCLUSTERED INDEX [IX_FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes_Template_Source]
        ON [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes] ([FiberServiceCostSummaryReportInvoiceFileTemplateId], [SourceFiberServiceCostSummaryReportInvoiceFileTypeId]);
END
GO
