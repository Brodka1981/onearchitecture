USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceItemsByFilter')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemsByFilter]
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceItems')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItems]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItems]
	@PassiveInvoiceId INT,
    @EntryId INT = NULL,
    @EntryTypeId INT = NULL,
    @ReconciliationStatusId INT = NULL,
    @ResourceId VARCHAR(100) = NULL,
	@PeriodStart DATE = NULL,
	@PeriodEnd DATE = NULL,
	@ExclusionId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

   	SELECT 
		INVI.PassiveInvoiceItemId, INVI.PassiveInvoiceId,
		INVI.ReconciliationStatusId, INVI.ReconciliationErrorCode, INVI.ReconciliationErrorDescription,
		INVI.PassiveInvoiceTemplateEntryId,
		INVI.Code, INVI.Description, INVI.ResourceId, INVI.PeriodStart, INVI.PeriodEnd,
		INVI.Quantity, INVI.UnitPrice, INVI.TotalPrice,
		ENT.Code AS EntryCode, ENT.PassiveInvoiceEntryTypeId AS EntryTypeId, ENT.UnitPrice AS EntryUnitPrice,
		(SELECT STRING_AGG(TEMP_ENT_EXCL.PassiveInvoiceReconciliationExclusionId, ',') FROM PassiveInvoiceTemplateEntryExclusions TEMP_ENT_EXCL WHERE TEMP_ENT_EXCL.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId) AS ExclusionIds
		   
	FROM PassiveInvoiceItems as INVI
	JOIN PassiveInvoices INV ON INV.PassiveInvoiceId = INVI.PassiveInvoiceId
	LEFT JOIN PassiveInvoiceTemplateEntries TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateEntryId = INVI.PassiveInvoiceTemplateEntryId
	LEFT JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId

    WHERE INV.IsDeleted = 0
		AND INVI.PassiveInvoiceId = @PassiveInvoiceId
		AND (@EntryId IS NULL OR ENT.PassiveInvoiceEntryId = @EntryId) 
		AND (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId) 
		AND (@ReconciliationStatusId IS NULL OR INVI.ReconciliationStatusId = @ReconciliationStatusId) 
		AND (@ResourceId IS NULL OR INVI.ResourceId = @ResourceId) 
		AND (@PeriodStart IS NULL OR CAST(INVI.[PeriodStart] AS DATE) >= CAST(@PeriodStart AS DATE)) 
		AND (@PeriodEnd IS NULL OR CAST(INVI.[PeriodEnd] AS DATE) <= CAST(@PeriodEnd AS DATE))
		AND (@ExclusionId IS NULL OR EXISTS (SELECT TOP 1 1 FROM PassiveInvoiceTemplateEntryExclusions RE WHERE RE.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId AND RE.PassiveInvoiceReconciliationExclusionId = @ExclusionId))
END
GO
