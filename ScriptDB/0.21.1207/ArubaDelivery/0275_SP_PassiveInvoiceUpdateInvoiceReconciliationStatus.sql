USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateInvoiceReconciliationStatus')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceReconciliationStatus]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceReconciliationStatus]
	 @PassiveInvoiceId INT
	,@ReconciliationStatusId INT
	,@ReconciliationErrorCode INT
	,@ReconciliationErrorDescription VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;

   UPDATE [dbo].[PassiveInvoices] 
   SET
            ReconciliationStatusId = @ReconciliationStatusId
           ,ReconciliationErrorCode = @ReconciliationErrorCode
		   ,ReconciliationErrorDescription = @ReconciliationErrorDescription
	WHERE
		PassiveInvoiceId = @PassiveInvoiceId
END

GO
