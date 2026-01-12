USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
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
	,@ExpectedUnitPrice DECIMAL(18,2)    
	,@ExpectedTotalPrice DECIMAL(18,2)
AS
BEGIN
	SET NOCOUNT ON;

    UPDATE [dbo].[PassiveInvoiceItems] 
    SET
			PassiveInvoiceTemplateEntryId = @TemplateEntryId
           ,ReconciliationStatusId = @ReconciliationStatusId
           ,ReconciliationErrorCode = @ReconciliationErrorCode
		   ,ReconciliationErrorDescription = @ReconciliationErrorDescription
           ,ExpectedUnitPrice = @ExpectedUnitPrice
           ,ExpectedTotalPrice = @ExpectedTotalPrice
	WHERE
		PassiveInvoiceItemId = @PassiveInvoiceItemId

END
GO
