USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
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
	   [PassiveInvoiceId]
      ,[PassiveInvoiceTemplateId]
      ,[LastReconciliationExecutionId]
      ,[ReconciliationStatusId]
      ,[ReconciliationErrorCode]
      ,[ReconciliationErrorDescription]
      ,[Number]
      ,[Date]
      ,[CurrencyId]
      ,[TotalNoVat]
      ,[VatPercentage]
      ,[VatValue]
      ,[TotalVat]
      ,[FileNamePdf]
      ,[FileName]
    FROM PassiveInvoices
    WHERE PassiveInvoiceId = @PassiveInvoiceId
        AND IsDeleted = 0

END

GO