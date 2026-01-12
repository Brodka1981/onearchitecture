USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetTemplateByEntryId]
	@EntryId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateId, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, CAST(COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) AS BIT) AS HasExclusions,
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId
    JOIN PassiveInvoiceTemplateEntries TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId
    JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId
    OUTER APPLY (SELECT TOP 1 1 AS HasExclusions 
        FROM PassiveInvoiceTemplateEntries TEMP_ENT
        JOIN PassiveInvoiceTemplateEntryExclusions RE ON RE.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId
        WHERE TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId) AS TEMP_ENT_EXCL

    WHERE ENT.PassiveInvoiceEntryId = @EntryId
        AND TEMP.IsDeleted = 0
        AND TEMP_ENT.IsDeleted = 0

    ORDER BY TEMP.PassiveInvoiceTemplateId
END
