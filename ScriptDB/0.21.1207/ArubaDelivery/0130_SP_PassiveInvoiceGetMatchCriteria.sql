USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetMatchCriteria')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetMatchCriteria]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetMatchCriteria]
	@MatchCriteriaId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        CRI.PassiveInvoiceMatchCriteriaId, CRI.PassiveInvoiceProviderId, CRI.PassiveInvoiceEntryTypeId, CRI.Name, CRI.Value,
        CRI.CreatedOnUtc, CRI.CreatedByUser, CRI.LastModificationOnUtc, CRI.LastModificationByUser

    FROM PassiveInvoiceMatchCriterias CRI  

    WHERE CRI.PassiveInvoiceMatchCriteriaId = @MatchCriteriaId
        AND CRI.IsDeleted = 0

    ORDER BY CRI.PassiveInvoiceMatchCriteriaId

END

GO