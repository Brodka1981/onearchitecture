USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetTemplates]
	@ProviderId INT = NULL,
    @HasExclusions BIT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateId, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, CAST(COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) AS BIT) AS HasExclusions,
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId
    OUTER APPLY (SELECT TOP 1 1 AS HasExclusions 
        FROM PassiveInvoiceTemplateEntries TEMP_ENT
        JOIN PassiveInvoiceTemplateEntryExclusions RE ON RE.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId
        WHERE TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId) AS TEMP_ENT_EXCL

    WHERE TEMP.IsDeleted = 0
        AND (@ProviderId IS NULL OR TYPE.PassiveInvoiceProviderId = @ProviderId)
        AND (@HasExclusions IS NULL OR COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) = @HasExclusions)

    ORDER BY TEMP.PassiveInvoiceTemplateId DESC
END
GO
