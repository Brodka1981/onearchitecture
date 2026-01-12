USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateByMatchCriteriaId')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateByMatchCriteriaId]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateByMatchCriteriaId]
	@MatchCriteriaId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateId, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, 
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId
    join PassiveInvoiceTemplateEntries TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId
    JOIN PassiveInvoiceTemplateEntryMatchCriterias TEMP_MATCH ON TEMP_MATCH.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId

    WHERE TEMP_MATCH.PassiveInvoiceMatchCriteriaId = @MatchCriteriaId
        AND TEMP.IsDeleted = 0
        AND TEMP_ENT.IsDeleted = 0

    ORDER BY TEMP.PassiveInvoiceTemplateID
END

GO