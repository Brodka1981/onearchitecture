USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceItems')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItems]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItems]
	@PassiveInvoiceId INT
AS
BEGIN
	SET NOCOUNT ON;

   SELECT 
		   INVI.[PassiveInvoiceItemId]
		  ,INVI.[PassiveInvoiceId]
		  ,INVI.[ReconciliationStatusId]
		  ,INVI.[ReconciliationErrorCode]
		  ,INVI.[ReconciliationErrorDescription]
		  ,INVI.[PassiveInvoiceTemplateEntryId]
		  ,INVI.[Code]
		  ,INVI.[Description]
		  ,INVI.[ResourceId]
		  ,INVI.[PeriodStart]
		  ,INVI.[PeriodEnd]
		  ,INVI.[Quantity]
		  ,INVI.[UnitPrice]
		  ,INVI.[TotalPrice]
		  ,ENT.[Code] AS EntryCode
		  ,ENT.[PassiveInvoiceEntryTypeId] AS EntryTypeId
		  ,ENT.[UnitPrice] AS EntryUnitPrice
		   
	FROM [dbo].[PassiveInvoiceItems] as INVI
		INNER JOIN [dbo].[PassiveInvoices] INV ON INV.PassiveInvoiceId = INVI.PassiveInvoiceId
		LEFT JOIN [dbo].[PassiveInvoiceTemplateEntries] TEMP_ENT ON TEMP_ENT.PassiveInvoiceTemplateEntryId = INVI.PassiveInvoiceTemplateEntryId
		LEFT JOIN [dbo].[PassiveInvoiceEntries] ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId
	
    WHERE INV.IsDeleted = 0 AND
		  INVI.PassiveInvoiceId = @PassiveInvoiceId 
END

GO
