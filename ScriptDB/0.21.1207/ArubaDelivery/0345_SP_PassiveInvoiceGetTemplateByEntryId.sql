USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateByEntryId')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateByEntryId]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateByEntryId]
	@EntryId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateId, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, 
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId
    JOIN PassiveInvoiceTemplateEntries TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateId = TEMP.PassiveInvoiceTemplateId
    JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId

    WHERE ENT.PassiveInvoiceEntryId = @EntryId
        AND TEMP.IsDeleted = 0
        AND TEMP_ENT.IsDeleted = 0

    ORDER BY TEMP.PassiveInvoiceTemplateID
END

GO