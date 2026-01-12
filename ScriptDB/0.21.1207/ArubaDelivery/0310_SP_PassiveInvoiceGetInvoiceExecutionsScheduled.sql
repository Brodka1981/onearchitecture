USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceExecutionsScheduled')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceExecutionsScheduled]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceExecutionsScheduled]
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
       EX.PassiveInvoiceReconciliationExecutionId, EX.PassiveInvoiceId

    FROM PassiveInvoiceReconciliationExecutions EX
        JOIN PassiveInvoiceReconciliationExecutionStatuses EX_STATUS ON EX.ExecutionStatusId = EX_STATUS.PassiveInvoiceReconciliationExecutionStatusId
        JOIN PassiveInvoices INV ON INV.PassiveInvoiceId = EX.PassiveInvoiceId

    WHERE EX_STATUS.PassiveInvoiceReconciliationExecutionStatusId = 1
        AND INV.IsDeleted = 0

    ORDER BY EX.PassiveInvoiceReconciliationExecutionId

END

GO