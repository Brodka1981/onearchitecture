USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetTemplateByMatchCriteriaId]
	@MatchCriteriaId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateId, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, CAST(COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) AS BIT) AS HasExclusions,
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId
    join PassiveInvoiceTemplateEntries TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId
    JOIN PassiveInvoiceTemplateEntryMatchCriterias TEMP_MATCH ON TEMP_MATCH.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId
    OUTER APPLY (SELECT TOP 1 1 AS HasExclusions 
        FROM PassiveInvoiceTemplateEntries TEMP_ENT
        JOIN PassiveInvoiceTemplateEntryExclusions RE ON RE.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId
        WHERE TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId) AS TEMP_ENT_EXCL

    WHERE TEMP_MATCH.PassiveInvoiceMatchCriteriaId = @MatchCriteriaId
        AND TEMP.IsDeleted = 0
        AND TEMP_ENT.IsDeleted = 0

    ORDER BY TEMP.PassiveInvoiceTemplateId
END
