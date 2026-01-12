USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetInvoices]
	@ProviderId INT = NULL,
	@TemplateId INT = NULL,
	@NumberParams VARCHAR(100) = NULL,
	@DateStart DATE = NULL,
	@DateEnd DATE = NULL,
	@TotalNoVatStart DECIMAL(18,2) = NULL,
	@TotalNoVatEnd DECIMAL(18,2) = NULL,
	@ExecutionStatusId INT = NULL,
	@ReconciliationStatusId INT = NULL,
	@FileNamePdf VARCHAR(100) = NULL,
    @HasExclusions BIT = NULL
AS
BEGIN
	SET NOCOUNT ON;

    SELECT 
		FP.PassiveInvoiceId, FP.PassiveInvoiceTemplateId,
		FP.LastReconciliationExecutionId, FP.ReconciliationStatusId, FP.ReconciliationErrorCode, FP.ReconciliationErrorDescription,
		FP.Number, FP.Date, FP.CurrencyId,
		FP.TotalNoVat, FP.VatPercentage, FP.VatValue, FP.TotalVat,
		FP.FileNamePdf, FP.FileName,
		FP_TYPE.PassiveInvoiceProviderId,
		CAST(COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) AS BIT) AS HasExclusions
    FROM PassiveInvoices as FP
	JOIN PassiveInvoiceTemplates FP_TEMPLATE ON FP_TEMPLATE.PassiveInvoiceTemplateId = FP.PassiveInvoiceTemplateId
	JOIN PassiveInvoiceTypes FP_TYPE ON FP_TYPE.PassiveInvoiceTypeId = FP_TEMPLATE.PassiveInvoiceTypeId
	LEFT JOIN PassiveInvoiceReconciliationExecutions FP_RE ON FP_RE.PassiveInvoiceReconciliationExecutionId = FP.LastReconciliationExecutionId
	OUTER APPLY (SELECT TOP 1 1 AS HasExclusions
		FROM PassiveInvoiceTemplateEntries TEMP_ENT
		JOIN PassiveInvoiceTemplateEntryExclusions RE ON RE.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId
		WHERE TEMP_ENT.PassiveInvoiceTemplateId = FP_TEMPLATE.PassiveInvoiceTemplateId) AS TEMP_ENT_EXCL

	WHERE FP.IsDeleted = 0
		AND (@ProviderId IS NULL OR FP_TYPE.PassiveInvoiceProviderId = @ProviderId) 
		AND (@TemplateId IS NULL OR FP.PassiveInvoiceTemplateId = @TemplateId) 
		AND (@NumberParams IS NULL OR FP.[Number] = @NumberParams) 
		AND (@DateStart IS NULL OR FP.[Date] >= @DateStart) 
		AND (@DateEnd IS NULL OR FP.[Date] <= @DateEnd) 
		AND (@TotalNoVatStart IS NULL OR FP.TotalNoVat >= @TotalNoVatStart) 
		AND (@TotalNoVatEnd IS NULL OR FP.TotalNoVat <= @TotalNoVatEnd) 
		AND (@ExecutionStatusId IS NULL OR FP_RE.ExecutionStatusId = @ExecutionStatusId)
		AND (@ReconciliationStatusId IS NULL OR FP.ReconciliationStatusId = @ReconciliationStatusId)
		AND (@FileNamePdf IS NULL OR FP.FileNamePdf = @FileNamePdf)
		AND (@HasExclusions IS NULL OR COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) = @HasExclusions)

	ORDER BY FP.PassiveInvoiceId DESC

END
GO
