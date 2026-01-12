USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateInvoiceItemReconciliationStatus')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceItemReconciliationStatus]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceItemReconciliationStatus]
	 @PassiveInvoiceItemId INT
	,@TemplateEntryId INT
	,@ReconciliationStatusId INT
	,@ReconciliationErrorCode INT
	,@ReconciliationErrorDescription VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;

   UPDATE [dbo].[PassiveInvoiceItems] 
   SET
			PassiveInvoiceTemplateEntryId = @TemplateEntryId
           ,ReconciliationStatusId = @ReconciliationStatusId
           ,ReconciliationErrorCode = @ReconciliationErrorCode
		   ,ReconciliationErrorDescription = @ReconciliationErrorDescription
	WHERE
		PassiveInvoiceItemId = @PassiveInvoiceItemId
END

GO
