USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoices')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoices]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoices]
	@ProviderId INT = NULL,
	@TemplateId INT = NULL,
	@NumberParams VARCHAR(100) = NULL,
	@DateStart DATE = NULL,
	@DateEnd DATE = NULL,
	@TotalNoVatStart DECIMAL(18,2) = NULL,
	@TotalNoVatEnd DECIMAL(18,2) = NULL,
	@ExecutionStatusId INT = NULL,
	@ReconciliationStatusId INT = NULL,
	@FileNamePdf VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;

    SELECT 
	   FP.[PassiveInvoiceId]
      ,FP.[PassiveInvoiceTemplateId]
      ,FP.[LastReconciliationExecutionId]
      ,FP.[ReconciliationStatusId]
      ,FP.[ReconciliationErrorCode]
      ,FP.[ReconciliationErrorDescription]
      ,FP.[Number]
      ,FP.[Date]
      ,FP.[CurrencyId]
      ,FP.[TotalNoVat]
      ,FP.[VatPercentage]
      ,FP.[VatValue]
      ,FP.[TotalVat]
      ,FP.[FileNamePdf]
      ,FP.[FileName]
	  ,FP_TYPE.[PassiveInvoiceProviderId]
    FROM [dbo].[PassiveInvoices] as FP
	JOIN [dbo].[PassiveInvoiceTemplates] FP_TEMPLATE ON FP_TEMPLATE.PassiveInvoiceTemplateId = FP.PassiveInvoiceTemplateId
	JOIN [dbo].[PassiveInvoiceTypes] FP_TYPE ON FP_TYPE.PassiveInvoiceTypeId = FP_TEMPLATE.PassiveInvoiceTypeId
	LEFT JOIN [dbo].[PassiveInvoiceReconciliationExecutions] FP_RE ON FP_RE.PassiveInvoiceReconciliationExecutionId = FP.LastReconciliationExecutionId
	WHERE FP.IsDeleted = 0 AND
			(@ProviderId IS NULL OR FP_TYPE.PassiveInvoiceProviderId = @ProviderId) AND 
			(@TemplateId IS NULL OR FP.PassiveInvoiceTemplateId = @TemplateId) AND 
			(@NumberParams IS NULL OR FP.[Number] = @NumberParams) AND 
			(@DateStart IS NULL OR FP.[Date] >= @DateStart) AND 
			(@DateEnd IS NULL OR FP.[Date] <= @DateEnd) AND 
			(@TotalNoVatStart IS NULL OR FP.TotalNoVat >= @TotalNoVatStart) AND 
			(@TotalNoVatEnd IS NULL OR FP.TotalNoVat <= @TotalNoVatEnd) AND 
			(@ExecutionStatusId IS NULL OR FP_RE.ExecutionStatusId = @ExecutionStatusId) AND
			(@ReconciliationStatusId IS NULL OR FP.ReconciliationStatusId = @ReconciliationStatusId) AND
			(@FileNamePdf IS NULL OR FP.FileNamePdf = @FileNamePdf)
	ORDER BY FP.[PassiveInvoiceId] DESC

END

GO

