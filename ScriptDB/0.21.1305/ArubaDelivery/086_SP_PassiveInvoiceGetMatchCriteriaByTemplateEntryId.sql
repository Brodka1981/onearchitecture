USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetMatchCriteriaByTemplateEntryId]
    @TemplateEntryId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TEMP_ENT.PassiveInvoiceTemplateEntryId, TEMP_ENT.Priority, CRI.PassiveInvoiceMatchCriteriaId, CRI.Name, CRI.Value

    FROM PassiveInvoiceTemplateEntries TEMP_ENT
        JOIN PassiveInvoiceTemplateEntryMatchCriterias TEMP_CRI ON TEMP_CRI.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId
        JOIN PassiveInvoiceMatchCriterias CRI ON TEMP_CRI.PassiveInvoiceMatchCriteriaId = CRI.PassiveInvoiceMatchCriteriaId

    WHERE TEMP_ENT.IsDeleted = 0
        AND TEMP_ENT.PassiveInvoiceTemplateEntryId = @TemplateEntryId

    ORDER BY TEMP_ENT.PassiveInvoiceTemplateEntryId
END
