USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateMatchCriteria')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateMatchCriteria]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateMatchCriteria]
	@PassiveInvoiceMatchCriteriaId INT, 
	@PassiveInvoiceProviderId INT, 
	@PassiveInvoiceEntryTypeId INT, 
	@Name VARCHAR(100),
	@Value VARCHAR(100),
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();

    UPDATE [dbo].[PassiveInvoiceMatchCriterias] SET 
        PassiveInvoiceProviderId = @PassiveInvoiceProviderId,
        PassiveInvoiceEntryTypeId = @PassiveInvoiceEntryTypeId,
        Name = @Name,
		Value = @Value,
		LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser
	WHERE PassiveInvoiceMatchCriteriaId = @PassiveInvoiceMatchCriteriaId

END

GO