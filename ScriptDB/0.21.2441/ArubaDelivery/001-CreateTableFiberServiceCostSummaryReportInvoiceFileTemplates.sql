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
      AND TABLE_NAME = 'FiberServiceCostSummaryReportInvoiceFileTemplates'
)
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates]
    (
        [FiberServiceCostSummaryReportInvoiceFileTemplateId] INT NOT NULL,
        [Name]                                               VARCHAR(100) NOT NULL,
        [Description]                                        VARCHAR(MAX) NOT NULL,
        [HeaderDescriptor]                                   NVARCHAR(MAX) NULL,
        [FiberServiceProviderId]                             INT NOT NULL,
        [FixedAmountBillingObject]                           VARCHAR(200) NULL,
        [IsFixedAmountTemplate]                              BIT NOT NULL CONSTRAINT DF_FiberServiceCostSummaryReportInvoiceFileTemplates_IsFixedAmountTemplate DEFAULT (0),
        [CreatedOnUtc]                                       DATETIME NOT NULL CONSTRAINT DF_FiberServiceCostSummaryReportInvoiceFileTemplates_CreatedOnUtc DEFAULT (GETUTCDATE()),
        [ModifiedOnUtc]                                      DATETIME NULL,
        CONSTRAINT [PK_FiberServiceCostSummaryReportInvoiceFileTemplates] PRIMARY KEY CLUSTERED
        (
            [FiberServiceCostSummaryReportInvoiceFileTemplateId] ASC
        )
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF,
                  ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY];

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates]
        WITH CHECK ADD CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplates_FiberServiceProviders]
        FOREIGN KEY ([FiberServiceProviderId])
        REFERENCES [dbo].[FiberServiceProviders] ([FiberServiceProviderId]);

    ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates]
        CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTemplates_FiberServiceProviders];

    CREATE NONCLUSTERED INDEX [IX_FiberServiceCostSummaryReportInvoiceFileTemplates_IsFixedAmountTemplate]
        ON [dbo].[FiberServiceCostSummaryReportInvoiceFileTemplates] ([IsFixedAmountTemplate]);
END
GO
