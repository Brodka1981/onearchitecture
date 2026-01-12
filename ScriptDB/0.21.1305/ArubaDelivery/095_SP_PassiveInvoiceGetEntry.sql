USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetEntry]
	@EntryId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        ENT.PassiveInvoiceEntryId, ENT.PassiveInvoiceProviderId, ENT.PassiveInvoiceEntryTypeId,
		ENT_TYPE.PassiveInvoiceEntryTemporalTypeId, ENT.PassiveInvoiceEntryModeId, ENT.PassiveInvoiceEntryBoundsStyleId,
        ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.CurrencyId,
        ENT.CreatedOnUtc, ENT.CreatedByUser, ENT.LastModificationOnUtc, ENT.LastModificationByUser

    FROM PassiveInvoiceEntries ENT
	JOIN PassiveInvoiceEntryTypes ENT_TYPE ON ENT_TYPE.PassiveInvoiceEntryTypeId = ENT.PassiveInvoiceEntryTypeId

    WHERE ENT.PassiveInvoiceEntryId = @EntryId
        AND ENT.IsDeleted = 0
END
GO
