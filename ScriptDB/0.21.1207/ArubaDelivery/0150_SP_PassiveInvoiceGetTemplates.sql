USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplates')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplates]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplates]
	@ProviderId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        TEMP.PassiveInvoiceTemplateID, TYPE.PassiveInvoiceProviderId, TEMP.PassiveInvoiceTypeId,
        TEMP.Name, TEMP.Description, 
        TEMP.CreatedOnUtc, TEMP.CreatedByUser, TEMP.LastModificationOnUtc, TEMP.LastModificationByUser

    FROM PassiveInvoiceTemplates TEMP
    JOIN PassiveInvoiceTypes TYPE ON TEMP.PassiveInvoiceTypeId = TYPE.PassiveInvoiceTypeId

    WHERE TEMP.IsDeleted = 0
			AND (@ProviderId IS NULL OR TYPE.PassiveInvoiceProviderId = @ProviderId)

    ORDER BY TEMP.PassiveInvoiceTemplateID DESC

END

GO