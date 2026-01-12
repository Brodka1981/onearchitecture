USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoice')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoice]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoice]
        @PassiveInvoiceId INT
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
	  ,FP_TYPE.PassiveInvoiceProviderId
	  ,CAST(COALESCE(TEMP_ENT_EXCL.HasExclusions, 0) AS BIT) AS HasExclusions
    FROM PassiveInvoices as FP
	JOIN PassiveInvoiceTemplates FP_TEMPLATE ON FP_TEMPLATE.PassiveInvoiceTemplateId = FP.PassiveInvoiceTemplateId
	JOIN PassiveInvoiceTypes FP_TYPE ON FP_TYPE.PassiveInvoiceTypeId = FP_TEMPLATE.PassiveInvoiceTypeId
	LEFT JOIN PassiveInvoiceReconciliationExecutions FP_RE ON FP_RE.PassiveInvoiceReconciliationExecutionId = FP.LastReconciliationExecutionId
	OUTER APPLY (SELECT TOP 1 1 AS HasExclusions
		FROM PassiveInvoiceTemplateEntries TEMP_ENT
		JOIN PassiveInvoiceTemplateEntryExclusions RE ON RE.PassiveInvoiceTemplateEntryId=TEMP_ENT.PassiveInvoiceTemplateEntryId
		WHERE TEMP_ENT.PassiveInvoiceTemplateId = FP_TEMPLATE.PassiveInvoiceTemplateId) AS TEMP_ENT_EXCL
    WHERE FP.PassiveInvoiceId = @PassiveInvoiceId
        AND FP.IsDeleted = 0

END
GO