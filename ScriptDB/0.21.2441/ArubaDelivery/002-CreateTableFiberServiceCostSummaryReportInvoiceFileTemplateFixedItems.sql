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
      AND TABLE_NAME = 'FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems'
)
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems]
    (
        [FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId] INT IDENTITY(1,1) NOT NULL,
        [FiberServiceCostSummaryReportInvoiceFileTemplateId]          INT NOT NULL,
        [Name]			                                              VARCHAR(250) NOT NULL,
        [DisplayName]			                                      VARCHAR(250) NOT NULL,
        [UnitAmount]                                                  DECIMAL(18,4) NOT NULL,
        [RequiresCgnat]                                               BIT NULL,
        [MaxMonthsFromActivation]                                     INT NULL,
        [SortOrder]                                                   INT NOT NULL CONSTRAINT DF_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_SortOrder DEFAULT (0),
        [IsActive]                                                    BIT NOT NULL CONSTRAINT DF_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_IsActive DEFAULT (1),
        [CreatedOnUtc]                                                DATETIME NOT NULL CONSTRAINT DF_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_CreatedOnUtc DEFAULT (GETUTCDATE()),
        [ModifiedOnUtc]                                               DATETIME NULL,
        CONSTRAINT [PK_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems] PRIMARY KEY CLUSTERED
        (
            [FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId] ASC
        )
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF,
                  ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY];

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems]
        WITH CHECK ADD CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_Templates]
        FOREIGN KEY ([FiberServiceCostSummaryReportInvoiceFileTemplateId])
        REFERENCES [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates] ([FiberServiceCostSummaryReportInvoiceFileTemplateId])
        ON DELETE CASCADE;

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems]
        CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_Templates];

    CREATE NONCLUSTERED INDEX [IX_FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems_Template_Sort]
        ON [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems] ([FiberServiceCostSummaryReportInvoiceFileTemplateId], [SortOrder])
        WHERE [IsActive] = 1;
END
GO
