USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplate')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplate]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplate]
	@PassiveInvoiceTemplateID INT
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
        AND TEMP.PassiveInvoiceTemplateID = @PassiveInvoiceTemplateID

    ORDER BY TEMP.PassiveInvoiceTemplateID

END

GO