USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetMatchCriterias')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetMatchCriterias]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetMatchCriterias]
	@ProviderId INT = NULL,
    @EntryTypeId INT = NULL,
    @Name VARCHAR(100) = NULL,
	@Value VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        CRI.PassiveInvoiceMatchCriteriaId, CRI.PassiveInvoiceProviderId, CRI.PassiveInvoiceEntryTypeId, CRI.Name, CRI.Value,
        CRI.CreatedOnUtc, CRI.CreatedByUser, CRI.LastModificationOnUtc, CRI.LastModificationByUser

    FROM PassiveInvoiceMatchCriterias CRI
   

    WHERE CRI.IsDeleted = 0
            AND (@ProviderId IS NULL OR CRI.PassiveInvoiceProviderId = @ProviderId)
            AND (@EntryTypeId IS NULL OR CRI.PassiveInvoiceEntryTypeId = @EntryTypeId)
            AND (@Name IS NULL OR  CRI.Name like '%'+@Name+'%')
            AND (@Value IS NULL OR  CRI.Value like '%'+@Value+'%')

    ORDER BY CRI.PassiveInvoiceMatchCriteriaId DESC

END

GO