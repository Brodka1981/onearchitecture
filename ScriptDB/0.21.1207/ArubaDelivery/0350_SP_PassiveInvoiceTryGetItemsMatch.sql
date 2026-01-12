USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceTryGetItemsMatch')
    DROP PROCEDURE [dbo].[PassiveInvoiceTryGetItemsMatch]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceTryGetItemsMatch]
	@InvoiceId INT,
    @InvoiceItemId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT ii.PassiveInvoiceItemId, xx.PassiveInvoiceTemplateEntryId AS MatchedTemplateEntryId, xx.PassiveInvoiceEntryId AS MatchedEntryId, xx.MatchFoundCount
		FROM PassiveInvoices i
		JOIN PassiveInvoiceTemplates t ON t.PassiveInvoiceTemplateId=i.PassiveInvoiceTemplateId
		JOIN PassiveInvoiceItems ii ON ii.PassiveInvoiceId=i.PassiveInvoiceId
		OUTER APPLY ( -- Foreach TemplateEntries per l'Item
			SELECT TOP 1 FIRST_VALUE(te.PassiveInvoiceTemplateEntryId) OVER (PARTITION BY 1 ORDER BY te.PassiveInvoiceTemplateEntryId DESC) AS PassiveInvoiceTemplateEntryId,
				FIRST_VALUE(te.PassiveInvoiceEntryId) OVER (PARTITION BY 1 ORDER BY te.PassiveInvoiceEntryId DESC) AS PassiveInvoiceEntryId,
				COUNT(*) OVER (PARTITION BY 1) AS MatchFoundCount
				FROM PassiveInvoiceTemplateEntries te
				CROSS APPLY ( -- Match tra MatchCriterias+ItemDetails
					SELECT COUNT(mc.PassiveInvoiceMatchCriteriaId) as MatchCount, COUNT(iid.PassiveInvoiceItemId) AS DetailCount
						FROM PassiveInvoiceTemplateEntryMatchCriterias temc
						JOIN PassiveInvoiceMatchCriterias mc ON mc.PassiveInvoiceMatchCriteriaId=temc.PassiveInvoiceMatchCriteriaId
						LEFT JOIN PassiveInvoiceItemDetails iid ON iid.PassiveInvoiceItemId=ii.PassiveInvoiceItemId AND iid.ColumnName=mc.Name AND iid.Value=mc.Value
						WHERE temc.PassiveInvoiceTemplateEntryId=te.PassiveInvoiceTemplateEntryId
							AND mc.IsDeleted = 0
				) AS yy

				WHERE te.PassiveInvoiceTemplateId=i.PassiveInvoiceTemplateId
					AND te.IsDeleted=0
					AND yy.MatchCount>0 AND yy.MatchCount=yy.DetailCount
		) AS xx
		WHERE i.PassiveInvoiceId = @InvoiceId
			AND (@InvoiceItemId IS NULL OR ii.PassiveInvoiceItemId = @InvoiceItemId)
			AND t.IsDeleted=0	
	
END

GO