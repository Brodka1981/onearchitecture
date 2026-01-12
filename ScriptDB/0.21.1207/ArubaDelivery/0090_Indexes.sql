USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE [name] = 'IX_PassiveInvoiceItems_PassiveInvoiceId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_PassiveInvoiceItems_PassiveInvoiceId
        ON [dbo].[PassiveInvoiceItems] ([PassiveInvoiceId])
END
