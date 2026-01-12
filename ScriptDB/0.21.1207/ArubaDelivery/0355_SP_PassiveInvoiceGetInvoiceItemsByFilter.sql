USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceItemsByFilter')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemsByFilter]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemsByFilter]
	@PassiveInvoiceId INT,
    @EntryId INT = NULL,
    @EntryTypeId INT = NULL,
    @ReconciliationStatusId INT = NULL,
    @ResourceId VARCHAR(100) = NULL,
	@PeriodStart DATE = NULL,
	@PeriodEnd DATE = NULL
AS
BEGIN
	SET NOCOUNT ON;

    IF(@EntryId IS NULL OR @EntryId > 0)
        SELECT 
                INVI.[PassiveInvoiceItemId]
                ,INVI.[PassiveInvoiceId]
                ,INVI.[ReconciliationStatusId]
                ,INVI.[ReconciliationErrorCode]
                ,INVI.[ReconciliationErrorDescription]
                ,INVI.[PassiveInvoiceTemplateEntryId]
                ,INVI.[Code]
                ,INVI.[Description]
                ,INVI.[ResourceId]
                ,INVI.[PeriodStart]
                ,INVI.[PeriodEnd]
                ,INVI.[Quantity]
                ,INVI.[UnitPrice]
                ,INVI.[TotalPrice]
                ,ENT.[Code] AS EntryCode
                ,ENT.[PassiveInvoiceEntryTypeId] AS EntryTypeId
                ,ENT.[UnitPrice] AS EntryUnitPrice
                
            FROM [dbo].[PassiveInvoiceItems] as INVI
                INNER JOIN [dbo].[PassiveInvoices] INV ON INV.PassiveInvoiceId = INVI.PassiveInvoiceId
                LEFT JOIN [dbo].[PassiveInvoiceTemplateEntries] TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateEntryId = INVI.PassiveInvoiceTemplateEntryId
                LEFT JOIN [dbo].[PassiveInvoiceEntries] ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId
            
            WHERE INV.IsDeleted = 0 AND
                INVI.PassiveInvoiceId = @PassiveInvoiceId AND
                (@EntryId IS NULL OR ENT.PassiveInvoiceEntryId = @EntryId) AND 
                (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId) AND 
                (@ReconciliationStatusId IS NULL OR INVI.ReconciliationStatusId = @ReconciliationStatusId) AND 
                (@ResourceId IS NULL OR INVI.ResourceId = @ResourceId) AND 
			    (@PeriodStart IS NULL OR CAST(INVI.[PeriodStart] AS DATE) >= CAST(@PeriodStart AS DATE)) AND 
			    (@PeriodEnd IS NULL OR CAST(INVI.[PeriodEnd] AS DATE) <= CAST(@PeriodEnd AS DATE))
    ELSE
        SELECT 
                INVI.[PassiveInvoiceItemId]
                ,INVI.[PassiveInvoiceId]
                ,INVI.[ReconciliationStatusId]
                ,INVI.[ReconciliationErrorCode]
                ,INVI.[ReconciliationErrorDescription]
                ,INVI.[PassiveInvoiceTemplateEntryId]
                ,INVI.[Code]
                ,INVI.[Description]
                ,INVI.[ResourceId]
                ,INVI.[PeriodStart]
                ,INVI.[PeriodEnd]
                ,INVI.[Quantity]
                ,INVI.[UnitPrice]
                ,INVI.[TotalPrice]
                ,ENT.[Code] AS EntryCode
                ,ENT.[PassiveInvoiceEntryTypeId] AS EntryTypeId
                ,ENT.[UnitPrice] AS EntryUnitPrice
                
            FROM [dbo].[PassiveInvoiceItems] as INVI
                INNER JOIN [dbo].[PassiveInvoices] INV ON INV.PassiveInvoiceId = INVI.PassiveInvoiceId
                LEFT JOIN [dbo].[PassiveInvoiceTemplateEntries] TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateEntryId = INVI.PassiveInvoiceTemplateEntryId
                LEFT JOIN [dbo].[PassiveInvoiceEntries] ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId
            
            WHERE INV.IsDeleted = 0 AND
                INVI.PassiveInvoiceId = @PassiveInvoiceId AND
                (ENT.PassiveInvoiceEntryId IS NULL) AND 
                (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId) AND
                (@ReconciliationStatusId IS NULL OR INVI.ReconciliationStatusId = @ReconciliationStatusId) AND 
                (@ResourceId IS NULL OR INVI.ResourceId = @ResourceId) AND 
			    (@PeriodStart IS NULL OR CAST(INVI.[PeriodStart] AS DATE) >= CAST(@PeriodStart AS DATE)) AND 
			    (@PeriodEnd IS NULL OR CAST(INVI.[PeriodEnd] AS DATE) <= CAST(@PeriodEnd AS DATE))

END

GO
